using SalesSystem.Desktop.Services.Interfaces;
using Serilog;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لإلغاء مسودة تسوية مخزنية أُنشئت في محاولة ترحيل فاشلة
/// (<c>RULE-N169</c>…<c>RULE-N172</c>): يحاول <c>CancelAsync</c> بهدوء بلا رسالة ولا إسقاط للشاشة،
/// ويسجّل النتيجة في Serilog (تحذير عند فشل النتيجة · خطأ عند الاستثناء)، ولا يرمي استثناءً أبداً.
/// <para>
/// يعيد <c>true</c> إن نجح الإلغاء فعلاً و<c>false</c> خلافه — فيقرر المستدعي إن كان يلزم تنبيه المستخدم برقم المسودة.
/// </para>
/// </summary>
public static class InventoryAdjustmentDraftHelper
{
    /// <summary>يلغي مسودة تسوية بهدوء ويعيد نتيجة الإلغاء الفعلية (<c>true</c> = أُلغيت · <c>false</c> = بقيت).</summary>
    /// <param name="service">عقد خدمة التسويات المكتبي (Mock/Real).</param>
    /// <param name="adjustmentId">رقم المسودة المطلوب إلغاؤها.</param>
    public static async Task<bool> CancelDraftQuietlyAsync(IInventoryAdjustmentDesktopService service, int adjustmentId)
    {
        try
        {
            var result = await service.CancelAsync(adjustmentId);

            if (!result.IsSuccess)
            {
                Log.Warning("تعذر إلغاء مسودة تسوية رقم {AdjustmentId}: {Error}", adjustmentId, result.Error);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر إلغاء مسودة تسوية رقم {AdjustmentId}", adjustmentId);
            return false;
        }
    }
}
