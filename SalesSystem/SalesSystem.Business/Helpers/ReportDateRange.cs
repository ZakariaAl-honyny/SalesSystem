namespace SalesSystem.Business.Helpers;

/// <summary>
/// بيت واحد لحدود النطاق الزمني الشامل لليوم الأخير (F-16 — TASK-061):
/// <list type="bullet">
/// <item><c>DateTime</c>: المقارنة نصف مفتوحة <c>[from.Date, EndExclusive(to))</c> — يشمل اليوم الأخير كاملاً.</item>
/// <item><c>DateOnly</c>: المقارنة مغلقة <c>[DateOnly(from), DateOnly(to)]</c> — شاملة بطبيعتها.</item>
/// </list>
/// ويحمي الحد الأقصى <see cref="DateTime.MaxValue"/> من Overflow عند <c>AddDays(1)</c>.
/// </summary>
public static class ReportDateRange
{
    /// <summary>هل نطاق التاريخ صالح؟ (يقارن اليوم وحده — لا الوقت).</summary>
    public static bool IsValid(DateTime from, DateTime to) => from.Date <= to.Date;

    /// <summary>بداية اليوم الأولى (منتصف ليل from).</summary>
    public static DateTime StartDate(DateTime from) => from.Date;

    /// <summary>بداية اليوم التالي لليوم الأخير — حد أعلى حصري آمن عند <see cref="DateTime.MaxValue"/>.</summary>
    public static DateTime EndExclusive(DateTime to)
        => to.Date >= DateTime.MaxValue.Date ? DateTime.MaxValue : to.Date.AddDays(1);

    /// <summary>تحويل DateTime إلى DateOnly بالتاريخ وحده.</summary>
    public static DateOnly ToDateOnly(DateTime value) => DateOnly.FromDateTime(value.Date);
}
