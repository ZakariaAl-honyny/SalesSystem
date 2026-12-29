namespace SalesSystem.Common;

/// <summary>
/// بيانات الاعتماد الافتراضية الموحّدة — البيت الواحد (قرار المالك 2026-12-29 — TASK-094).
/// لا تُكتب كلمة المرور الافتراضية نصّاً حرفياً في أي شاشة أو خدمة أو بذور؛ تُستهلك من هنا فقط.
/// </summary>
public static class DefaultCredentials
{
    /// <summary>
    /// كلمة المرور الافتراضية للمستخدمين الجدد ولإعادة التعيين الإدارية.
    /// تُهشَّر عند الإنشاء/التعيين وتُلزم الشاشة تغييرها عند أول دخول (<c>MustChangePassword = true</c>).
    /// </summary>
    public const string DefaultPassword = "111";
}
