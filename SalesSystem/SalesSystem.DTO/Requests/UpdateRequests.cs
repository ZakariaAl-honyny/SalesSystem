using SalesSystem.DTO.Enums;

namespace SalesSystem.DTO.Requests;

public record UpdateSupplierPaymentRequest(
    int SupplierId,
    decimal Amount,
    PaymentMethod PaymentMethod,
    DateTime? PaymentDate,
    string? Notes = null,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null
);

/// <summary>
/// طلب تحديث فاتورة شراء — مع دعم نوع الخصم.
/// </summary>
public record UpdatePurchaseInvoiceRequest(
    int WarehouseId,
    int SupplierId,
    DateTime? InvoiceDate,
    PaymentType? PaymentType,
    decimal DiscountAmount,
    DiscountType? DiscountType,
    decimal? DiscountRate,
    decimal OtherCharges,
    decimal PaidAmount,
    string? Notes,
    string? AttachmentPath,
    List<CreatePurchaseInvoiceLineRequest> Items,
    int? CashBoxId = null,
    string? SupplierInvoiceNo = null);

public record UpdateSalesInvoiceRequest(
    int WarehouseId,
    int CustomerId,
    DateTime? InvoiceDate,
    PaymentType PaymentType,
    decimal DiscountAmount,
    decimal OtherCharges,
    decimal PaidAmount,
    int? CashBoxId,
    string? Notes,
    List<CreateSalesInvoiceLineRequest> Items,
    DiscountType DiscountType = DiscountType.Amount,
    decimal? DiscountRate = null);
