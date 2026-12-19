using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة العملاء — تعيد بيانات من MockData.
/// <para>
/// أسماء المنفّذ تُختم هنا كما تختمها القاعدة الحقيقية في
/// <c>SalesDbContext.StampAuditUserNames</c>: <c>CreatedByUserName</c> عند الإضافة،
/// و<c>UpdatedByUserName</c> عند التعديل — من جلبة الواجهة عبر
/// <see cref="SalesSystem.Common.ICurrentUserProvider"/> (نفس مصدر الـBLL/EF).
/// </para>
/// </summary>
public class MockCustomerDesktopService : ICustomerDesktopService
{
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockCustomerDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    public Task<Result<IReadOnlyList<CustomerDto>>> GetAllAsync(string? search = null, bool includeInactive = false, CancellationToken ct = default)
    {
        IEnumerable<CustomerDto> query = MockData.Customers;

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(c =>
                c.Name.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                (c.Phone != null && c.Phone.Contains(s)) ||
                (c.Email != null && c.Email.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        return Task.FromResult(Result<IReadOnlyList<CustomerDto>>.Success(query.ToList().AsReadOnly()));
    }

    public Task<Result<CustomerDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var customer = MockData.Customers.FirstOrDefault(c => c.Id == id);
        return customer is null
            ? Task.FromResult(Result<CustomerDto>.Failure("العميل غير موجود"))
            : Task.FromResult(Result<CustomerDto>.Success(customer));
    }

    // ── تكافؤ الرفض مع الـBLL (RULE-N167): المقارنة النصية في البيت الواحد StringExtensions.SameText ──
    private static bool _NameExists(string? name, int? exceptId)
        => !string.IsNullOrWhiteSpace(name) &&
           MockData.Customers.Any(c => c.Id != exceptId &&
               c.Name.SameText(name));

    private static bool _PhoneExists(string? phone, int? exceptId)
        => !string.IsNullOrWhiteSpace(phone) &&
           MockData.Customers.Any(c => c.Id != exceptId && !string.IsNullOrWhiteSpace(c.Phone) &&
               c.Phone.SameText(phone));

    public Task<Result<CustomerDto>> CreateAsync(CreateCustomerRequest r, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(r.Name))
            return Task.FromResult(Result<CustomerDto>.Failure("اسم العميل مطلوب"));

        if (_NameExists(r.Name, null))
            return Task.FromResult(Result<CustomerDto>.Failure("اسم العميل مستخدم بالفعل"));

        if (_PhoneExists(r.Phone, null))
            return Task.FromResult(Result<CustomerDto>.Failure("رقم الهاتف مستخدم بالفعل"));

        var nextId = MockData.Customers.Max(c => c.Id) + 1;
        var customer = new CustomerDto(
            Id: nextId, Name: r.Name, Phone: r.Phone, Email: r.Email,
            Address: r.Address, CreditLimit: r.CreditLimit,
            IsActive: true, Notes: r.Notes,
            CreatedByUserName: _currentUser.UserName);
        MockData.Customers.Add(customer);
        return Task.FromResult(Result<CustomerDto>.Success(customer));
    }

    public Task<Result<CustomerDto>> UpdateAsync(int id, UpdateCustomerRequest r, CancellationToken ct = default)
    {
        var existing = MockData.Customers.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Task.FromResult(Result<CustomerDto>.Failure("العميل غير موجود"));

        if (string.IsNullOrWhiteSpace(r.Name))
            return Task.FromResult(Result<CustomerDto>.Failure("اسم العميل مطلوب"));

        if (_NameExists(r.Name, id))
            return Task.FromResult(Result<CustomerDto>.Failure("اسم العميل مستخدم بالفعل"));

        if (_PhoneExists(r.Phone, id))
            return Task.FromResult(Result<CustomerDto>.Failure("رقم الهاتف مستخدم بالفعل"));

        var updated = existing with
        {
            Name = r.Name,
            Phone = r.Phone,
            Email = r.Email,
            Address = r.Address,
            Notes = r.Notes,
            CreditLimit = r.CreditLimit,
            IsActive = r.IsActive,
            // CreatedByUserName يبقى كما هو (لا يُعاد كتابته أبداً في التعديل)
            UpdatedByUserName = _currentUser.UserName
        };

        var index = MockData.Customers.IndexOf(existing);
        MockData.Customers[index] = updated;
        return Task.FromResult(Result<CustomerDto>.Success(updated));
    }

    public Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = MockData.Customers.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Task.FromResult(Result.Failure("العميل غير موجود"));

        var index = MockData.Customers.IndexOf(existing);
        MockData.Customers[index] = existing with { IsActive = false };
        return Task.FromResult(Result.Success());
    }

    public Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
    {
        var existing = MockData.Customers.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Task.FromResult(Result.Failure("العميل غير موجود"));

        var index = MockData.Customers.IndexOf(existing);
        MockData.Customers[index] = existing with { IsActive = true };
        return Task.FromResult(Result.Success());
    }
}
