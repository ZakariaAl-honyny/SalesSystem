using SalesSystem.DTO;

namespace SalesSystem.Tests.DTO;

/// <summary>
/// اختبارات G5-09 — PurchaseReportDto يحمل رقم الفاتورة الحقيقي (InvoiceNo) بجانب المعرّف (Id) وفق RULE-N254.
/// </summary>
public class PurchaseReportDtoTests
{
    [Fact]
    public void Constructor_KeepsInvoiceNoSeparateFromId()
    {
        var dto = new PurchaseReportDto(
            InvoiceDate: new DateTime(2026, 12, 26),
            Id: 12,
            InvoiceNo: 10045,
            SupplierName: "مورد التجربة",
            SubTotal: 100m,
            DiscountAmount: 5m,
            TotalAmount: 95m,
            PaidAmount: 45m,
            DueAmount: 50m);

        Assert.Equal(12, dto.Id);
        Assert.Equal(10045, dto.InvoiceNo);
        Assert.NotEqual(dto.Id, dto.InvoiceNo);
    }

    [Fact]
    public void Constructor_PositionalOrderMatchesContract()
    {
        var dto = new PurchaseReportDto(
            DateTime.Today, 1, 5001, "مورد", 10m, 0m, 10m, 10m, 0m);

        Assert.Equal(1, dto.Id);
        Assert.Equal(5001, dto.InvoiceNo);
        Assert.Equal("مورد", dto.SupplierName);
        Assert.Equal(10m, dto.TotalAmount);
    }
}
