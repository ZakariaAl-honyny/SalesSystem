using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية لسندات قبض العملاء — مستوحاة من بيانات MockData.
/// التواريخ نسبية دائماً داخل «بداية الشهر الحالي ← اليوم» عبر <see cref="WithinThisMonth"/>.
/// </summary>
internal static class MockCustomerReceiptsData
{
    /// <summary>
    /// تاريخ نسبي داخل الشهر الحالي: اليوم ناقص <paramref name="daysAgo"/> يوماً،
    /// بحدٍّ أدنى عند أول يوم في الشهر الحالي (لا يعبر إلى شهر سابق).
    /// </summary>
    private static DateTime WithinThisMonth(int daysAgo)
        => DateTime.Today.AddDays(-Math.Min(daysAgo, DateTime.Today.Day - 1));

    public static List<CustomerReceiptDto> Receipts { get; } = new()
    {
        // ─── سند 1: مرحل — أحمد محمد علي — نقدي ───
        new CustomerReceiptDto(
            Id: 1,
            ReceiptNo: 1001,
            ReceiptDate: DateTime.Today,
            CustomerId: 1,
            CustomerName: "أحمد محمد علي",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي (الخزينة المركزية)",
            Amount: 17500m,
            PaymentMethod: 1, // Cash
            PaymentMethodName: "نقدي",
            Notes: "تحصيل نقدي من العميل أحمد محمد علي سداداً لفاتورة البيع رقم 1007",
            Status: 2, // Posted
            StatusName: "مرحّل",
            PostedAt: DateTime.Today.AddHours(10),
            // التخصيص على فاتورة العميل نفسه: العميل 1 → الفاتورة 1007 (المتبقي 17,500).
            Applications: new List<CustomerReceiptApplicationDto>
            {
                new(1, 1, 7, 1007, 17500m, true)
            },
            IsActive: true,
            CreatedByUserName: "أحمد علي عبده",
            UpdatedByUserName: "سامي عبدالملك الجوفي"
        ),

        // ─── سند 2: مرحل — شركة النور للتجارة — تحويل بنكي ───
        new CustomerReceiptDto(
            Id: 2,
            ReceiptNo: 1002,
            ReceiptDate: WithinThisMonth(3),
            CustomerId: 2,
            CustomerName: "شركة النور للتجارة",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي (الخزينة المركزية)",
            // R-14 (TASK-066): صافي الفاتورة 1002 (175,000) − مرتجع البيع المرحّل 1002 (50,000) = 125,000.
            Amount: 125000m,
            PaymentMethod: 3, // BankTransfer
            PaymentMethodName: "تحويل بنكي",
            Notes: "حوالة بنكية سداداً لفاتورة بيع جملة رقم 1002",
            Status: 2, // Posted
            StatusName: "مرحّل",
            PostedAt: WithinThisMonth(3).AddHours(14).AddMinutes(30),
            Applications: new List<CustomerReceiptApplicationDto>
            {
                new(2, 2, 2, 1002, 125000m, true)
            },
            IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي",
            UpdatedByUserName: "مدير النظام"
        ),

        // ─── سند 3: مسودة — مؤسسة اليمن الحديثة — نقدي ───
        new CustomerReceiptDto(
            Id: 3,
            ReceiptNo: 1003,
            ReceiptDate: WithinThisMonth(5),
            CustomerId: 3,
            CustomerName: "مؤسسة اليمن الحديثة",
            CashBoxId: 2,
            CashBoxName: "درج كاشير نقطة البيع 1 (الصالة)",
            Amount: 80000m,
            PaymentMethod: 1, // Cash
            PaymentMethodName: "نقدي",
            Notes: "دفعة مقدمة على حساب فاتورة قيد التجهيز",
            Status: 1, // Draft
            StatusName: "مسودة",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>(),
            IsActive: true,
            CreatedByUserName: "أحمد علي عبده"
        ),

        // ─── سند 4: ملغى — محمد عبدالرحمن السالمي — نقدي ───
        new CustomerReceiptDto(
            Id: 4,
            ReceiptNo: 1004,
            ReceiptDate: WithinThisMonth(4),
            CustomerId: 4,
            CustomerName: "محمد عبدالرحمن السالمي",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي (الخزينة المركزية)",
            Amount: 20000m,
            PaymentMethod: 1, // Cash
            PaymentMethodName: "نقدي",
            Notes: "سند ملغي — خطأ في التحصيل",
            Status: 3, // Cancelled
            StatusName: "ملغي",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>(),
            IsActive: true,
            CreatedByUserName: "أحمد علي عبده",
            UpdatedByUserName: "مدير النظام"
        ),

        // ─── سند 5: مسودة — محلات البدر للمواد الغذائية — شيك ───
        new CustomerReceiptDto(
            Id: 5,
            ReceiptNo: 1005,
            ReceiptDate: WithinThisMonth(2),
            CustomerId: 6,
            CustomerName: "محلات البدر للمواد الغذائية",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي (الخزينة المركزية)",
            Amount: 200000m,
            PaymentMethod: 2, // Cheque
            PaymentMethodName: "شيك",
            Notes: "شيك بنكي رقم 550123 — سداد جزئي",
            Status: 1, // Draft
            StatusName: "مسودة",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>(),
            IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي"
        ),

        // ─── سند 6: مسودة — محمد عبدالرحمن السالمي — شيك — مخصّص بالكامل على الفاتورة 1005 ───
        new CustomerReceiptDto(
            Id: 6,
            ReceiptNo: 1006,
            ReceiptDate: DateTime.Today,
            CustomerId: 4,
            CustomerName: "محمد عبدالرحمن السالمي",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي (الخزينة المركزية)",
            Amount: 12500m,
            PaymentMethod: 2, // Cheque
            PaymentMethodName: "شيك",
            Notes: "مسودة مخصّصة لاختبار حدّ التخصيص",
            Status: 1, // Draft
            StatusName: "مسودة",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>
            {
                new(3, 6, 5, 1005, 12500m, true)
            },
            IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي"
        )
    };
}
