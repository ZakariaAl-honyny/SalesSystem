using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;

namespace SalesSystem.Business.Services;

/// <summary>
/// Service for managing cash boxes and computing their balances from operational documents.
/// Balance is derived from: cash sales, customer receipts, supplier payments, and expenses.
/// </summary>
public class CashBoxService : ICashBoxService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CashBoxService> _logger;

    public CashBoxService(IUnitOfWork uow, ILogger<CashBoxService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    // ═══════════════════════════════════════════════════════════
    // Cash Box CRUD
    // ═══════════════════════════════════════════════════════════

    public Result<List<CashBoxDto>> GetAll(bool includeInactive = false)
    {
        try
        {
            var boxes = _uow.CashBoxes.ToList(
                predicate: null,
                queryConfig: null,
                ignoreQueryFilters: includeInactive);
            var dtos = boxes.Select(MapToDto).ToList();
            return Result<List<CashBoxDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all cash boxes");
            return Result<List<CashBoxDto>>.Failure("حدث خطأ أثناء استرجاع قائمة الصناديق النقدية");
        }
    }

    public Result<CashBoxDto> GetById(int id)
    {
        try
        {
            var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(
                b => b.Id == id);
            if (box == null)
                return Result<CashBoxDto>.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

            return Result<CashBoxDto>.Success(MapToDto(box));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cash box {Id}", id);
            return Result<CashBoxDto>.Failure("حدث خطأ أثناء استرجاع بيانات الصندوق النقدي");
        }
    }

    public Result<CashBoxDto> Create(CreateCashBoxRequest request, int userId)
    {
        return _uow.ExecuteTransaction<Result<CashBoxDto>>(() =>
        {
            try
            {
                // G8-F1b (قرار المالك): فحص تكرار الاسم — نفس نص الـMock (RULE-N167)
                var nameToCheck = request.Name?.Trim() ?? string.Empty;
                if (nameToCheck.Length > 0 &&
                    _uow.CashBoxes.Any(b => b.Name == nameToCheck))
                    return Result<CashBoxDto>.Failure("اسم الصندوق مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                // Opening balance cannot be stored without a receipt mechanism
                if (request.OpeningBalance > 0)
                {
                    _logger.LogWarning(
                        "Opening balance {Amount} requested for new cash box but cannot be stored — no receipt mechanism available",
                        request.OpeningBalance);
                    return Result<CashBoxDto>.Failure(
                        "لا يمكن إنشاء صندوق برصيد افتتاحي — آلية استلام الرصيد غير متوفرة حالياً");
                }

                var box = CashBox.Create(
                    request.Name,
                    description: request.Description,
                    createdByUserName: userId.ToString());

                _uow.CashBoxes.Add(box);
                _uow.SaveChanges();

                _logger.LogInformation(
                    "CashBox created: {Name} (ID: {Id}) by User {UserId}",
                    box.Name, box.Id, userId);

                return Result<CashBoxDto>.Success(MapToDto(box));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation creating cash box: {Message}", ex.Message);
                return Result<CashBoxDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating cash box");
                return Result<CashBoxDto>.Failure("حدث خطأ أثناء إنشاء الصندوق النقدي");
            }
        });
    }

    public Result<CashBoxDto> Update(int id, UpdateCashBoxRequest request, int userId)
    {
        var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(
            b => b.Id == id);
        if (box == null)
            return Result<CashBoxDto>.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

        return _uow.ExecuteTransaction<Result<CashBoxDto>>(() =>
        {
            try
            {
                // G8-F1b (قرار المالك): فحص تكرار الاسم مع استثناء السجل نفسه
                var nameToCheck = request.Name?.Trim() ?? string.Empty;
                if (nameToCheck.Length > 0 &&
                    _uow.CashBoxes.Any(b => b.Name == nameToCheck && b.Id != id))
                    return Result<CashBoxDto>.Failure("اسم الصندوق مستخدم بالفعل", ErrorCodes.DuplicateEntry);

                box.Update(
                    request.Name,
                    description: request.Description);

                _uow.SaveChanges();

                _logger.LogInformation(
                    "CashBox updated: {Name} (ID: {Id}) by User {UserId}",
                    box.Name, id, userId);

                return Result<CashBoxDto>.Success(MapToDto(box));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation updating cash box {Id}: {Message}", id, ex.Message);
                return Result<CashBoxDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cash box {Id}", id);
                return Result<CashBoxDto>.Failure("حدث خطأ أثناء تحديث بيانات الصندوق النقدي");
            }
        });
    }

    public Result Deactivate(int id)
    {
        // G8-07: قراءة IgnoreFilters صريحة (لا FindAsync — غير محسوم تجاه الفلتر العام)
        var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(
            b => b.Id == id);
        if (box == null)
            return Result.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

        // G8-07: حارس مبكر قبل المعاملة — نفس صيغة حارس RestoreAsync ونفس نص الـMock (RULE-N167)
        if (!box.IsActive)
            return Result.Failure("الصندوق النقدي معطّل بالفعل");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                box.MarkAsDeleted();
                _uow.SaveChanges();

                _logger.LogInformation(
                    "CashBox deactivated: {Name} (ID: {Id})",
                    box.Name, id);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation deactivating cash box {Id}: {Message}", id, ex.Message);
                return Result.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating cash box {Id}", id);
                return Result.Failure("حدث خطأ أثناء إلغاء تنشيط الصندوق النقدي");
            }
        });
    }

    public Result PermanentDelete(int id)
    {
        var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(
            b => b.Id == id);
        if (box == null)
            return Result.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

        // Check for operational references
        var hasSales = _uow.SalesInvoices.Any(
            si => si.CashBoxId == id);
        if (hasSales)
            return Result.Failure(
                "لا يمكن حذف الصندوق نهائياً — لديه فواتير مبيعات مرتبطة");

        var hasReceipts = _uow.CustomerReceipts.Any(
            cr => cr.CashBoxId == id);
        if (hasReceipts)
            return Result.Failure(
                "لا يمكن حذف الصندوق نهائياً — لديه سندات قبض مرتبطة");

        var hasPayments = _uow.SupplierPayments.Any(
            sp => sp.CashBoxId == id);
        if (hasPayments)
            return Result.Failure(
                "لا يمكن حذف الصندوق نهائياً — لديه مدفوعات مرتبطة");

        var hasExpenses = _uow.Expenses.Any(
            e => e.CashBoxId == id);
        if (hasExpenses)
            return Result.Failure(
                "لا يمكن حذف الصندوق نهائياً — لديه مصروفات مرتبطة");

        // TASK-084: سندات العكس النقدي تشير إلى الصندوق بـFK Restrict ⇒ لا حذف نهائي بصندوق له عكوس
        var hasReversals = _uow.CashReversals.Any(
            r => r.CashBoxId == id);
        if (hasReversals)
            return Result.Failure(
                "لا يمكن حذف الصندوق نهائياً — لديه سندات عكس مرتبطة");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                _uow.CashBoxes.DeleteRange(new[] { box });
                _uow.SaveChanges();

                _logger.LogInformation(
                    "CashBox permanently deleted: {Name} (ID: {Id})",
                    box.Name, id);
                return Result.Success();
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error permanently deleting cash box {Id}", id);
                return Result.Failure("لا يمكن حذف الصندوق — بيانات مرتبطة في قاعدة البيانات");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error permanently deleting cash box {Id}", id);
                return Result.Failure("حدث خطأ أثناء حذف الصندوق النقدي نهائياً");
            }
        });
    }

    public Result Restore(int id)
    {
        var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(
            b => b.Id == id);
        if (box == null)
            return Result.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

        if (box.IsActive)
            return Result.Failure("الصندوق النقدي نشط بالفعل");

        return _uow.ExecuteTransaction<Result>(() =>
        {
            try
            {
                box.Restore();
                _uow.SaveChanges();

                _logger.LogInformation(
                    "CashBox restored: {Name} (ID: {Id})",
                    box.Name, id);
                return Result.Success();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error restoring cash box {Id}", id);
                return Result.Failure("حدث خطأ أثناء استعادة الصندوق النقدي");
            }
        });
    }

    // ═══════════════════════════════════════════════════════════
    // Balance Computation
    // ═══════════════════════════════════════════════════════════

    /// <summary>
    /// D-07-2 (F-03): رصيد الصندوق من المصدر النقدي الموحّد <see cref="CashMovementCalculator"/> —
    /// كل حركات النقد المدفوعة فعلاً حتى تاريخ اليوم (مبيعات/مختلط PaidAmount · سندات قبض · مردودات مرتجع بيع ·
    /// دفعات موردين · فواتير شراء مدفوعة من الصندوق · مصروفات · استرداد مرتجع شراء).
    /// يتطابق مع <c>CashBoxReportService.GetCashBoxSummaryAsync</c> لنفس الصندوق/التاريخ.
    /// </summary>
    public Result<decimal> GetBalance(int cashBoxId)
    {
        try
        {
            // G8-F1b: قراءة شاملة (الصندوق المعطَّل يبقى مرئياً — كـGetByIdAsync)
            var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(b => b.Id == cashBoxId);
            if (box == null)
                return Result<decimal>.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

            var summary = CashMovementCalculator.Compute(_uow, cashBoxId, from: null, to: DateTime.Today);
            var balance = summary.ClosingBalance;

            _logger.LogInformation(
                "CashBox {Id} balance computed: {Balance} (Income: {Income}, Expense: {Expense})",
                cashBoxId, balance, summary.TotalIncome, summary.TotalExpense);

            return Result<decimal>.Success(balance);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error computing balance for cash box {CashBoxId}", cashBoxId);
            return Result<decimal>.Failure("حدث خطأ أثناء حساب رصيد الصندوق النقدي");
        }
    }

    /// <summary>
    /// G8-N2: حركات الصندوق **التفصيلية** للفترة [from، to] من نفس المصدر الموحّد
    /// <see cref="CashMovementCalculator"/> الذي يحسب منه <see cref="GetBalance"/> —
    /// لا حساب ثانٍ ولا نسخة من المعادلة (RULE-N172). مجموع صافيها حتى اليوم = الرصيد المُعيد أدناه.
    /// </summary>
    public Result<IReadOnlyList<CashBoxMovementDto>> GetMovements(
        int cashBoxId, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            // G8-F1b: قراءة شاملة (الصندوق المعطَّل يبقى مرئياً — كـGetByIdAsync)
            var box = _uow.CashBoxes.FirstOrDefaultIgnoreFilters(b => b.Id == cashBoxId);
            if (box == null)
                return Result<IReadOnlyList<CashBoxMovementDto>>.Failure("الصندوق النقدي غير موجود", ErrorCodes.NotFound);

            var movements = CashMovementCalculator.GetMovements(_uow, cashBoxId, from, to);

            return Result<IReadOnlyList<CashBoxMovementDto>>.Success(movements);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading movements for cash box {CashBoxId}", cashBoxId);
            return Result<IReadOnlyList<CashBoxMovementDto>>.Failure("حدث خطأ أثناء تحميل حركات الصندوق النقدي");
        }
    }

    // ═══════════════════════════════════════════════════════════
    // Transfer (Not Supported)
    // ═══════════════════════════════════════════════════════════

    /// <summary>
    /// Transfer between cash boxes is not supported without a voucher or transaction mechanism.
    /// Returns a failure with an Arabic message explaining the limitation.
    /// </summary>
    public Result Transfer(CashTransferRequest request, int userId)
    {
        _logger.LogWarning(
            "TransferAsync called but is not supported — no voucher mechanism available. Request: {Amount} from {SourceId} to {DestId}",
            request.Amount, request.SourceCashBoxId, request.DestinationCashBoxId);

        return Result.Failure(
            "التحويل بين الصناديق غير مدعوم في هذا الإصدار — لا يوجد مستند تحويل نقدية بين صندوقين");
    }

    // ═══════════════════════════════════════════════════════════
    // Mapping Helpers
    // ═══════════════════════════════════════════════════════════

    private static CashBoxDto MapToDto(CashBox box)
    {
        return new CashBoxDto(
            box.Id,
            box.Name,
            box.Description,
            box.IsActive,
            box.CreatedByUserName,
            box.UpdatedByUserName
        );
    }
}
