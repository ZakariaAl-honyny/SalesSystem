using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

/// <summary>
/// عقد الشاشة المكتبية لألوان النظام (المرحلة أ: تنفيذه الوحيد <c>MockThemeColorDesktopService</c>).
/// كل الطرق تُعيد <see cref="Result"/> — لا استثناءات تعبر هذا العقد.
/// </summary>
public interface IThemeColorDesktopService
{
    /// <summary>قراءة الألوان الحالية (23 مفتاحاً بصيغة <c>#RRGGBB</c>).</summary>
    Result<ThemeColorSettings> Get();

    /// <summary>حفظ مجموعة ألوان كاملة بعد التحقق منها (كل المفاتيح أو لا شيء).</summary>
    Result Save(ThemeColorSettings settings);

    /// <summary>إرجاع كل الألوان إلى قيمها الافتراضية.</summary>
    Result ResetToDefaults();
}
