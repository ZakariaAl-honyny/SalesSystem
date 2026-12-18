using SalesSystem.Common;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// Represents a unit of measure for a product (e.g., "حبة", "طبق", "كرتون").
/// Each product has one base unit (factor = 1) and optionally multiple derived units.
/// Unit names come from the referenced <see cref="Unit"/> entity (not embedded as a string).
/// Maps to "ProductUnits" table in the new schema — pure junction table (ProductId, UnitId, Factor, IsBaseUnit).
/// This entity carries all pricing (SalePrice / WholesalePrice / CostPrice / MaxDiscountAmount)
/// and its own optional Barcode per unit. The product-level Barcode on <see cref="Product"/>
/// remains the primary quick-lookup barcode at the product level.
/// </summary>
public class ProductUnit : AuditableEntity
{
    // ─── Properties ───────────────────────────────
    public int ProductId { get; private set; }

    /// <summary>
    /// FK to the Units table — the canonical unit definition (name, symbol).
    /// smallint in DB.
    /// </summary>
    public short UnitId { get; private set; }

    /// <summary>
    /// Navigation property to the canonical Unit.
    /// </summary>
    public Unit Unit { get; private set; } = null!;

    /// <summary>
    /// How many BASE UNITS does this unit contain?
    /// Base unit itself = 1. Box of 12 = 12. Pallet of 360 = 360.
    /// decimal(18,3) in DB.
    /// </summary>
    public decimal Factor { get; private set; }

    public bool IsBaseUnit { get; private set; }

    /// <summary>
    /// Barcode for this unit (unique, optional). nvarchar(50) in DB.
    /// </summary>
    public string? Barcode { get; private set; }

    /// <summary>
    /// Retail price (سعر التجزئة). decimal(18,2) not null, default 0.
    /// </summary>
    public decimal SalePrice { get; private set; }

    /// <summary>
    /// Wholesale price (سعر الجملة) — optional. decimal(18,2) null.
    /// </summary>
    public decimal? WholesalePrice { get; private set; }

    /// <summary>
    /// Reference/standard cost price. decimal(18,2) not null, default 0.
    /// Actual purchase prices live on PurchaseInvoiceLines.
    /// </summary>
    public decimal CostPrice { get; private set; }

    /// <summary>
    /// Max allowed discount (fixed amount only) for this unit. decimal(18,2) null.
    /// </summary>
    public decimal? MaxDiscountAmount { get; private set; }

    // Navigation
    public Product Product { get; private set; } = null!;

    private ProductUnit() { } // EF Core

    // ─── Factory ──────────────────────────────────

    /// <summary>
    /// Creates the BASE unit for a product (e.g., "حبة", "قطعة").
    /// Factor is automatically set to 1.
    /// </summary>
    public static ProductUnit CreateBaseUnit(
        int productId,
        short unitId)
    {
        if (unitId <= 0)
            throw new DomainException("معرف الوحدة مطلوب.");

        return new ProductUnit
        {
            ProductId = productId,
            UnitId = unitId,
            Factor = 1,
            IsBaseUnit = true
        };
    }

    /// <summary>
    /// Creates a DERIVED unit (e.g., "طبق", "كرتون") with factor > 1.
    /// </summary>
    public static ProductUnit CreateDerivedUnit(
        int productId,
        short unitId,
        decimal factor,
        int sortOrder = 1)
    {
        if (unitId <= 0)
            throw new DomainException("معرف الوحدة مطلوب.");

        if (factor <= 1)
            throw new DomainException(
                $"الوحدة يجب أن تحتوي على أكثر من وحدة صغرى واحدة. " +
                $"أدخل كم وحدة صغرى بداخلها (مثال: الكرتون يحتوي على 12 حبة، ادخل 12).");

        return new ProductUnit
        {
            ProductId = productId,
            UnitId = unitId,
            Factor = factor,
            IsBaseUnit = false
        };
    }

    // ─── Domain Methods ───────────────────────────

    /// <summary>
    /// Converts quantity in THIS unit to base unit quantity (`RULE-N207`).
    /// ALWAYS use this before touching stock calculations.
    /// </summary>
    public decimal ToBaseUnitQuantity(decimal quantity)
    {
        if (Factor <= 0)
            throw new DomainException("معامل تحويل الوحدة يجب أن يكون أكبر من صفر.");
        return Math.Round(quantity * Factor, 3, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Converts a cost per THIS unit to a cost per BASE unit (`RULE-N207`):
    /// BaseUnitCost = round(InputUnitCost ÷ Factor, 2, AwayFromZero).
    /// </summary>
    public decimal ToBaseUnitCost(decimal inputUnitCost)
    {
        if (Factor <= 0)
            throw new DomainException("معامل تحويل الوحدة يجب أن يكون أكبر من صفر.");
        return Math.Round(inputUnitCost / Factor, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Converts a base unit quantity to THIS unit's quantity.
    /// </summary>
    public decimal FromBaseUnitQuantity(decimal baseQuantity)
        => Factor > 0 ? baseQuantity / Factor : 0;

    /// <summary>
    /// Updates the UnitId this ProductUnit points to.
    /// </summary>
    public void ChangeUnit(short newUnitId)
    {
        if (newUnitId <= 0)
            throw new DomainException("معرف الوحدة مطلوب.");
        UnitId = newUnitId;
        UpdateTimestamp();
    }

    /// <summary>
    /// Updates the barcode + pricing (retail, wholesale, cost, max discount) for this unit.
    /// MaxDiscountAmount is a fixed amount only — percentage discounts are not supported.
    /// </summary>
    public void UpdatePricing(
        string? barcode,
        decimal salePrice,
        decimal? wholesalePrice,
        decimal costPrice,
        decimal? maxDiscountAmount)
    {
        if (salePrice < 0)
            throw new DomainException("سعر التجزئة لا يمكن أن يكون سالباً.");
        if (costPrice < 0)
            throw new DomainException("سعر التكلفة لا يمكن أن يكون سالباً.");
        if (wholesalePrice < 0)
            throw new DomainException("سعر الجملة لا يمكن أن يكون سالباً.");
        if (maxDiscountAmount < 0)
            throw new DomainException("أقصى خصم مسموح لا يمكن أن يكون سالباً.");

        Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();
        SalePrice = salePrice;
        WholesalePrice = wholesalePrice;
        CostPrice = costPrice;
        MaxDiscountAmount = maxDiscountAmount;
        UpdateTimestamp();
    }
}
