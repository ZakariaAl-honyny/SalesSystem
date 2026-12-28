namespace SalesSystem.DTO;

public record SupplierPaymentDto(
    int Id,
    string PaymentNo,
    int SupplierId,
    string SupplierName,
    decimal Amount,
    byte PaymentMethod,
    DateOnly PaymentDate,
    int? PurchaseInvoiceId,
    string? Notes,
    int? CashBoxId = null,
    byte Status = 1,
    string? StatusName = null,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null);
