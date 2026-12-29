using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة التصنيفات — تعيد بيانات من MockLookupsData.
/// <para>
/// أسماء المنفّذ تُختم هنا كما تختمها القاعدة الحقيقية في
/// <c>SalesDbContext.StampAuditUserNames</c>: <c>CreatedByUserName</c> عند الإضافة،
/// و<c>UpdatedByUserName</c> عند التعديل — من جلسة الواجهة عبر
/// <see cref="SalesSystem.Common.ICurrentUserProvider"/> (نفس مصدر الـBLL/EF).
/// </para>
/// </summary>
public class MockCategoryDesktopService : ICategoryDesktopService
{
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockCategoryDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    public Result<IReadOnlyList<CategoryDto>> GetAll(bool includeInactive = false)
    {
        IEnumerable<CategoryDto> query = MockLookupsData.Categories;

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        return Result<IReadOnlyList<CategoryDto>>.Success(query.ToList().AsReadOnly());
    }

    public Result<CategoryDto> Create(CreateCategoryRequest r)
    {
        // تكافؤ الرفض مع الـBLL (RULE-N167): الاسم مطلوب
        if (string.IsNullOrWhiteSpace(r.Name))
            return Result<CategoryDto>.Failure("اسم التصنيف مطلوب");

        // التحقق من عدم تكرار الاسم — المقارنة في البيت الواحد StringExtensions.SameText (RULE-N169)
        if (MockLookupsData.Categories.Any(c => c.Name.SameText(r.Name)))
            return Result<CategoryDto>.Failure("اسم التصنيف مستخدم بالفعل");

        var nextId = MockLookupsData.Categories.Count > 0
            ? MockLookupsData.Categories.Max(c => c.Id) + 1
            : 1;

        var category = new CategoryDto(nextId, r.Name, r.Description, true,
            CreatedByUserName: _currentUser.UserName);
        MockLookupsData.Categories.Add(category);

        return Result<CategoryDto>.Success(category);
    }

    public Result<CategoryDto> Update(int id, UpdateCategoryRequest r)
    {
        var existing = MockLookupsData.Categories.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Result<CategoryDto>.Failure("التصنيف غير موجود");

        // تكافؤ الرفض مع الـBLL (RULE-N167): الاسم مطلوب
        if (string.IsNullOrWhiteSpace(r.Name))
            return Result<CategoryDto>.Failure("اسم التصنيف مطلوب");

        // التحقق من عدم تكرار الاسم (باستثناء السجل الحالي) — المقارنة في البيت الواحد StringExtensions.SameText
        if (MockLookupsData.Categories.Any(c => c.Id != id && c.Name.SameText(r.Name)))
            return Result<CategoryDto>.Failure("اسم التصنيف مستخدم بالفعل");

        var updated = existing with
        {
            Name = r.Name,
            Description = r.Description,
            IsActive = r.IsActive,
            // لقطة تاريخية: «أنشأه» لا يُعاد كتابته أبداً عند التعديل
            UpdatedByUserName = _currentUser.UserName
        };

        var index = MockLookupsData.Categories.IndexOf(existing);
        MockLookupsData.Categories[index] = updated;

        return Result<CategoryDto>.Success(updated);
    }

    public Result Delete(int id)
    {
        var existing = MockLookupsData.Categories.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Result.Failure("التصنيف غير موجود");

        var index = MockLookupsData.Categories.IndexOf(existing);
        MockLookupsData.Categories[index] = existing with { IsActive = false };

        return Result.Success();
    }

    public Result Reactivate(int id)
    {
        var existing = MockLookupsData.Categories.FirstOrDefault(c => c.Id == id);
        if (existing is null)
            return Result.Failure("التصنيف غير موجود");

        var index = MockLookupsData.Categories.IndexOf(existing);
        MockLookupsData.Categories[index] = existing with { IsActive = true };

        return Result.Success();
    }
}
