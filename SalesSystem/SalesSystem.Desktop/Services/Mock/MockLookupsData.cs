using SalesSystem.DTO;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية للتصنيفات والوحدات — بيانات أساسية لاختبار الواجهة بدون API.
/// <para>
/// أسماء المنفّذ (<c>CreatedByUserName</c>/<c>UpdatedByUserName</c>) لقطة نصية تاريخية كما في
/// القاعدة الحقيقية (<c>SalesDbContext.StampAuditUserNames</c>) — مأخوذة من أسماء المستخدمين
/// المزروعين في <c>MockSecurityData</c>، فتُظهر الشبكة عمودَي «أنشأه» و«آخر تعديل» بلا قاعدة بيانات.
/// </para>
/// </summary>
internal static class MockLookupsData
{
    // ═══════════════════════════════════════════════
    // التصنيفات — Categories (8 تصنيفات)
    // ═══════════════════════════════════════════════
    public static List<CategoryDto> Categories { get; } = new()
    {
        new CategoryDto(1, "مشروبات ومياه",     "المشروبات الغازية والعصائر والمياه المعدنية",     IsActive: true,
            CreatedByUserName: "مدير النظام"),
        new CategoryDto(2, "منتجات ألبان",      "الحليب والزبادي والجبنة والقشطة ومنتجات الألبان", IsActive: true,
            CreatedByUserName: "مدير النظام",
            UpdatedByUserName: "أحمد علي عبده"),
        new CategoryDto(3, "حلويات وبسكويتات",  "البسكويت والشوكولاتة والحلويات والكيك",           IsActive: true,
            CreatedByUserName: "أحمد علي عبده"),
        new CategoryDto(4, "مواد غذائية",       "الأرز والسكر والزيت والدقيق والمعكرونة والتوابل", IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي",
            UpdatedByUserName: "أحمد علي عبده"),
        new CategoryDto(5, "معلبات",            "التونة والمعجون والمخللات والفواكه المعلبة",       IsActive: true,
            CreatedByUserName: "مدير النظام"),
        new CategoryDto(6, "منظفات",            "مساحيق الغسيل والصابون والمطهرات ومنظفات الأسطح", IsActive: true,
            CreatedByUserName: "خالد صالح القاضي"),
        new CategoryDto(7, "أدوات منزلية",      "الأكياس والممسحة والأدوات البلاستيكية والزجاجية", IsActive: true,
            CreatedByUserName: "مدير النظام",
            UpdatedByUserName: "سامي عبدالملك الجوفي"),
        new CategoryDto(8, "عام",               "أصناف متنوعة لا تنتمي لتصنيف محدد",               IsActive: true,
            CreatedByUserName: "مدير النظام")
    };

    // ═══════════════════════════════════════════════
    // الوحدات — Units (8 وحدات)
    // ═══════════════════════════════════════════════
    // TODO: Description removed from UnitDto — الوصف لم يعد جزءاً من DTO الوحدة
    public static List<UnitDto> Units { get; } = new()
    {
        new UnitDto(1, "حبة",   "حبة",   IsActive: true,
            CreatedByUserName: "مدير النظام"),
        new UnitDto(2, "كرتون", "كرتون", IsActive: true,
            CreatedByUserName: "مدير النظام",
            UpdatedByUserName: "خالد صالح القاضي"),
        new UnitDto(3, "باكت",  "باكت",  IsActive: true,
            CreatedByUserName: "أحمد علي عبده"),
        new UnitDto(4, "كيس",   "كيس",   IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي"),
        new UnitDto(5, "علبة",  "علبة",  IsActive: true,
            CreatedByUserName: "مدير النظام"),
        new UnitDto(6, "طقم",   "طقم",   IsActive: true,
            CreatedByUserName: "مدير النظام",
            UpdatedByUserName: "أحمد علي عبده"),
        new UnitDto(7, "رول",   "رول",   IsActive: true,
            CreatedByUserName: "خالد صالح القاضي"),
        new UnitDto(8, "كجم",   "كجم",   IsActive: true,
            CreatedByUserName: "مدير النظام")
    };
}
