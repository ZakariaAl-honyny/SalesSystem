using SalesSystem.DTO;

namespace SalesSystem.Tests.DTO;

/// <summary>
/// اختبارات G6-M8 — SalesReportDto يحمل رقم الفاتورة الحقيقي (InvoiceNo) بجانب المعرّف (Id) وفق RULE-N254.
/// </summary>
public class SalesReportDtoTests
{
    [Fact]
    public void Constructor_KeepsInvoiceNoSeparateFromId()
    {
        var dto = new SalesReportDto(
            InvoiceDate: new DateTime(2026, 12, 26),
            Id: 12,
            InvoiceNo: 10045,
            CustomerName: "عميل التجربة",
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
        var dto = new SalesReportDto(
            DateTime.Today, 1, 5001, "عميل", 10m, 0m, 10m, 10m, 0m);

        Assert.Equal(1, dto.Id);
        Assert.Equal(5001, dto.InvoiceNo);
        Assert.Equal("عميل", dto.CustomerName);
        Assert.Equal(10m, dto.TotalAmount);
    }
}
