// -----------------------------------------------------------------------------
// AutoNotesHelper.cs — البيت الواحد لصيغ البيان التلقائي لشاشات المستندات
// (RULE-N169 · RULE-N172 · TASK-086 §14 · TASK-087 · REQ §11.4.1 · SCREEN §14.1)
//
// المجموعة (أ) — شاشة السندات النقدية (frmCashDocumentsMaster — TASK-086 §14):
//
// الصيغ السبع (قرار المالك 2026-12-28):
//   1) عميل + قبض (بلا ربط / مبلغ مفتوح)  : «قبض من {العميل} مبلغ {المبلغ}»
//   2) عميل + قبض + ربط فاتورة            : «قبض من {العميل} مبلغ {المبلغ} — تحصيل الفاتورة رقم {#}»
//   3) مورد + صرف (بلا ربط / مبلغ مفتوح)  : «صرف لـ{المورد} مبلغ {المبلغ}»
//   4) مورد + صرف + ربط فاتورة            : «صرف لـ{المورد} مبلغ {المبلغ} — سداد الفاتورة رقم {#}»
//   5) صندوق + صرف (مصروف)                : «مصروف من {الصندوق} مبلغ {المبلغ}»
//   6) عكس · عميل + صرف                   : «عكس سند قبض رقم {#} — {العميل} — مبلغ {المبلغ}»
//   7) عكس · مورد + قبض                   : «عكس سند صرف رقم {#} — {المورد} — مبلغ {المبلغ}»
//   8) عكس · عميل + صرف + فاتورة (R-20)    : «عكس سند قبض رقم {#} — الفاتورة {رقم الفاتورة} — {العميل} — مبلغ {المبلغ}»
//   9) عكس · مورد + قبض + فاتورة (R-20)    : «عكس سند صرف رقم {#} — الفاتورة {رقم الفاتورة} — {المورد} — مبلغ {المبلغ}»
//
// المجموعة (ب) — شاشات المستندات (TASK-087 — الموجة 1: التسويات):
//  10) تسوية مخزون                        : «تسوية {النوع}: {المخزن} — {عدد الأصناف} صنف»
//      (بلا نوع ⇒ نص فارغ · بلا مخزن ⇒ «تسوية {النوع}» · بلا بنود ⇒ تُحذف ذيل العدد)
//
// المجموعة (ب) — شاشات المستندات (TASK-087 — الموجة 2: فاتورة البيع/الشراء ومستنداهما المرتجعان):
//  11) فاتورة بيع                         : «بيع إلى {العميل} — {N} صنف — مبلغ {الإجمالي}»
//  12) مرتجع بيع                          : «مرتجع بيع من {العميل} — {N} صنف — مبلغ {الإجمالي}»
//  13) فاتورة شراء                        : «شراء من {المورد} — {N} صنف — مبلغ {الإجمالي}»
//  14) مرتجع شراء                         : «مرتجع شراء إلى {المورد} — {N} صنف — مبلغ {الإجمالي}»
//      (بلا طرف ⇒ يُحذف ذيل الطرف فقط: «بيع — …» / «مرتجع بيع — …» / «شراء — …» / «مرتجع شراء — …»
//       · بلا أصناف ⇒ تُحذف «— N صنف» · «— مبلغ {الإجمالي}» تبقى دائماً بصيغة clsFormat.Money)
//
// • {المبلغ} بصيغة N2 عبر clsFormat.Money وحده (RULE-N169 — لا تنسيق محلي).
// • {#} = رقم الفاتورة الظاهر (InvoiceNo) في صيغ الفاتورة، ورقم المستند الأصلي الظاهر في صيغ العكس.
// • الاسم/الرقم الغائب يُستبدل بشرطة «—» فلا تظهر فراغات في النص.
// -----------------------------------------------------------------------------

using System.Text;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// صيغ البيان التلقائي لشاشات المستندات: السندات النقدية (<c>frmCashDocumentsMaster</c> — <c>TASK-086</c> §14)
/// وتسجيلات المخزون (<c>frmAddUpdateInventoryAdjustment</c> — <c>TASK-087</c> الموجة 1)
/// وفواتير البيع/الشراء (<c>frmAddUpdateSalesInvoice</c> · <c>frmAddUpdatePurchaseInvoice</c> — <c>TASK-087</c> الموجة 2):
/// النص فقط — <b>لا قرار «هل يُكتب أم لا»</b> (علم <c>_notesAuto</c> وقراءة السياق في الشاشة).
/// </summary>
public static class AutoNotesHelper
{
    /// <summary>عميل + قبض — مع ذيل «تحصيل الفاتورة رقم {#}» عند الربط بفاتورة (<c>InvoiceNo</c>).</summary>
    public static string CustomerReceipt(string? customerName, decimal amount, string? invoiceNo = null)
    {
        string baseText = $"قبض من {NameOr(customerName)} مبلغ {clsFormat.Money(amount)}";
        return string.IsNullOrWhiteSpace(invoiceNo)
            ? baseText
            : $"{baseText} — تحصيل الفاتورة رقم {invoiceNo.Trim()}";
    }

    /// <summary>مورد + صرف — مع ذيل «سداد الفاتورة رقم {#}» عند الربط بفاتورة (<c>InvoiceNo</c>).</summary>
    public static string SupplierPayment(string? supplierName, decimal amount, string? invoiceNo = null)
    {
        string baseText = $"صرف لـ{NameOr(supplierName)} مبلغ {clsFormat.Money(amount)}";
        return string.IsNullOrWhiteSpace(invoiceNo)
            ? baseText
            : $"{baseText} — سداد الفاتورة رقم {invoiceNo.Trim()}";
    }

    /// <summary>صندوق + صرف (مصروف) — الصندوق هو الطرف.</summary>
    public static string Expense(string? cashBoxName, decimal amount)
        => $"مصروف من {NameOr(cashBoxName)} مبلغ {clsFormat.Money(amount)}";

    /// <summary>
    /// عكس سند قبض (عميل + صرف) — <paramref name="originalDocumentNo"/> رقم السند الأصلي الظاهر.
    /// عند اختيار فاتورة السند الأصلي (<paramref name="invoiceNo"/> — <c>InvoiceNo</c>) تُضاف «الفاتورة {#}» (R-20-7 · §14.1.1 صف 8).
    /// </summary>
    public static string ReceiptReversal(
        string? customerName, decimal amount, string? originalDocumentNo, string? invoiceNo = null)
        => string.IsNullOrWhiteSpace(invoiceNo)
            ? $"عكس سند قبض رقم {DocumentOr(originalDocumentNo)} — {NameOr(customerName)} — مبلغ {clsFormat.Money(amount)}"
            : $"عكس سند قبض رقم {DocumentOr(originalDocumentNo)} — الفاتورة {invoiceNo.Trim()} — {NameOr(customerName)} — مبلغ {clsFormat.Money(amount)}";

    /// <summary>
    /// عكس سند صرف (مورد + قبض) — <paramref name="originalDocumentNo"/> رقم السند الأصلي الظاهر.
    /// عند اختيار فاتورة السند الأصلي (<paramref name="invoiceNo"/> — <c>InvoiceNo</c>) تُضاف «الفاتورة {#}» (R-20-7 · §14.1.1 صف 9).
    /// </summary>
    public static string PaymentReversal(
        string? supplierName, decimal amount, string? originalDocumentNo, string? invoiceNo = null)
        => string.IsNullOrWhiteSpace(invoiceNo)
            ? $"عكس سند صرف رقم {DocumentOr(originalDocumentNo)} — {NameOr(supplierName)} — مبلغ {clsFormat.Money(amount)}"
            : $"عكس سند صرف رقم {DocumentOr(originalDocumentNo)} — الفاتورة {invoiceNo.Trim()} — {NameOr(supplierName)} — مبلغ {clsFormat.Money(amount)}";

    // ── صيغ شاشات المستندات (TASK-087 — الموجة 1) ─────────────────────────────

    /// <summary>
    /// تسوية مخزون (<c>TASK-087</c> — الموجة 1 · <c>frmAddUpdateInventoryAdjustment</c>):
    /// «تسوية {النوع}: {المخزن} — {عدد الأصناف} صنف».
    /// <para>
    /// <paramref name="adjustmentTypeName"/> فارغ (لم يُختر نوع بعد) ⇒ نص فارغ (لا شيء يُملأ).
    /// <paramref name="warehouseName"/> فارغ ⇒ «تسوية {النوع}» بلا نقطتين معلّقتين.
    /// <paramref name="lineCount"/> صفر ⇒ تُحذف ذيل العدد (لا «0 صنف»).
    /// والعدد بصيغة البيت الواحد <see cref="clsFormat.Number"/> (<c>RULE-N169</c>).
    /// </para>
    /// </summary>
    public static string InventoryAdjustment(string? adjustmentTypeName, string? warehouseName, int lineCount)
    {
        if (string.IsNullOrWhiteSpace(adjustmentTypeName)) return string.Empty;

        var text = new StringBuilder("تسوية ");
        text.Append(adjustmentTypeName.Trim());

        if (!string.IsNullOrWhiteSpace(warehouseName))
            text.Append(": ").Append(warehouseName.Trim());

        if (lineCount > 0)
            text.Append(" — ").Append(clsFormat.Number(lineCount)).Append(" صنف");

        return text.ToString();
    }

    // ── صيغ شاشات المستندات (TASK-087 — الموجة 2: فاتورة البيع/الشراء) ────────────

    /// <summary>
    /// فاتورة بيع أو مرتجع بيع (<c>TASK-087</c> — الموجة 2 · <c>frmAddUpdateSalesInvoice</c>):
    /// فاتورة: «بيع إلى {العميل} — {N} صنف — مبلغ {الإجمالي}» · مرتجع: «مرتجع بيع من {العميل} — …».
    /// <para>
    /// <paramref name="customerName"/> فارغ ⇒ يُحذف ذيل الطرف وحده («بيع — …» / «مرتجع بيع — …»).
    /// <paramref name="lineCount"/> صفر ⇒ تُحذف «— N صنف».
    /// والمبلغ بصيغة البيت الواحد <see cref="clsFormat.Money"/> والعدد بـ<c>clsFormat.Number</c> (<c>RULE-N169</c>).
    /// </para>
    /// </summary>
    public static string SalesInvoice(string? customerName, int lineCount, decimal total, bool isReturn = false)
    {
        var text = new StringBuilder(isReturn ? "مرتجع بيع" : "بيع");

        if (!string.IsNullOrWhiteSpace(customerName))
            text.Append(isReturn ? " من " : " إلى ").Append(customerName.Trim());

        AppendInvoiceTail(text, lineCount, total);
        return text.ToString();
    }

    /// <summary>
    /// فاتورة شراء أو مرتجع شراء (<c>TASK-087</c> — الموجة 2 · <c>frmAddUpdatePurchaseInvoice</c>):
    /// فاتورة: «شراء من {المورد} — {N} صنف — مبلغ {الإجمالي}» · مرتجع: «مرتجع شراء إلى {المورد} — …».
    /// <para>
    /// <paramref name="supplierName"/> فارغ ⇒ يُحذف ذيل الطرف وحده («شراء — …» / «مرتجع شراء — …»).
    /// <paramref name="lineCount"/> صفر ⇒ تُحذف «— N صنف».
    /// والمبلغ بصيغة البيت الواحد <see cref="clsFormat.Money"/> والعدد بـ<c>clsFormat.Number</c> (<c>RULE-N169</c>).
    /// </para>
    /// </summary>
    public static string PurchaseInvoice(string? supplierName, int lineCount, decimal total, bool isReturn = false)
    {
        var text = new StringBuilder(isReturn ? "مرتجع شراء" : "شراء");

        if (!string.IsNullOrWhiteSpace(supplierName))
            text.Append(isReturn ? " إلى " : " من ").Append(supplierName.Trim());

        AppendInvoiceTail(text, lineCount, total);
        return text.ToString();
    }

    /// <summary>ذيل مشترك لصيغ فواتير البيع/الشراء: «— {N} صنف» عند وجود أصناف ثم «— مبلغ {الإجمالي}» دائماً.</summary>
    private static void AppendInvoiceTail(StringBuilder text, int lineCount, decimal total)
    {
        if (lineCount > 0)
            text.Append(" — ").Append(clsFormat.Number(lineCount)).Append(" صنف");

        text.Append(" — مبلغ ").Append(clsFormat.Money(total));
    }

    private static string NameOr(string? name)
        => string.IsNullOrWhiteSpace(name) ? "—" : name.Trim();

    private static string DocumentOr(string? documentNo)
        => string.IsNullOrWhiteSpace(documentNo) ? "—" : documentNo.Trim();
}
