using SalesSystem.DTO.Enums;

namespace SalesSystem.DTO.Requests;

public record CreateSalesInvoiceRequest(
    int WarehouseId,
    int? InvoiceNo,
    int CustomerId,
    int? CashBoxId,
    DateTime? InvoiceDate,
    PaymentType PaymentType,
    decimal DiscountAmount,
    decimal OtherCharges,
    decimal PaidAmount,
    string? Notes,
    List<CreateSalesInvoiceLineRequest> Items,
    DiscountType DiscountType = DiscountType.Amount,
    decimal? DiscountRate = null)
{
    /// <summary>
    /// G6-F1 (قرار المالك 2026-12-28 — «مسودة حقيقية دائماً»): عند <c>true</c> يتخطّى
    /// <c>SalesService.CreateAsync</c> (والـMock) الترحيل التلقائي <c>AutoPostInvoices</c> فيبقى المستند مسودة.
    /// الافتراضي <c>false</c> = السلوك القديم (بلا تغيير لأي موضع بناء قائم).
    /// </summary>
    public bool SaveAsDraft { get; init; }
}

public record CreateSalesInvoiceLineRequest(
    int ProductId,
    decimal Quantity,
    decimal UnitPrice,
    int ProductUnitId,
    DiscountType DiscountType = DiscountType.Amount,
    decimal? DiscountRate = null,
    DateTime? ExpiryDate = null);
