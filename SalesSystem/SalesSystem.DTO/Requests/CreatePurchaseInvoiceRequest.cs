using SalesSystem.DTO.Enums;

namespace SalesSystem.DTO.Requests;

/// <summary>
/// طلب إنشاء فاتورة شراء جديدة — مع دعم نوع الخصم.
/// </summary>
public record CreatePurchaseInvoiceRequest(
    int WarehouseId,
    int SupplierId,
    int? InvoiceNo,
    DateTime? InvoiceDate,
    PaymentType PaymentType,
    decimal DiscountAmount,
    DiscountType? DiscountType,
    decimal? DiscountRate,
    decimal OtherCharges,
    decimal PaidAmount,
    string? Notes,
    string? AttachmentPath,
    List<CreatePurchaseInvoiceLineRequest> Items,
    int? CashBoxId = null,
    string? SupplierInvoiceNo = null)
{
    /// <summary>
    /// G5-F8 (قرار المالك 2026-12-28 — «مسودة حقيقية دائماً»): عند <c>true</c> يتخطّى
    /// <c>PurchaseService.CreateAsync</c> (والـMock) الترحيل التلقائي <c>PurchaseAutoPost</c> فيبقى المستند مسودة.
    /// الافتراضي <c>false</c> = السلوك القديم (بلا تغيير لأي موضع بناء قائم).
    /// </summary>
    public bool SaveAsDraft { get; init; }
}

/// <summary>
/// طلب إنشاء بند في فاتورة الشراء — مع دعم الخصم.
/// </summary>
public record CreatePurchaseInvoiceLineRequest(
    int ProductId,
    int ProductUnitId,
    decimal Quantity,
    decimal UnitPrice,
    DiscountType? DiscountType = null,
    decimal? DiscountRate = null,
    DateTime? ExpiryDate = null);
