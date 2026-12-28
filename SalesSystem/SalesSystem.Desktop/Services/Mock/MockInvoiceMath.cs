using SalesSystem.DTO;
using SalesSystem.DTO.Enums;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// البيت الواحد لحساب وتحقّق الخصم/الإجمالي في محاكاة فاتورتي البيع والشراء (RULE-N167/N169/N172):
/// تقريب المال منزلتين AwayFromZero · خصم النسبة من الإجمالي الفرعي مع تطبيع DiscountAmount إلى 0
/// (نسبة 0 مقبولة — TASK-059) · حارس الخصم الأكبر من الإجمالي ومنع NetTotal السالب ·
/// تكلفة سطر البيع وهامش الربح (LineUnitCost/LineCost/MarginPercent) من نفس البيت.
/// الرسائل العربية تطابق رسائل SalesInvoice / PurchaseInvoice / SalesInvoiceLine / PurchaseInvoiceLine.
/// </summary>
internal static class MockInvoiceMath
{
    public const int MoneyDecimals = 2;

    // ── رسائل الرفض — نص واحد لكل قاعدة (نظير الكيانات) ──
    public const string NegativeDiscountMessage = "الخصم لا يمكن أن يكون سالباً.";
    public const string SalesNegativeChargesMessage = "المصاريف الإضافية لا يمكن أن تكون سالبة.";
    public const string PurchaseNegativeChargesMessage = "مصاريف إضافية لا يمكن أن تكون سالبة.";
    public const string PercentageRangeMessage = "نسبة الخصم يجب أن تكون بين 0 و 100.";
    public const string DiscountExceedsTotalMessage = "الخصم لا يمكن أن يتجاوز الإجمالي الفرعي للفاتورة.";
    public const string NegativeNetTotalMessage = "الإجمالي الصافي للفاتورة لا يمكن أن يكون سالباً.";
    public const string NegativePaidMessage = "المبلغ المدفوع لا يمكن أن يكون سالباً.";
    public const string PaidExceedsTotalMessage = "المبلغ المدفوع أكبر من الإجمالي.";
    public const string LinePercentageMessage = "نسبة الخصم يجب أن تكون بين 0 و 100.";
    public const string LineNegativeDiscountMessage = "مبلغ الخصم لا يمكن أن يكون سالباً.";
    public const string LineDiscountExceedsMessage = "مبلغ الخصم لا يمكن أن يتجاوز إجمالي السطر.";

    /// <summary>
    /// تقريب المال إلى منزلتين AwayFromZero — نظير FinancialRounding.Money في طبقة الأعمال
    /// (Desktop لا يشير إلى Business — RULE-N06؛ ولذلك البيت هنا).
    /// </summary>
    public static decimal Money(decimal value)
        => Math.Round(value, MoneyDecimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// خصم السطر وإجماليه — نفس SalesInvoiceLine/PurchaseInvoiceLine.RecalculateLineTotal (F-09-1/F-09-4):
    /// Amount ⇒ DiscountRate هو المبلغ · Percentage ⇒ DiscountRate هو النسبة (0 مقبولة).
    /// يعيد نص الرفض العربي أو <c>null</c> عند الصلاحية.
    /// </summary>
    public static string? ValidateLineDiscount(
        decimal quantity, decimal unitPrice, DiscountType? discountType, decimal? discountRate,
        out decimal lineDiscount, out decimal lineTotal)
    {
        lineDiscount = 0m;
        lineTotal = 0m;

        decimal gross = quantity * unitPrice;
        var effectiveType = discountType ?? DiscountType.Amount;

        if (effectiveType == DiscountType.Percentage)
        {
            if (discountRate is null or < 0m or > 100m)
                return LinePercentageMessage;

            lineDiscount = Money(gross * discountRate.Value / 100m);
        }
        else
        {
            decimal amount = discountRate ?? 0m;
            if (amount < 0m)
                return LineNegativeDiscountMessage;
            if (amount > gross)
                return LineDiscountExceedsMessage;

            lineDiscount = Money(amount);
        }

        lineTotal = Money(gross - lineDiscount);
        return null;
    }

    /// <summary>
    /// يتحقق من خصم ومصاريف ترويسة الفاتورة ويعيد الخصم الفعلي والإجمالي الصافي مقرَّبين لمنزلتين
    /// (نفس SalesInvoice/PurchaseInvoice.Create + RecalculateTotals — F-09-2/F-09-3/F-09-4).
    /// </summary>
    public static bool TryResolveHeaderAdjustments(
        decimal subTotal,
        DiscountType? discountType,
        decimal? discountRate,
        decimal discountAmount,
        decimal otherCharges,
        string negativeChargesMessage,
        out decimal effectiveDiscount,
        out decimal netTotal,
        out string? error)
    {
        effectiveDiscount = 0m;
        netTotal = 0m;

        if (discountAmount < 0m)
        {
            error = NegativeDiscountMessage;
            return false;
        }

        if (otherCharges < 0m)
        {
            error = negativeChargesMessage;
            return false;
        }

        var effectiveType = discountType ?? DiscountType.Amount;
        if (effectiveType == DiscountType.Percentage)
        {
            // النسبة إلزامية (غير null) ومداها 0..100 — و0 مقبولة؛ DiscountAmount الوارد يُطبَّع إلى 0.
            if (discountRate is null or < 0m or > 100m)
            {
                error = PercentageRangeMessage;
                return false;
            }

            effectiveDiscount = Money(Money(subTotal) * discountRate.Value / 100m);
        }
        else
        {
            effectiveDiscount = Money(discountAmount);
        }

        if (subTotal > 0m && effectiveDiscount > subTotal)
        {
            error = DiscountExceedsTotalMessage;
            return false;
        }

        netTotal = Money(Money(subTotal) - effectiveDiscount + Money(otherCharges));
        if (netTotal < 0m)
        {
            error = NegativeNetTotalMessage;
            return false;
        }

        error = null;
        return true;
    }

    // ═══════════════════════════════════════════════
    // تكلفة سطر البيع والهامش — بيت واحد لتقارير المحاكاة (G9-F4 · RULE-N169/N172)
    // ═══════════════════════════════════════════════

    /// <summary>
    /// تكلفة وحدة الصنف من بذور <c>ProductUnits.CostPrice</c>: وحدة السطر إن وُجدت وطابقت الصنف،
    /// وإلا الوحدة الأساسية للصنف (أو 0 عند الفقد).
    /// </summary>
    public static decimal UnitCostOf(int productId, int productUnitId)
    {
        var unit = MockData.ProductUnits.FirstOrDefault(u => u.Id == productUnitId && u.ProductId == productId)
                   ?? MockData.ProductUnits.FirstOrDefault(u => u.ProductId == productId && u.IsBaseUnit);
        return unit?.CostPrice ?? 0m;
    }

    /// <summary>
    /// تكلفة وحدة سطر البيع = <c>UnitCost</c> من السطر إن كان &gt; 0، وإلا تكلفة وحدة الصنف
    /// (<see cref="UnitCostOf"/>) — بذور <c>MockData.CreateInvoice</c> تكتب <c>UnitCost</c>
    /// من <c>CostPrice</c> (R-14)، والسقوط احتياط للسطور التي تحمل 0.
    /// </summary>
    public static decimal LineUnitCost(SalesInvoiceLineDto line)
        => line.UnitCost > 0m ? line.UnitCost : UnitCostOf(line.ProductId, line.ProductUnitId);

    /// <summary>تكلفة سطر البيع = كمية السطر × تكلفة وحدته (نقل حرفي — بلا تغيير قيم).</summary>
    public static decimal LineCost(SalesInvoiceLineDto line)
        => LineUnitCost(line) * line.Quantity;

    /// <summary>
    /// هامش الربح نسبة مئوية على مقياس 0..100 (يُعرض بـ GridFormatKind.Ratio) —
    /// ترتيب الوسائط مطابق لبيت الأعمال <c>SalesReportService.ProfitMarginPercent(totalSales, totalProfit)</c>.
    /// </summary>
    public static decimal MarginPercent(decimal sales, decimal profit)
        => sales > 0m ? Math.Round(profit / sales * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
}
