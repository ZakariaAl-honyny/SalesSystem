using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;

namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

/// <summary>
/// القاعدة المشتركة لعناصر محرِّر المستند النقدي (<c>TASK-089</c> — <c>docs/design/SPLIT-cash-documents-controls.md</c> §2.3):
/// تحمل وصل الخدمات (<see cref="Attach"/> — <c>RULE-N03</c>/<c>RULE-N04</c>)، وتوصيل لوحة المفاتيح
/// المقبول لـ<c>Control</c>، والبيت الواحد للبيان التلقائي (<c>SetNotesTextSilently</c>/<c>RefreshAutoNotes</c> —
/// <c>RULE-N169</c>…<c>RULE-N172</c>).
/// <para>
/// لا منطق خدمة هنا: كل عنصر يملك حقوله وتحقيقه و<see cref="BuildAutoNote"/> الخاص بتركيبته.
/// </para>
/// </summary>
public class CashDocumentEditorBase : UserControl, ICashDocumentEditor
{
    private int _suppressAutoNotes;

    /// <summary>حاوية الخدمات الموصولة من الشل عبر <see cref="Attach"/>.</summary>
    protected IServiceProvider? ServiceProvider { get; private set; }

    /// <summary>هل البيان الحالي تلقائي غير معدَّل يدوياً؟ (<c>R-19</c>) — يُطفأ عند أول تعديل/حذف يدوي.</summary>
    protected bool NotesAuto { get; set; } = true;

    /// <summary>عمق كتم معالجات البيان أثناء الكتابة البرمجية (تحميل مستند · توليد تلقائي · إعادة ضبط).</summary>
    protected int SuppressAutoNotesDepth => _suppressAutoNotes;

    // RULE-N145/WFO1000: سطح العنصر وقت التشغيل لا خاصية مصمّم.
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Control View => this;

    public virtual CashDocumentKind Kind => default;
    public virtual int PreferredHeight => 0;
    public virtual bool SupportsPost => false;
    public virtual bool SupportsCancel => false;
    public virtual bool AllowsEdit => false;
    public virtual bool SupportsLinkMode => false;
    public virtual bool IsEditLocked => false;
    public virtual string DocumentNumberText => string.Empty;
    public virtual bool IsDirty => false;
    public virtual string PartyDisplay => string.Empty;

    /// <summary>معرّف الطرف المختار — افتراضياً 0 (لغير ذي طرف/T5)؛ تعيده العناصر ذات الطرف.</summary>
    public virtual int PartyId => 0;

    public event EventHandler? TotalsChanged;
    public event EventHandler? DirtyChanged;
    public event EventHandler? PartyChanged;

    /// <summary>يربط العنصر بحاوية الخدمات — إلزامي قبل أي استدعاء خدمة.</summary>
    public virtual void Attach(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

    /// <summary>افتراضي: لا-op — يُنفّذه <c>ctrlReversalEditor</c> وحده (T3/T4 — يُحقن النوع قبل <see cref="Attach"/>).</summary>
    public virtual void Configure(CashDocumentKind kind) { }

    /// <summary>افتراضي: لا-op — يُنفّذه <c>ctrlReversalEditor</c> وحده (قائمة السياق «عكس السند» — T3/T4).</summary>
    public virtual Task ApplyReversalSourceAsync(int partyId, string? partyName, CashReversalSourceDto source)
        => Task.CompletedTask;

    /// <summary>يحلّ خدمة من الحاوية الموصولة (بعد <see cref="Attach"/> فقط).</summary>
    protected T Resolve<T>() where T : notnull
    {
        if (ServiceProvider is null)
            throw new InvalidOperationException("لم يتم تهيئة المكوّن بالخدمات. أعد فتح الشاشة.");

        return ServiceProvider.GetRequiredService<T>();
    }

    // ── لوحة المفاتيح (RULE-N40…N47 · RULE-N191) ─────────────────────────────

    /// <summary>
    /// توصيل الدوال المقبولة لـ<c>Control</c> — استُدعيت مرة واحدة في منشئ العنصر قبل إضافته للشل
    /// فلا تتكرر توصيلات الشل على نفس الشجرة (<c>RULE-N134</c>/<c>RULE-N140</c>).
    /// <c>WireEnterAsTab</c> ثنائي الوسيط يعلن <c>Enter</c> مفتاحَ إدخال (<c>RULE-N193</c>)
    /// ويسلّم التركيز لزر الوضع عند آخر حقل (<c>RULE-N191</c>).
    /// </summary>
    protected void WireCommonKeyboard(Control scope, Func<Button?> primaryButton)
    {
        KeyboardHelper.WireEnterAsTab(scope, primaryButton);
        KeyboardHelper.WireSelectAllOnFocus(scope);
        KeyboardHelper.WireFocusHighlight(scope, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));
        KeyboardHelper.WireArrowNavigation(scope);
    }

    // ── البيان التلقائي (R-19) — نسخة واحدة في القاعدة ───────────────────────

    /// <summary>حقل البيان الذي يكتب فيه الـHelper — يُعلنه مصمّم كل عنصر.</summary>
    protected virtual TextBox NotesBox => null!;

    /// <summary>صيغة البيان التلقائي الخاصة بتركيبة العنصر (<c>AutoNotesHelper</c> هو البيت).</summary>
    protected virtual string BuildAutoNote() => string.Empty;

    /// <summary>كتم/فكّ معالجات البيان أثناء التعبئة البرمجية.</summary>
    protected void BeginSuppressAutoNotes() => _suppressAutoNotes++;

    protected void EndSuppressAutoNotes()
    {
        if (_suppressAutoNotes > 0) _suppressAutoNotes--;
    }

    /// <summary>كتب نص البيان برمجياً بلا اعتباره تعديلاً يدوياً.</summary>
    protected void SetNotesTextSilently(string text)
    {
        _suppressAutoNotes++;
        try
        {
            if (!string.Equals(NotesBox.Text, text, StringComparison.Ordinal))
                NotesBox.Text = text;
        }
        finally
        {
            _suppressAutoNotes--;
        }
    }

    /// <summary>إعادة توليد البيان التلقائي ما دام العلم فعّالاً (<c>R-19-3</c>).</summary>
    protected void RefreshAutoNotes()
    {
        if (_suppressAutoNotes > 0 || !NotesAuto) return;
        SetNotesTextSilently(BuildAutoNote());
    }

    /// <summary>تعديل يدوي (كتابة/حذف) ⇒ يُطفأ علم التلقائي ولا يُمحى نص المستخدم بعدها (<c>R-19-2</c>).</summary>
    protected void HandleNotesTextChanged()
    {
        if (_suppressAutoNotes > 0) return;
        NotesAuto = false;
    }

    /// <summary>رفع حدث تغيّر المجاميع/البيان للشل.</summary>
    protected void RaiseTotalsChanged() => TotalsChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>رفع حدث تغيّر حالة «التغييرات غير المحفوظة» للشل.</summary>
    protected void RaiseDirtyChanged() => DirtyChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>رفع حدث تغيّر الطرف المختار للشل (ترشيح الشبكة بالطرف).</summary>
    protected void RaisePartyChanged() => PartyChanged?.Invoke(this, EventArgs.Empty);

    // ── العقد (ينفّذه العنصر) ─────────────────────────────────────────────────
    public virtual Task InitializeAsync(CancellationToken ct = default) => Task.CompletedTask;
    public virtual Task LoadDocumentAsync(CashDocumentDto? document, CancellationToken ct = default) => Task.CompletedTask;
    public virtual void ResetNew() { }
    public virtual Task LoadNextNumberAsync(CancellationToken ct = default) => Task.CompletedTask;
    public virtual void SetEditable(bool enabled) { }

    /// <summary>افتراضي: لا-op لغير T1/T2 (الربط خاص بهما — <c>SetLinkMode</c>).</summary>
    public virtual void SetLinkMode(bool invoiceMode)
    {
    }

    public virtual void BeginEdit() { }
    public virtual void FocusFirstField() { }
    // CS0108: الاسم مفروض بالعقد ICashDocumentEditor.Validate وليس ContainerControl.Validate() الموروث.
    public virtual new IReadOnlyList<(Control Field, string Message)> Validate() => Array.Empty<(Control Field, string Message)>();
    public virtual bool TryReadDocumentNumber(bool isNew, out int? enteredNo) { enteredNo = null; return true; }
    public virtual CashDocumentSaveRequest BuildSaveRequest(int? documentId)
        => throw new NotSupportedException("CashDocumentEditorBase.BuildSaveRequest — ينفّذه العنصر المشتق.");
}
