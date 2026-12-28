namespace SalesSystem.DTO.Responses;

public record CustomerReceiptDto(
    int Id,
    int ReceiptNo,
    DateTime ReceiptDate,
    int CustomerId,
    string? CustomerName,
    int CashBoxId,
    string? CashBoxName,
    decimal Amount,
    byte PaymentMethod,
    string? PaymentMethodName,
    string? Notes,
    byte Status,
    string? StatusName,
    DateTime? PostedAt,
    List<CustomerReceiptApplicationDto>? Applications,
    bool IsActive,
    string? CreatedByUserName = null,
    string? UpdatedByUserName = null,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null
);

public record CustomerReceiptApplicationDto(
    int Id,
    int CustomerReceiptId,
    int SalesInvoiceId,
    int? InvoiceNo,
    decimal AppliedAmount,
    bool IsActive
);
