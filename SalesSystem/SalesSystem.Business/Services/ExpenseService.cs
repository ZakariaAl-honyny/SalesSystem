using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

public class ExpenseService : IExpenseService
{
    private readonly IUnitOfWork _uow;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ILogger<ExpenseService> _logger;

    public ExpenseService(
        IUnitOfWork uow,
        IDocumentSequenceService sequenceService,
        ILogger<ExpenseService> logger)
    {
        _uow = uow;
        _sequenceService = sequenceService;
        _logger = logger;
    }

    public Result<ExpenseDto> Create(CreateExpenseRequest request, int userId)
    {
        // حارس مبكر قبل المعاملة — وجود الصندوق، بنفس نص CustomerReceiptService (RULE-N167)
        try
        {
            if (request.CashBoxId <= 0)
                return Result<ExpenseDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);

            var cashBoxExists = _uow.CashBoxes.Any(b => b.Id == request.CashBoxId);
            if (!cashBoxExists)
                return Result<ExpenseDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating expense cash box {CashBoxId}", request.CashBoxId);
            return Result<ExpenseDto>.Failure("حدث خطأ أثناء إنشاء المصروف");
        }

        return _uow.ExecuteTransaction<Result<ExpenseDto>>(() =>
        {
            try
            {
                // D-08: reserve the document number inside the save transaction
                var seqResult = _sequenceService.Reserve(
                    DocumentSequenceKeys.Expense, request.ExpenseNo);
                if (!seqResult.IsSuccess)
                    return Result<ExpenseDto>.Failure(seqResult.Error ?? "فشل في توليد رقم المصروف");
                var expenseNo = seqResult.Value;

                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم مصروف ملغى سابقاً
                var duplicateNo = _uow.Expenses.AnyIgnoreFilters(e => e.ExpenseNo == expenseNo);
                if (duplicateNo)
                    return Result<ExpenseDto>.Failure("رقم المصروف مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                var expense = Expense.Create(
                    expenseNo,
                    request.ExpenseDate,
                    request.CashBoxId,
                    request.Amount,
                    request.Notes,
                    thirdPartyId: request.ThirdPartyId,
                    thirdPartyKind: request.ThirdPartyKind);

                _uow.Expenses.Add(expense);
                _uow.SaveChanges();

                _logger.LogInformation("Expense created (No: {ExpenseNo}, ID: {Id}) by User {UserId}",
                    expense.ExpenseNo, expense.Id, userId);

                var created = _uow.Expenses.FirstOrDefault(
                    e => e.Id == expense.Id, "CashBox");
                return Result<ExpenseDto>.Success(BuildDto(created ?? expense));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation creating expense: {Message}", ex.Message);
                return Result<ExpenseDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating expense");
                return Result<ExpenseDto>.Failure("حدث خطأ أثناء إنشاء المصروف");
            }
        });
    }

    public Result<ExpenseDto> GetById(int id)
    {
        try
        {
            // G8-02-b: المصروف الملغى غير مرئي بفلتر الاستعلام العام — يُقرأ بـIgnoreFilters
            var expense = _uow.Expenses.FirstOrDefaultIgnoreFilters(
                e => e.Id == id, "CashBox");
            if (expense == null)
                return Result<ExpenseDto>.Failure("المصروف غير موجود", ErrorCodes.NotFound);

            return Result<ExpenseDto>.Success(BuildDto(expense));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving expense {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ أثناء استرجاع بيانات المصروف");
        }
    }

    public Result<PagedResult<ExpenseDto>> GetAll(
        string? search, DateTime? from, DateTime? to, int page, int pageSize,
        bool includeInactive = false)
    {
        try
        {
            System.Linq.Expressions.Expression<Func<Expense, bool>>? predicate = null;

            if (from.HasValue || to.HasValue || !string.IsNullOrWhiteSpace(search))
            {
                predicate = e =>
                    (!from.HasValue || e.ExpenseDate >= from.Value) &&
                    (!to.HasValue || e.ExpenseDate <= to.Value) &&
                    (string.IsNullOrWhiteSpace(search) ||
                     e.ExpenseNo.ToString().Contains(search) ||
                     (e.Notes != null && e.Notes.Contains(search)));
            }

            var (items, totalCount) = _uow.Expenses.GetPaged(
                predicate,
                orderConfig: q => q.OrderByDescending(e => e.ExpenseDate).ThenByDescending(e => e.Id),
                page,
                pageSize,
                ignoreQueryFilters: includeInactive,
                includePaths: new[] { "CashBox" });

            // G8-F1a: أسماء الصناديق تُقرأ عبر IgnoreQueryFilters (الصندوق المعطّل يبقى باسمه)
            var cashBoxNames = GetCashBoxNames(items.Select(e => e.CashBoxId));
            var dtos = items
                .Select(e => MapToDto(e, ResolveName(cashBoxNames, e.CashBoxId, e.CashBox?.Name)))
                .ToList();
            var result = PagedResult<ExpenseDto>.Create(dtos, totalCount, page, pageSize);

            return Result<PagedResult<ExpenseDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving expenses list");
            return Result<PagedResult<ExpenseDto>>.Failure("حدث خطأ أثناء استرجاع قائمة المصروفات");
        }
    }

    public Result<ExpenseDto> Update(int id, UpdateExpenseRequest request, int userId)
    {
        try
        {
            // G8-F1a: الإلغاء مُفلتر من الاستعلام العام — يُقرأ بـIgnoreQueryFilters ليُرفض بالحالة لا «غير موجود»
            var expense = _uow.Expenses.FirstOrDefaultIgnoreFilters(
                e => e.Id == id, "CashBox");
            if (expense == null)
                return Result<ExpenseDto>.Failure("المصروف غير موجود", ErrorCodes.NotFound);

            // G8-F1a: حارس الحالة — الملغى يُرفض بالنص الموحّد قبل أي تعديل (RULE-N167)
            if (expense.Status == InvoiceStatus.Cancelled)
                return Result<ExpenseDto>.Failure("المصروف ملغي بالفعل.", ErrorCodes.InvalidOperation);

            // F-31: لا يُعدَّل مصروف غير مسودة (مرحّل أو ملغي) — المسودات فقط
            if (expense.Status != InvoiceStatus.Draft)
                return Result<ExpenseDto>.Failure(
                    "لا يمكن تعديل مصروف غير مسودة — يمكن تعديل المصروفات المسودة فقط");

            // G8-F1a: تكافؤ مع الـMock — الصندوق يجب أن يكون موجوداً (نفس نمط ونص CreateAsync · RULE-N167)
            if (request.CashBoxId <= 0)
                return Result<ExpenseDto>.Failure("الصندوق مطلوب.", ErrorCodes.ValidationError);
            var cashBoxExists = _uow.CashBoxes.Any(b => b.Id == request.CashBoxId);
            if (!cashBoxExists)
                return Result<ExpenseDto>.Failure("الصندوق غير موجود", ErrorCodes.NotFound);

            expense.Update(
                request.ExpenseDate,
                request.CashBoxId,
                request.Amount,
                request.Notes,
                request.ThirdPartyId,
                request.ThirdPartyKind);

            _uow.SaveChanges();

            _logger.LogInformation("Expense {Id} updated by User {UserId}", id, userId);

            var updated = _uow.Expenses.FirstOrDefault(
                e => e.Id == id, "CashBox");
            return Result<ExpenseDto>.Success(BuildDto(updated ?? expense));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation updating expense {Id}: {Message}", id, ex.Message);
            return Result<ExpenseDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating expense {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ أثناء تحديث المصروف");
        }
    }

    public Result Delete(int id)
    {
        try
        {
            // G8-02-b: قراءة شاملة (بما فيها الملغى) — Find/الفلتر العام يخفي الملغى
            var expense = _uow.Expenses.FirstOrDefaultIgnoreFilters(
                e => e.Id == id);
            if (expense == null)
                return Result.Failure("المصروف غير موجود", ErrorCodes.NotFound);

            // G8-07: حارس مبكر قبل أي كتابة — نفس نص Expense.Cancel() ونفس نص الـMock (RULE-N167)
            if (expense.Status == InvoiceStatus.Cancelled)
                return Result.Failure("المصروف ملغي بالفعل.", ErrorCodes.InvalidOperation);

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — يُعكس بعكس العملية لأرشفة البيانات (RULE-N263)
            if (expense.Status == InvoiceStatus.Posted)
                return Result.Failure("لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس", ErrorCodes.InvalidOperation);

            // G8-F1a: الإلغاء داخل معاملة (نمط CancelAsync) — الحفظ والتغيير ذرّيان (RULE-N213)
            return _uow.ExecuteTransaction<Result>(() =>
            {
                expense.Cancel();
                _uow.SaveChanges();

                _logger.LogInformation("Expense {Id} cancelled (deleted)", id);
                return Result.Success();
            });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation deleting expense {Id}: {Message}", id, ex.Message);
            return Result.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting expense {Id}", id);
            return Result.Failure("حدث خطأ أثناء حذف المصروف");
        }
    }

    public Result<ExpenseDto> Post(int id, int userId)
    {
        return _uow.ExecuteTransaction<Result<ExpenseDto>>(() =>
        {
            try
            {
                // G8-F1a: الإلغاء مُفلتر من الاستعلام العام — يُقرأ بـIgnoreQueryFilters ليُرفض بالحالة لا «غير موجود»
                var expense = _uow.Expenses.FirstOrDefaultIgnoreFilters(
                    e => e.Id == id, "CashBox");
                if (expense == null)
                    return Result<ExpenseDto>.Failure("المصروف غير موجود", ErrorCodes.NotFound);

                // G8-F1a: حارس الحالة — الملغى يُرفض بالنص الموحّد قبل أي كتابة (RULE-N167)
                if (expense.Status == InvoiceStatus.Cancelled)
                    return Result<ExpenseDto>.Failure("المصروف ملغي بالفعل.", ErrorCodes.InvalidOperation);

                // Post the expense entity
                expense.Post();
                _uow.SaveChanges();

                _logger.LogInformation("Expense {Id} posted by User {UserId}", id, userId);

                var posted = _uow.Expenses.FirstOrDefault(
                    e => e.Id == id, "CashBox");
                return Result<ExpenseDto>.Success(BuildDto(posted ?? expense));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation posting expense {Id}: {Message}", id, ex.Message);
                return Result<ExpenseDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting expense {Id}", id);
                return Result<ExpenseDto>.Failure("حدث خطأ أثناء ترحيل المصروف");
            }
        });
    }

    public Result<ExpenseDto> Cancel(int id)
    {
        try
        {
            // G8-02: المصروف الملغى غير مرئي بفلتر الاستعلام العام (ExpenseConfiguration) — يُقرأ بـIgnoreFilters
            var expense = _uow.Expenses.FirstOrDefaultIgnoreFilters(
                e => e.Id == id, "CashBox");
            if (expense == null)
                return Result<ExpenseDto>.Failure("المصروف غير موجود", ErrorCodes.NotFound);

            // G8-07: حارس مبكر قبل المعاملة — نفس نص Expense.Cancel() ونفس نص الـMock (RULE-N167)
            if (expense.Status == InvoiceStatus.Cancelled)
                return Result<ExpenseDto>.Failure("المصروف ملغي بالفعل.", ErrorCodes.InvalidOperation);

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — يُعكس بعكس العملية لأرشفة البيانات (RULE-N263)
            if (expense.Status == InvoiceStatus.Posted)
                return Result<ExpenseDto>.Failure("لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس", ErrorCodes.InvalidOperation);

            return _uow.ExecuteTransaction<Result<ExpenseDto>>(() =>
            {
                // الحفظ والـDTO من الكيان المتتبَّع نفسه — بلا إعادة قراءة تعيد null بعد الإلغاء (G8-02)
                expense.Cancel();
                _uow.SaveChanges();

                _logger.LogInformation("Expense {Id} cancelled", id);

                return Result<ExpenseDto>.Success(BuildDto(expense));
            });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation cancelling expense {Id}: {Message}", id, ex.Message);
            return Result<ExpenseDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling expense {Id}", id);
            return Result<ExpenseDto>.Failure("حدث خطأ أثناء إلغاء المصروف");
        }
    }

    // ─── Private Helpers ─────────────────────────────────

    // ─── G8-F1a: بيت واحد لأسماء الصناديق (RULE-N172) ─────────────────────────────

    /// <summary>
    /// أسماء الصناديق بمفاتيح المعرّفات عبر IgnoreQueryFilters — الصندوق المعطّل يبقى باسمه في
    /// المستندات التاريخية (لا Include مفلتر بـIsActive — RULE-N251).
    /// </summary>
    private Dictionary<int, string> GetCashBoxNames(IEnumerable<int> cashBoxIds)
    {
        var ids = cashBoxIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<int, string>();

        return _uow.CashBoxes.ToList(
                b => ids.Contains(b.Id), null, ignoreQueryFilters: true)
            .ToDictionary(b => b.Id, b => b.Name);
    }

    private static string? ResolveName(Dictionary<int, string> names, int id, string? fallback)
        => names.TryGetValue(id, out var name) ? name : fallback;

    private ExpenseDto BuildDto(Expense expense)
    {
        var names = GetCashBoxNames(new[] { expense.CashBoxId });
        return MapToDto(expense, ResolveName(names, expense.CashBoxId, expense.CashBox?.Name));
    }

    private static ExpenseDto MapToDto(Expense expense, string? cashBoxName = null)
    {
        return new ExpenseDto(
            expense.Id,
            expense.ExpenseNo,
            expense.ExpenseDate,
            expense.CashBoxId,
            cashBoxName ?? expense.CashBox?.Name,
            expense.Amount,
            expense.Notes,
            (byte)expense.Status,
            GetStatusName(expense.Status),
            expense.Status != InvoiceStatus.Cancelled,
            expense.CreatedByUserName,
            expense.UpdatedByUserName,
            expense.ThirdPartyId,
            expense.ThirdPartyKind
        );
    }

    private static string? GetStatusName(InvoiceStatus status) => status switch
    {
        InvoiceStatus.Draft => "مسودة",
        InvoiceStatus.Posted => "مرحّل",
        InvoiceStatus.Cancelled => "ملغي",
        _ => null
    };
}
