namespace SalesSystem.DTO.Requests;

public record CreateCustomerReceiptRequest(
    int CustomerId,
    int CashBoxId,
    decimal Amount,
    string? Notes = null,
    byte PaymentMethod = 1,
    int? ReceiptNo = null,
    DateTime? ReceiptDate = null
);

public record UpdateCustomerReceiptRequest(
    int CashBoxId,
    decimal Amount,
    string? Notes = null,
    byte PaymentMethod = 1
);

public record AddReceiptApplicationRequest(
    int CustomerReceiptId,
    int SalesInvoiceId,
    decimal AppliedAmount
);
