using SalesSystem.Desktop.Services.Interfaces;

namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

/// <summary>
/// عقد محرِّر المستند النقدي (<c>TASK-089</c> — تقسيم <c>frmCashDocumentsMaster</c> إلى عناصر <c>ctrl*</c>):
/// العنصر يملك حقول تركيبته + التحقق + بناء طلب الحفظ؛ والشل يملك الاختيار + الشبكة + دورة
/// الحفظ/الترحيل/الإلغاء والوضع (<c>docs/design/SPLIT-cash-documents-controls.md</c> §2.3).
/// <para>
/// <b>RULE-N67:</b> العنصر <c>UserControl</c> يُسجَّل في DI بمنشئ فارغ للمصمّم، ويُوصَل بالخدمات عبر
/// <see cref="Attach"/> مرة واحدة — ولا <c>new ctrl*()</c> (<c>RULE-N02</c>/<c>RULE-N03</c>).
/// </para>
/// </summary>
public interface ICashDocumentEditor
{
    /// <summary>التركيبة التي يملكها العنصر.</summary>
    CashDocumentKind Kind { get; }

    /// <summary>سطح العنصر نفسه (لـ <c>Dock</c> والإظهار/الإخفاء في حاوية الشل).</summary>
    Control View { get; }

    /// <summary>ارتفاع لوحة الحقول المطلوب لهذه التركيبة (310 · 350 · 468 — مقيس).</summary>
    int PreferredHeight { get; }

    // ── الإمكانيات (تقرأها الشل لإظهار/إخفاء أزرار gbToolbar) ────────────────
    bool SupportsPost { get; }
    bool SupportsCancel { get; }
    bool AllowsEdit { get; }
    bool SupportsLinkMode { get; }

    /// <summary>هل المستند المحمَّل مقفول للعرض حتى «تعديل»؟ (T5).</summary>
    bool IsEditLocked { get; }

    /// <summary>نص رقم المستند الظاهر في الحقل (لعنوان الوضع ورسائل التأكيد — بلا تكرار حقل).</summary>
    string DocumentNumberText { get; }

    /// <summary>معرّف الطرف المختار (T1–T4) — 0 بلا اختيار أو لغير ذي طرف (T5) — يستهلكه الشل لترشيح الشبكة بالطرف.</summary>
    int PartyId { get; }

    // ── الحقن والتهيئة ────────────────────────────────────────────────────────
    void Attach(IServiceProvider serviceProvider);
    Task InitializeAsync(CancellationToken ct = default);

    /// <summary>
    /// تهيئة اتجاه العنصر (T3 عميل+صرف · T4 مورد+قبض) — يُطبَّق على <c>ctrlReversalEditor</c> فقط
    /// قبل <see cref="Attach"/> (نفس النوع يُحلّ مرتين في DI)؛ لا-op لبقية العناصر لأن نوعها ثابت
    /// (<c>docs/design/SPLIT-cash-documents-controls.md</c> §2.4).
    /// </summary>
    void Configure(CashDocumentKind kind);

    /// <summary>
    /// تطبيق المستند الأصلي المختار من قائمة السياق «↩ عكس السند» (T3/T4): يختار الطرف ثم يطبّق الأصل
    /// ويركّز الخطوة التالية؛ لا-op لبقية العناصر (<c>cmsReverse_Click</c> — TASK-089 المرحلة 2‑ج).
    /// </summary>
    Task ApplyReversalSourceAsync(int partyId, string? partyName, CashReversalSourceDto source);

    // ── التحميل والوضع ───────────────────────────────────────────────────────
    Task LoadDocumentAsync(CashDocumentDto? document, CancellationToken ct = default);
    void ResetNew();
    Task LoadNextNumberAsync(CancellationToken ct = default);
    void SetEditable(bool enabled);
    void SetLinkMode(bool invoiceMode);
    void BeginEdit();
    void FocusFirstField();

    // ── الحالة والحفظ ────────────────────────────────────────────────────────
    bool IsDirty { get; }
    IReadOnlyList<(Control Field, string Message)> Validate();
    bool TryReadDocumentNumber(bool isNew, out int? enteredNo);
    CashDocumentSaveRequest BuildSaveRequest(int? documentId);
    string PartyDisplay { get; }

    // ── الأحداث ──────────────────────────────────────────────────────────────
    event EventHandler? TotalsChanged;
    event EventHandler? DirtyChanged;

    /// <summary>عند تغيّر الطرف المختار — ليُعيد الشل ترشيح الشبكة بالطرف (معتمد س‑2).</summary>
    event EventHandler? PartyChanged;
}
