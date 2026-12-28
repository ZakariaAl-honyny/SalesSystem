using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة الموردين — تعيد بيانات من MockSuppliersData.
/// <para>
/// أسماء المنفّذ تُختم هنا كما تختمها القاعدة الحقيقية في
/// <c>SalesDbContext.StampAuditUserNames</c>: <c>CreatedByUserName</c> عند الإضافة،
/// و<c>UpdatedByUserName</c> عند التعديل — من جلبة الواجهة عبر
/// <see cref="SalesSystem.Common.ICurrentUserProvider"/> (نفس مصدر الـBLL/EF).
/// </para>
/// </summary>
public class MockSupplierDesktopService : ISupplierDesktopService
{
    /// <summary>المستند المرحّل فقط (Draft = 1, Posted = 2, Cancelled = 3) — نفس شرط PartyBalanceCalculator.</summary>
    private const byte Posted = 2;

    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockSupplierDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    public Task<Result<IReadOnlyList<SupplierDto>>> GetAllAsync(string? search = null, bool includeInactive = false, CancellationToken ct = default)
    {
        IEnumerable<SupplierDto> query = MockSuppliersData.Suppliers;

        if (!includeInactive)
            query = query.Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(sup =>
                sup.Name.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                (sup.Phone != null && sup.Phone.Contains(s)) ||
                // TODO: Company removed from SupplierDto and requests.
                (sup.Email != null && sup.Email.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        var rows = query
            .Select(s => s with { CurrentBalance = _CurrentBalanceOf(s.Id) })
            .ToList()
            .AsReadOnly();

        return Task.FromResult(Result<IReadOnlyList<SupplierDto>>.Success(rows));
    }

    public Task<Result<SupplierDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var supplier = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == id);
        return supplier is null
            ? Task.FromResult(Result<SupplierDto>.Failure("المورد غير موجود"))
            : Task.FromResult(Result<SupplierDto>.Success(
                supplier with { CurrentBalance = _CurrentBalanceOf(supplier.Id) }));
    }

    /// <summary>
    /// رصيد المورد من المستندات المرحّلة — نفس معادلة <c>PartyBalanceCalculator.GetSupplierBalancesAsync</c>
    /// و<c>MockReportDesktopService.GetSupplierBalancesAsync</c> (RULE-N169/N172):
    /// <c>Σ Posted PurchaseInvoices (NetTotal − PaidAmount) − Σ Posted PurchaseReturns net − Σ Posted SupplierPayments.Amount</c>
    /// — TASK-088: يُخصم من المدفوعات مجموع عكوس سندات الصرف المرحّلة (T4) من بيت العكس الواحد
    /// (<see cref="MockCashBoxReportDesktopService.PostedSupplierPaymentReversals"/>).
    /// </summary>
    private static decimal _CurrentBalanceOf(int supplierId)
    {
        var unpaidPurchases = MockPurchasesData.Purchases
            .Where(p => p.Status == Posted && p.SupplierId == supplierId)
            .Sum(p => p.NetTotal - p.PaidAmount);

        var returns = MockReturnsData.PurchaseReturns
            .Where(r => r.Status == Posted && r.SupplierId == supplierId)
            .Sum(MockCashBoxReportDesktopService.PurchaseReturnNetAmount);

        var payments = MockSupplierPaymentsData.Payments
            .Where(p => p.Status == Posted && p.SupplierId == supplierId)
            .Sum(p => p.Amount);

        var reversedPayments = MockCashBoxReportDesktopService.PostedSupplierPaymentReversals(supplierId);

        return Math.Round(unpaidPurchases - returns - (payments - reversedPayments), 2, MidpointRounding.AwayFromZero);
    }

    // ── تكافؤ الرفض مع الـBLL (RULE-N167): المقارنة النصية في البيت الواحد StringExtensions.SameText ──
    private static bool _NameExists(string? name, int? exceptId)
        => !string.IsNullOrWhiteSpace(name) &&
           MockSuppliersData.Suppliers.Any(s => s.Id != exceptId &&
               s.Name.SameText(name));

    public Task<Result<SupplierDto>> CreateAsync(CreateSupplierRequest r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.Name))
            return Task.FromResult(Result<SupplierDto>.Failure("اسم المورد مطلوب"));

        if (_NameExists(r.Name, null))
            return Task.FromResult(Result<SupplierDto>.Failure("اسم المورد مستخدم بالفعل"));

        var nextId = MockSuppliersData.Suppliers.Count > 0 ? MockSuppliersData.Suppliers.Max(s => s.Id) + 1 : 1;

        var supplier = new SupplierDto(
            Id: nextId, Name: r.Name, Phone: r.Phone, Email: r.Email,
            Address: r.Address, Notes: r.Notes,
            CreditLimit: r.CreditLimit, IsActive: true,
            CategoryId: r.CategoryId,
            CreatedByUserName: _currentUser.UserName);

        MockSuppliersData.Suppliers.Add(supplier);
        return Task.FromResult(Result<SupplierDto>.Success(supplier));
    }

    public Task<Result<SupplierDto>> UpdateAsync(int id, UpdateSupplierRequest r, CancellationToken ct = default)
    {
        var existing = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing is null)
            return Task.FromResult(Result<SupplierDto>.Failure("المورد غير موجود"));

        if (string.IsNullOrWhiteSpace(r.Name))
            return Task.FromResult(Result<SupplierDto>.Failure("اسم المورد مطلوب"));

        if (_NameExists(r.Name, id))
            return Task.FromResult(Result<SupplierDto>.Failure("اسم المورد مستخدم بالفعل"));

        var updated = existing with
        {
            Name = r.Name,
            Phone = r.Phone,
            Email = r.Email,
            Address = r.Address,
            Notes = r.Notes,
            CreditLimit = r.CreditLimit,
            IsActive = r.IsActive,
            CategoryId = r.CategoryId,
            CurrentBalance = _CurrentBalanceOf(id),
            // CreatedByUserName يبقى كما هو (لا يُعاد كتابته أبداً في التعديل)
            UpdatedByUserName = _currentUser.UserName
        };

        var index = MockSuppliersData.Suppliers.IndexOf(existing);
        MockSuppliersData.Suppliers[index] = updated;
        return Task.FromResult(Result<SupplierDto>.Success(updated));
    }

    public Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing is null)
            return Task.FromResult(Result.Failure("المورد غير موجود"));

        var index = MockSuppliersData.Suppliers.IndexOf(existing);
        MockSuppliersData.Suppliers[index] = existing with { IsActive = false };
        return Task.FromResult(Result.Success());
    }

    public Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing is null)
            return Task.FromResult(Result.Failure("المورد غير موجود"));

        var index = MockSuppliersData.Suppliers.IndexOf(existing);
        MockSuppliersData.Suppliers[index] = existing with { IsActive = true };
        return Task.FromResult(Result.Success());
    }
}
