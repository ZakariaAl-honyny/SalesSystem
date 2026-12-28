namespace SalesSystem.DTO.Requests;

public record CreateCustomerReceiptRequest(
    int CustomerId,
    int CashBoxId,
    decimal Amount,
    string? Notes = null,
    byte PaymentMethod = 1,
    int? ReceiptNo = null,
    DateTime? ReceiptDate = null,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null
);

public record UpdateCustomerReceiptRequest(
    int CashBoxId,
    decimal Amount,
    string? Notes = null,
    byte PaymentMethod = 1,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null
);

public record AddReceiptApplicationRequest(
    int CustomerReceiptId,
    int SalesInvoiceId,
    decimal AppliedAmount
);
