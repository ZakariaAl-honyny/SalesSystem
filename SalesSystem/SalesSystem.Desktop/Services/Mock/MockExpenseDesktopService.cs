using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة المصروفات — تعيد بيانات من MockExpensesData.
/// </summary>
public class MockExpenseDesktopService : IExpenseDesktopService
{
    // TASK-007 — الختم يأتي من المستخدم الفعّال في الجلسة، تماماً كما يفعل SalesDbContext.
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockExpenseDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    // RULE-N167 — نصوص الرفض العربية في مكان واحد داخل الملف (RULE-N169).
    private const string NotFoundError = "المصروف غير موجود";
    // G8-F6 — النص حرفياً كما في BLL (Expense.cs:51,118 · بيان العملية مطلوب — قرار المالك)
    private const string ZeroAmountError = "المبلغ يجب أن يكون أكبر من الصفر.";
    private const string NotesRequiredError = "بيان العملية مطلوب.";
    // G8-F6 — حارس الصندوق: نفس نص ExpenseService.CreateAsync:36,40 حرفياً (RULE-N167)
    private const string CashBoxRequiredError = "الصندوق مطلوب.";
    private const string CashBoxNotFoundError = "الصندوق غير موجود";
    private const string UnexpectedError = "تعذر تنفيذ العملية على المصروف. يرجى إعادة المحاولة.";
    private const string AlreadyCancelledError = "المصروف ملغي بالفعل.";
    private const string UpdateNonDraftError = "لا يمكن تعديل مصروف غير مسودة — يمكن تعديل المصروفات المسودة فقط";
    private const string PostNonDraftError = "فقط المصروفات المسودة يمكن ترحيلها.";
    // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه (حذفاً أو إلغاءً) — نفس نص BLL حرفياً
    private const string CancelPostedError = "لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس";

    public Task<Result<IReadOnlyList<ExpenseDto>>> GetAllAsync(
        string? search = null, DateTime? from = null, DateTime? to = null,
        bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            IEnumerable<ExpenseDto> query = MockExpensesData.Expenses;

            // G8-03/G8-N6 — مطابقة فلتر الاستعلام في الباك-إند: الملغى (Status == 3) يُستبعد ما لم يُطلب includeInactive
            if (!includeInactive)
                query = query.Where(e => e.Status != 3);

            if (from.HasValue)
                query = query.Where(e => e.ExpenseDate >= from.Value);

            if (to.HasValue)
                query = query.Where(e => e.ExpenseDate <= to.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                // G8-F6 — تكافؤ مع ExpenseService.GetAllAsync:128-130 (ExpenseNo و Notes فقط — لا CashBoxName)
                query = query.Where(e =>
                    e.ExpenseNo.ToString().Contains(search) ||
                    (e.Notes ?? "").Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var result = query.OrderByDescending(e => e.ExpenseDate).ThenByDescending(e => e.Id).ToList().AsReadOnly();
            return Task.FromResult(Result<IReadOnlyList<ExpenseDto>>.Success(result));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<IReadOnlyList<ExpenseDto>>.Failure(UnexpectedError));
        }
    }

    public Task<Result<ExpenseDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var expense = MockExpensesData.Expenses.FirstOrDefault(e => e.Id == id);
            return expense is null
                ? Task.FromResult(Result<ExpenseDto>.Failure(NotFoundError))
                : Task.FromResult(Result<ExpenseDto>.Success(expense));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<ExpenseDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result<ExpenseDto>> CreateAsync(CreateExpenseRequest request, CancellationToken ct = default)
    {
        try
        {
            // RULE-N167 — الرفض نفسه الذي سيرفضه الباك-إند: صندوق مفقود/غير موجود · مبلغ صفر/سالب · بيان مفقود.
            // G8-F6 — حارس الصندوق أولاً كما ExpenseService.CreateAsync:35-40
            if (request.CashBoxId <= 0)
                return Task.FromResult(Result<ExpenseDto>.Failure(CashBoxRequiredError));

            // G8-R1 — الباك-إند يفحص بـAnyAsync المفلتر بـIsActive ⇒ الصندوق المعطَّل يُرفض «الصندوق غير موجود»
            if (!MockData.CashBoxes.Any(b => b.Id == request.CashBoxId && b.IsActive))
                return Task.FromResult(Result<ExpenseDto>.Failure(CashBoxNotFoundError));

            if (request.Amount <= 0m)
                return Task.FromResult(Result<ExpenseDto>.Failure(ZeroAmountError));

            if (string.IsNullOrWhiteSpace(request.Notes))
                return Task.FromResult(Result<ExpenseDto>.Failure(NotesRequiredError));

            // D-08 — رقم المصروف المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (request.ExpenseNo is int requestedExpenseNo)
            {
                if (requestedExpenseNo <= 0)
                    return Task.FromResult(Result<ExpenseDto>.Failure(DocumentNumberHelper.InvalidNumberMessage));
                if (MockExpensesData.Expenses.Any(e => e.ExpenseNo == requestedExpenseNo))
                    return Task.FromResult(Result<ExpenseDto>.Failure("رقم المصروف مستخدم بالفعل"));
            }

            var nextId = MockExpensesData.Expenses.Count > 0
                ? MockExpensesData.Expenses.Max(e => e.Id) + 1
                : 1;

            var nextExpenseNo = request.ExpenseNo is int enteredExpenseNo && enteredExpenseNo > 0
                ? enteredExpenseNo
                : (MockExpensesData.Expenses.Count > 0
                    ? MockExpensesData.Expenses.Max(e => e.ExpenseNo) + 1
                    : 1001);

            var cashBox = MockData.CashBoxes.FirstOrDefault(c => c.Id == request.CashBoxId);

            var expense = new ExpenseDto(
                Id: nextId,
                ExpenseNo: nextExpenseNo,
                ExpenseDate: request.ExpenseDate,
                CashBoxId: request.CashBoxId,
                CashBoxName: cashBox?.Name,
                Amount: request.Amount,
                Notes: request.Notes,
                Status: 1,
                StatusName: "مسودة",
                IsActive: true,
                CreatedByUserName: _currentUser.UserName
            );

            MockExpensesData.Expenses.Add(expense);
            return Task.FromResult(Result<ExpenseDto>.Success(expense));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<ExpenseDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result<ExpenseDto>> UpdateAsync(int id, UpdateExpenseRequest request, CancellationToken ct = default)
    {
        try
        {
            var existing = MockExpensesData.Expenses.FirstOrDefault(e => e.Id == id);
            if (existing is null)
                return Task.FromResult(Result<ExpenseDto>.Failure(NotFoundError));

            // G8-R1 — الملغى يُرفض بالنص الموحّد كما ExpenseService.UpdateAsync:169-170 (RULE-N167)
            if (existing.Status == 3)
                return Task.FromResult(Result<ExpenseDto>.Failure(AlreadyCancelledError));

            // G8-N6 — نفس نص حارس الـBLL (ExpenseService.UpdateAsync — F-31)
            if (existing.Status != 1)
                return Task.FromResult(Result<ExpenseDto>.Failure(UpdateNonDraftError));

            // RULE-N167 — صندوق مفقود/غير موجود · مبلغ صفر/سالب · بيان مفقود.
            // G8-F6 — حارس الصندوق كما Expense.Update:115-116 + وجود الصندوق
            if (request.CashBoxId <= 0)
                return Task.FromResult(Result<ExpenseDto>.Failure(CashBoxRequiredError));

            // G8-R1 — الباك-إند يفحص بـAnyAsync المفلتر بـIsActive ⇒ الصندوق المعطَّل يُرفض «الصندوق غير موجود»
            if (!MockData.CashBoxes.Any(b => b.Id == request.CashBoxId && b.IsActive))
                return Task.FromResult(Result<ExpenseDto>.Failure(CashBoxNotFoundError));

            if (request.Amount <= 0m)
                return Task.FromResult(Result<ExpenseDto>.Failure(ZeroAmountError));

            if (string.IsNullOrWhiteSpace(request.Notes))
                return Task.FromResult(Result<ExpenseDto>.Failure(NotesRequiredError));

            var cashBox = MockData.CashBoxes.FirstOrDefault(c => c.Id == request.CashBoxId);

            var updated = existing with
            {
                ExpenseDate = request.ExpenseDate,
                CashBoxId = request.CashBoxId,
                CashBoxName = cashBox?.Name ?? existing.CashBoxName,
                Amount = request.Amount,
                Notes = request.Notes,
                UpdatedByUserName = _currentUser.UserName
            };

            var index = MockExpensesData.Expenses.IndexOf(existing);
            MockExpensesData.Expenses[index] = updated;
            return Task.FromResult(Result<ExpenseDto>.Success(updated));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<ExpenseDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockExpensesData.Expenses.FirstOrDefault(e => e.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure(NotFoundError));

            // G8-07 — حارس «ملغي بالفعل» قبل أي كتابة — نفس نص ExpenseService.DeleteAsync/الـMock
            if (existing.Status == 3)
                return Task.FromResult(Result.Failure(AlreadyCancelledError));

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — نفس نص BLL حرفياً
            if (existing.Status == 2)
                return Task.FromResult(Result.Failure(CancelPostedError));

            var index = MockExpensesData.Expenses.IndexOf(existing);
            MockExpensesData.Expenses[index] = existing with
            {
                Status = 3,
                StatusName = "ملغي",
                IsActive = false
            };
            return Task.FromResult(Result.Success());
        }
        catch (Exception)
        {
            return Task.FromResult(Result.Failure(UnexpectedError));
        }
    }

    public Task<Result<ExpenseDto>> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockExpensesData.Expenses.FirstOrDefault(e => e.Id == id);
            if (existing is null)
                return Task.FromResult(Result<ExpenseDto>.Failure(NotFoundError));

            // G8-R1 — الملغى يُرفض بالنص الموحّد كما ExpenseService.PostAsync:265-266 (RULE-N167)
            if (existing.Status == 3)
                return Task.FromResult(Result<ExpenseDto>.Failure(AlreadyCancelledError));

            if (existing.Status != 1)
                return Task.FromResult(Result<ExpenseDto>.Failure(PostNonDraftError));

            var index = MockExpensesData.Expenses.IndexOf(existing);
            MockExpensesData.Expenses[index] = existing with
            {
                Status = 2,
                StatusName = "مرحّل"
            };

            return Task.FromResult(Result<ExpenseDto>.Success(MockExpensesData.Expenses[index]));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<ExpenseDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result<ExpenseDto>> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockExpensesData.Expenses.FirstOrDefault(e => e.Id == id);
            if (existing is null)
                return Task.FromResult(Result<ExpenseDto>.Failure(NotFoundError));

            if (existing.Status == 3)
                return Task.FromResult(Result<ExpenseDto>.Failure(AlreadyCancelledError));

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — نفس نص BLL حرفياً (RULE-N167)
            if (existing.Status == 2)
                return Task.FromResult(Result<ExpenseDto>.Failure(CancelPostedError));

            var index = MockExpensesData.Expenses.IndexOf(existing);
            MockExpensesData.Expenses[index] = existing with
            {
                Status = 3,
                StatusName = "ملغي",
                IsActive = false
            };

            return Task.FromResult(Result<ExpenseDto>.Success(MockExpensesData.Expenses[index]));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<ExpenseDto>.Failure(UnexpectedError));
        }
    }
}
