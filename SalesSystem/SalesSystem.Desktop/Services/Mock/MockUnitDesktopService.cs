using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة الوحدات — تعيد بيانات من MockLookupsData.
/// <para>
/// أسماء المنفّذ تُختم هنا كما تختمها القاعدة الحقيقية في
/// <c>SalesDbContext.StampAuditUserNames</c>: <c>CreatedByUserName</c> عند الإضافة،
/// و<c>UpdatedByUserName</c> عند التعديل — من جلسة الواجهة عبر
/// <see cref="SalesSystem.Common.ICurrentUserProvider"/> (نفس مصدر الـBLL/EF).
/// </para>
/// </summary>
public class MockUnitDesktopService : IUnitDesktopService
{
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockUnitDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    public Result<IReadOnlyList<UnitDto>> GetAll(bool includeInactive = false)
    {
        IEnumerable<UnitDto> query = MockLookupsData.Units;

        if (!includeInactive)
            query = query.Where(u => u.IsActive);

        return Result<IReadOnlyList<UnitDto>>.Success(query.ToList().AsReadOnly());
    }

    public Result<UnitDto> GetById(int id)
    {
        var unit = MockLookupsData.Units.FirstOrDefault(u => u.Id == id);
        if (unit is null)
            return Result<UnitDto>.Failure("الوحدة غير موجودة");

        return Result<UnitDto>.Success(unit);
    }

    public Result<UnitDto> Create(CreateUnitRequest r)
    {
        // تكافؤ الرفض مع الـBLL (RULE-N167): الاسم مطلوب
        if (string.IsNullOrWhiteSpace(r.Name))
            return Result<UnitDto>.Failure("اسم الوحدة مطلوب");

        // التحقق من عدم تكرار الاسم — المقارنة في البيت الواحد StringExtensions.SameText (RULE-N169)
        if (MockLookupsData.Units.Any(u => u.Name.SameText(r.Name)))
            return Result<UnitDto>.Failure("اسم الوحدة مستخدم بالفعل");

        var nextId = MockLookupsData.Units.Count > 0
            ? MockLookupsData.Units.Max(u => u.Id) + 1
            : 1;

        var unit = new UnitDto(nextId, r.Name, r.Symbol, true,
            CreatedByUserName: _currentUser.UserName);
        MockLookupsData.Units.Add(unit);

        return Result<UnitDto>.Success(unit);
    }

    public Result<UnitDto> Update(int id, UpdateUnitRequest r)
    {
        var existing = MockLookupsData.Units.FirstOrDefault(u => u.Id == id);
        if (existing is null)
            return Result<UnitDto>.Failure("الوحدة غير موجودة");

        // تكافؤ الرفض مع الـBLL (RULE-N167): الاسم مطلوب
        if (string.IsNullOrWhiteSpace(r.Name))
            return Result<UnitDto>.Failure("اسم الوحدة مطلوب");

        // التحقق من عدم تكرار الاسم (باستثناء السجل الحالي) — المقارنة في البيت الواحد StringExtensions.SameText
        if (MockLookupsData.Units.Any(u => u.Id != id && u.Name.SameText(r.Name)))
            return Result<UnitDto>.Failure("اسم الوحدة مستخدم بالفعل");

        var updated = existing with
        {
            Name = r.Name,
            Symbol = r.Symbol,
            IsActive = r.IsActive,
            // لقطة تاريخية: «أنشأه» لا يُعاد كتابته أبداً عند التعديل
            UpdatedByUserName = _currentUser.UserName
        };

        var index = MockLookupsData.Units.IndexOf(existing);
        MockLookupsData.Units[index] = updated;

        return Result<UnitDto>.Success(updated);
    }

    /// <summary>
    /// حذف الوحدة (تعطيل) — <b>يرفض حذف وحدة مستخدمة في أي صنف</b>
    /// (تكافؤ <c>DeleteBehavior.Restrict</c> في الـBLL — RULE-N167):
    /// المرجع هو <c>MockData.ProductUnits.UnitId</c>.
    /// </summary>
    public Result Delete(int id)
    {
        try
        {
            var existing = MockLookupsData.Units.FirstOrDefault(u => u.Id == id);
            if (existing is null)
                return Result.Failure("الوحدة غير موجودة");

            // التحقق قبل أي تغيير — لا تعطيل لوحدة يعتمد عليها صنف
            if (MockData.ProductUnits.Any(pu => pu.UnitId == id))
                return Result.Failure("لا يمكن حذف وحدة مستخدمة في أصناف.");

            var index = MockLookupsData.Units.IndexOf(existing);
            MockLookupsData.Units[index] = existing with { IsActive = false };

            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure("تعذر حذف الوحدة");
        }
    }

    public Result Reactivate(int id)
    {
        var existing = MockLookupsData.Units.FirstOrDefault(u => u.Id == id);
        if (existing is null)
            return Result.Failure("الوحدة غير موجودة");

        var index = MockLookupsData.Units.IndexOf(existing);
        MockLookupsData.Units[index] = existing with { IsActive = true };

        return Result.Success();
    }
}
