namespace SalesSystem.Business.Helpers;

/// <summary>
/// البيت الواحد لتقريب المال والكميات في طبقة الأعمال (RULE-N169/N172):
/// المال decimal(18,2) والكمية decimal(18,3)، والتقريب دائماً AwayFromZero (F-08-6).
/// </summary>
public static class FinancialRounding
{
    public const int MoneyDecimals = 2;
    public const int QuantityDecimals = 3;

    /// <summary>تقريب مبلغ/تكلفة إلى منزلتين — AwayFromZero.</summary>
    public static decimal Money(decimal value)
        => Math.Round(value, MoneyDecimals, MidpointRounding.AwayFromZero);

    /// <summary>تقريب كمية إلى ثلاث منازل — AwayFromZero.</summary>
    public static decimal Quantity(decimal value)
        => Math.Round(value, QuantityDecimals, MidpointRounding.AwayFromZero);
}
