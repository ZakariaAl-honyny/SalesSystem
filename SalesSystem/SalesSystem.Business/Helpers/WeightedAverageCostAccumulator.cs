namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لمتوسط التكلفة المرجّح عند زيادة المخزون (RULE-N169/N172 — G5-27):
/// يجمع كميات وتكاليف نفس الصنف (بالوحدة الأساسية) ثم يُخرج متوسط تكلفة الوحدة مُقرَّباً بمنزلتين.
/// يستهلكه PurchaseService.PostAsync (شراء) وPurchaseReturnService.CancelAsync (استعادة كميات المرتجع).
/// </summary>
public static class WeightedAverageCostAccumulator
{
    /// <summary>يضيف كمية سطر وتكلفتها إلى تجميع الصنف (يتجاهل السطور بلا صنف أو بلا كمية).</summary>
    public static void Accumulate(
        Dictionary<int, (decimal Quantity, decimal CostSum)> totals,
        int productId,
        decimal quantity,
        decimal unitCost)
    {
        if (productId <= 0 || quantity <= 0) return;

        var current = totals.GetValueOrDefault(productId);
        totals[productId] = (
            current.Quantity + quantity,
            current.CostSum + quantity * unitCost);
    }

    /// <summary>متوسط تكلفة الوحدة المرجّح مُقرَّباً لمنزلتين — null إذا كانت الكمية صفراً.</summary>
    public static decimal? WeightedUnitCost(decimal quantity, decimal costSum)
        => quantity > 0
            ? FinancialRounding.Money(costSum / quantity)
            : (decimal?)null;
}

/// <summary>
/// البيت الواحد لحكم RULE-N217: تاريخ انتهاء الصلاحية يُكتب/يُمرَّر فقط للصنف «ينتهي؟ = نعم»
/// (Product.TrackExpiry = true) — وإلا فالقيمة الفعلية null (سطر · دفعة · سطر حركة).
/// يستهلكه PurchaseService وPurchaseReturnService (G5-05) — بلا نسخة ثانية في أي خدمة (RULE-N172).
/// </summary>
public static class EffectiveExpiryDate
{
    /// <summary>تاريخ فعلي (DateTime?) — null إذا كان الصنف لا ينتهي أو غير معروف.</summary>
    public static DateTime? Resolve(bool? trackExpiry, DateTime? expiryDate)
        => trackExpiry == true ? expiryDate : null;

    /// <summary>تاريخ فعلي (DateOnly?) للدفعات وسطور الحركات — null إذا كان الصنف لا ينتهي.</summary>
    public static DateOnly? Resolve(bool? trackExpiry, DateOnly? expiryDate)
        => trackExpiry == true ? expiryDate : null;
}
