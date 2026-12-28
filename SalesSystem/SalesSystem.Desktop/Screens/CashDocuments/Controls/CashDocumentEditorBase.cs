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
public abstract class CashDocumentEditorBase : UserControl, ICashDocumentEditor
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

    public abstract CashDocumentKind Kind { get; }
    public abstract int PreferredHeight { get; }
    public abstract bool SupportsPost { get; }
    public abstract bool SupportsCancel { get; }
    public abstract bool AllowsEdit { get; }
    public virtual bool SupportsLinkMode => false;
    public abstract bool IsEditLocked { get; }
    public abstract string DocumentNumberText { get; }
    public abstract bool IsDirty { get; }
    public abstract string PartyDisplay { get; }

    public event EventHandler? TotalsChanged;
    public event EventHandler? DirtyChanged;

    /// <summary>يربط العنصر بحاوية الخدمات — إلزامي قبل أي استدعاء خدمة.</summary>
    public virtual void Attach(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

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
    protected abstract TextBox NotesBox { get; }

    /// <summary>صيغة البيان التلقائي الخاصة بتركيبة العنصر (<c>AutoNotesHelper</c> هو البيت).</summary>
    protected abstract string BuildAutoNote();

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

    // ── العقد (ينفّذه العنصر) ─────────────────────────────────────────────────
    public abstract Task InitializeAsync(CancellationToken ct = default);
    public abstract Task LoadDocumentAsync(CashDocumentDto? document, CancellationToken ct = default);
    public abstract void ResetNew();
    public abstract Task LoadNextNumberAsync(CancellationToken ct = default);
    public abstract void SetEditable(bool enabled);

    /// <summary>افتراضي: لا-op لغير T1/T2 (الربط خاص بهما — <c>SetLinkMode</c>).</summary>
    public virtual void SetLinkMode(bool invoiceMode)
    {
    }

    public abstract void BeginEdit();
    public abstract void FocusFirstField();
    // CS0108: الاسم مفروض بالعقد ICashDocumentEditor.Validate وليس ContainerControl.Validate() الموروث.
    public abstract new IReadOnlyList<(Control Field, string Message)> Validate();
    public abstract bool TryReadDocumentNumber(bool isNew, out int? enteredNo);
    public abstract CashDocumentSaveRequest BuildSaveRequest(int? documentId);
}
