using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.DTO;
using Serilog;

namespace SalesSystem.Desktop.Suppliers.Controls;

/// <summary>
/// «بطاقة المورد + بحث» — عنصر قابل للتضمين (F-002 · نسخة مطابقة لوحدة العملاء المشهودة).
/// <para>
/// صندوق بحث واحد باقتراحات (<see cref="ComboBox"/>) بدل «تصفية بـ + حقل نص + زر بحث»:
/// الكتابة تُقترح الأسماء/الهواتف، واختيار أي اقتراح يُحمّل البطاقة فوراً — فلا خطوة
/// «اضغط بحث» ولا حقلان متزامنان (قرار المالك المعتمد في وحدة العملاء).
/// </para>
/// <para>
/// البيانات كلها من <c>ISupplierDesktopService</c> فقط، والبطاقة <see cref="ctrlSupplierCard"/>
/// لا تعرف أي خدمة. والقائمة تُحمَّل مرة واحدة (كسولة) وتُحدَّث بزر «تحديث القائمة» — فلا طلب
/// خدمة مع كل حرف يكتبه المستخدم.
/// </para>
/// </summary>
public partial class ctrlSupplierCardWithFilter : UserControl
{
    private const string NotAttachedMessage = "لم يتم تهيئة مكوّن البحث عن المورد. أعد فتح الشاشة.";

    private const string NoMatchMessage = "لا يوجد مورد مطابق";

    private const string EmptySearchMessage = "يرجى كتابة اسم المورد أو رقم هاتفه أولاً.";

    private const string ListLoadFailedMessage = "تعذر تحميل قائمة الموردين. يرجى إعادة المحاولة.";

    private IServiceProvider? _serviceProvider;

    /// <summary>اقتراحات صندوق البحث (اسم معروض + معرّف) — مرتَّبة بالاسم.</summary>
    private readonly List<SupplierPick> _picks = [];

    /// <summary>مقارنة فورية: المعرّف ← الاقتراح (بلا بحث خطّي).</summary>
    private readonly Dictionary<int, SupplierPick> _pickById = [];

    /// <summary>سجلات الخدمة كاملة (للاسم/الهاتف في المطابقة) — تُملأ مع القائمة بلا طلب إضافي.</summary>
    private readonly Dictionary<int, SupplierDto> _byId = [];

    /// <summary>هل حُمّلت القائمة مرة واحدة؟ (التحميل كسول — أول استخدام فقط).</summary>
    private bool _listLoaded;

    /// <summary>تحميل بطاقة جارٍ — يمنع تداخل تحميلين على البطاقة نفسها.</summary>
    private bool _isSearching;

    /// <summary>منع إعادة الدخول: نضبط الاختيار برمجياً فلا يجب أن يُطلق تحميلاً.</summary>
    private bool _syncingCombo;

    public ctrlSupplierCardWithFilter()
    {
        InitializeComponent();

        // المنتقي/العنصر المضمَّن لا يُنفّذ «تعديل بيانات المورد» ⇒ يُخفى الرابط بدل تركه بلا فعل
        // (نموذج العرض وحده يعرضه ويستهلك EditRequested — درس F2-3).
        ctrlSupplierCard1.ShowEditLink = false;

        // عناصر مصدر الاقتراح: سجلات مُسمّاة، والعرض من خاصية Display لا من نص حر (RULE-N60).
        cbSupplier.DisplayMember = nameof(SupplierPick.Display);

        // RULE-N40…RULE-N47 — النسخة ثنائية الوسيط تُعلن Enter مفتاحَ إدخال (RULE-N193) وتحترم
        // e.Handled ⇒ Enter في صندوق البحث يُنفّذ بحثنا ولا ينقل التركيز ولا ينفّذ AcceptButton.
        KeyboardHelper.WireEnterAsTab(gbFilters, () => btnReload);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);
        KeyboardHelper.WireButtonDisabledVisual(btnReload, btnAddNew);   // RULE-N43

        // WireGlobalShortcuts غير منطبقة على UserControl (توقيعها Form) — الاختصارات في النماذج الحاضنة.

        ApplyUiTheme();
    }

    // ── العقد المشترك لبطاقات الكيانات (F-002 — لا يُخترع لكل وحدة) ────────────

    /// <summary>يُطلق بعد كل عرض/تصفير — يُقرأ منه المورد المختار (وعنصر <c>null</c> عند التصفير).</summary>
    public event EventHandler<SupplierDto?>? SupplierSelected;

    /// <summary>
    /// تعطيل/تفعيل صندوق البحث كاملاً (التسمية + الصندوق + زرّيه). التعطيل <b>لا يُصفّر</b>
    /// البطاقة (نمط المرجع: يُقفل بعد الاختيار فيبقى السجل معروضاً).
    /// </summary>
    // WFO1000: واجهة وقت تشغيل لا خاصية مصمّم — المصمّم لا يعرضها ولا يُسلسلها.
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool FilterEnabled
    {
        get => gbFilters.Enabled;
        set => gbFilters.Enabled = value;
    }

    // WFO1000: واجهة وقت تشغيل لا خاصية مصمّم — المصمّم لا يعرضها ولا يُسلسلها.
    /// <summary>إظهار/إخفاء زر «جديد» (منتقيات لا تُنشئ سجلات تخفيه).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowAddNew
    {
        get => btnAddNew.Visible;
        set => btnAddNew.Visible = value;
    }

    /// <summary>يربط العنصر بحاوية الخدمات — إلزامي قبل أي بحث.</summary>
    public void Attach(IServiceProvider serviceProvider)
    {
        if (serviceProvider is null)
        {
            clsDialogs.Warning(NotAttachedMessage);
            return;
        }

        _serviceProvider = serviceProvider;
    }

    /// <summary>تحميل بطاقة مورد بمعرّفه (مع مزامنة صندوق البحث إن كان السجل في القائمة).</summary>
    public async Task LoadSupplierAsync(int id, CancellationToken ct = default)
    {
        if (!_EnsureAttached()) return;

        if (id <= 0)
        {
            _ClearSelection("يرجى إدخال معرّف مورد صحيح.");
            return;
        }

        if (_isSearching) return;

        _isSearching = true;
        try
        {
            await _EnsureListAsync(ct);   // تملك مؤشر الانتظار الخاص بها

            Cursor = Cursors.WaitCursor;
            var result = await Service.GetByIdAsync(id, ct);

            if (!result.IsSuccess || result.Value is null)
            {
                _ClearSelection(NoMatchMessage);
                return;
            }

            _Show(result.Value, syncCombo: true);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل بطاقة المورد {SupplierId}", id);
            _ClearSelection("تعذر تحميل بطاقة المورد. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSearching = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// البحث داخل القائمة المحمّلة بالاسم أو الهاتف (بلا طلب قائمة جديد)، ثم طلب واحد
    /// للسجل عبر <c>GetByIdAsync</c> — فالبيانات المعروضة هي بيانات الخدمة لا نص القائمة.
    /// </summary>
    public async Task LoadSupplierAsync(string name, CancellationToken ct = default)
    {
        string typed = name?.Trim() ?? string.Empty;

        if (typed.Length == 0)
        {
            _ClearSelection(EmptySearchMessage);
            return;
        }

        try
        {
            if (!_EnsureAttached()) return;

            if (!await _EnsureListAsync(ct))
            {
                _ClearSelection(ListLoadFailedMessage);
                return;
            }

            var pick = _ResolveTyped(typed);
            if (pick is null)
            {
                _ClearSelection(NoMatchMessage);
                return;
            }

            await LoadSupplierAsync(pick.Id, ct);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء البحث عن مورد بالاسم {Name}", typed);
            _ClearSelection("تعذر البحث عن المورد. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>يُفرّغ البطاقة (بلا بحث وبلا رسالة) — يُستدعى عند تغيير السياق في الحاضن.</summary>
    public void ResetSupplierInfo() => ctrlSupplierCard1.ResetSupplierInfo();

    /// <summary>يضع المؤشر في صندوق البحث ويحدد نصه (نمط المرجع: بعد الإضافة أو عند بدء البحث).</summary>
    public void FilterFocus()
    {
        if (!gbFilters.Enabled) return;

        cbSupplier.Focus();
        cbSupplier.SelectAll();
    }

    // ── المظهر ────────────────────────────────────────────────────────────────

    /// <summary>الثيم (RULE-N50): آخر خطوة دائماً هي <c>GreenThemeHelper.Apply</c>.</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── قائمة الاقتراحات ──────────────────────────────────────────────────────

    /// <summary>
    /// تحميل القائمة مرة واحدة (كسول). تُعيد <c>false</c> عند فشل القراءة — والمتصل هو من
    /// يُظهر الرسالة العربية، فالدالة نفسها بلا <c>catch</c> (RULE-N205: الحدّ عند المستدعي).
    /// </summary>
    private async Task<bool> _EnsureListAsync(CancellationToken ct)
    {
        if (_listLoaded) return true;
        if (_serviceProvider is null) return false;

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await Service.GetAllAsync(search: null, includeInactive: true, ct);

            if (!result.IsSuccess || result.Value is null) return false;

            _picks.Clear();
            _pickById.Clear();
            _byId.Clear();

            foreach (var supplier in result.Value.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase))
            {
                var pick = new SupplierPick(supplier.Id, _BuildDisplay(supplier));

                _picks.Add(pick);
                _pickById[supplier.Id] = pick;
                _byId[supplier.Id] = supplier;
            }

            _listLoaded = true;

            _BindCombo((cbSupplier.SelectedItem as SupplierPick)?.Id);
            return true;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>يملأ الصندوق بالاقتراحات ويُعيد تحديد المورد الحالي إن بقي في القائمة.</summary>
    private void _BindCombo(int? selectedId)
    {
        _syncingCombo = true;
        try
        {
            cbSupplier.BeginUpdate();
            cbSupplier.Items.Clear();
            cbSupplier.Items.AddRange(_picks.Cast<object>().ToArray());
            cbSupplier.EndUpdate();

            if (selectedId is int id && _pickById.TryGetValue(id, out var pick))
                cbSupplier.SelectedItem = pick;
            else
                cbSupplier.SelectedIndex = -1;
        }
        finally
        {
            _syncingCombo = false;
        }
    }

    /// <summary>
    /// مزامنة الصندوق مع سجل معروض بلا إعادة دخول: موجود في القائمة ⇒ يُحدَّد؛ غير موجود
    /// (سجل معطّل/جديد لم تُحدَّث القائمة) ⇒ يُعرض نصه بلا اختيار فلا تظهر قائمة فارغة.
    /// </summary>
    private void _SyncComboTo(SupplierDto supplier)
    {
        _syncingCombo = true;
        try
        {
            if (_pickById.TryGetValue(supplier.Id, out var pick))
            {
                if (!ReferenceEquals(cbSupplier.SelectedItem, pick)) cbSupplier.SelectedItem = pick;
                return;
            }

            cbSupplier.SelectedIndex = -1;
            cbSupplier.Text = _BuildDisplay(supplier);
        }
        finally
        {
            _syncingCombo = false;
        }
    }

    /// <summary>
    /// مطابقة النص المكتوب بالترتيب: العرض الكامل ← الاسم بالضبط ← الهاتف بالضبط ←
    /// أول اقتراح يبدأ بالنص (اقتراح لا يطابق يبقى «لا يوجد مورد مطابق»).
    /// </summary>
    private SupplierPick? _ResolveTyped(string typed)
    {
        var byDisplay = _picks.FirstOrDefault(p =>
            string.Equals(p.Display, typed, StringComparison.CurrentCultureIgnoreCase));

        if (byDisplay is not null) return byDisplay;

        var byName = _picks.FirstOrDefault(p =>
            _byId.TryGetValue(p.Id, out var supplier) &&
            string.Equals(supplier.Name?.Trim(), typed, StringComparison.CurrentCultureIgnoreCase));

        if (byName is not null) return byName;

        var byPhone = _picks.FirstOrDefault(p =>
            _byId.TryGetValue(p.Id, out var supplier) &&
            string.Equals(supplier.Phone?.Trim(), typed, StringComparison.OrdinalIgnoreCase));

        if (byPhone is not null) return byPhone;

        return _picks.FirstOrDefault(p =>
            p.Display.StartsWith(typed, StringComparison.CurrentCultureIgnoreCase));
    }

    /// <summary>
    /// نص الاقتراح: «الاسم (الرقم) — الهاتف» (RULE-N264) وينحدر بنظافة عند غياب أحدهما
    /// (ولا يظهر «— —» أبداً).
    /// </summary>
    private static string _BuildDisplay(SupplierDto supplier)
    {
        string name = supplier.Name?.Trim() ?? string.Empty;
        string phone = supplier.Phone?.Trim() ?? string.Empty;

        if (name.Length == 0 && phone.Length == 0) return "مورد #" + supplier.Id;
        if (name.Length == 0) return $"مورد #{supplier.Id} — {phone}";
        if (phone.Length == 0) return $"{name} ({supplier.Id})";

        return $"{name} ({supplier.Id}) — {phone}";
    }

    // ── المعالجات ─────────────────────────────────────────────────────────────

    /// <summary>اختيار اقتراح = تحميل فوري للبطاقة (بلا زر بحث) — والمزامنة البرمجية لا تُعيد الدخول.</summary>
    private void cbSupplier_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_syncingCombo || _isSearching) return;
        if (cbSupplier.SelectedItem is not SupplierPick pick) return;

        // حدّ الخطأ موجود داخل LoadSupplierAsync (RULE-N205) ⇒ لا حارس ثانٍ هنا.
        _ = LoadSupplierAsync(pick.Id);
    }

    /// <summary>
    /// Enter في صندوق البحث = ابحث عن النص المكتوب (مثل RULE-N42/RULE-N59)، ويُعلَن كمُعالَج
    /// فلا ينقل التركيز ولا ينفّذ <c>AcceptButton</c> للحاضن (PILOT-13 / RULE-N153).
    /// </summary>
    private void cbSupplier_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        _ = _SearchTypedAsync();
    }

    /// <summary>«تحديث القائمة»: يُفرّغ القائمة ويُعيد تحميلها ويُعيد تحديد المورد الحالي إن بقي.</summary>
    private async void btnReload_Click(object? sender, EventArgs e)
    {
        if (_isSearching) return;
        if (!_EnsureAttached()) return;

        try
        {
            int? currentId = (cbSupplier.SelectedItem as SupplierPick)?.Id;

            _listLoaded = false;
            _BindCombo(null);

            if (!await _EnsureListAsync(CancellationToken.None))
            {
                clsDialogs.Error(ListLoadFailedMessage);
                return;
            }

            _BindCombo(currentId);

            // السجل السابق لم يعد في القائمة (حُذف) ⇒ لا تُترك بطاقة معلّقة على سجل غير موجود.
            if (currentId is int id && !_pickById.ContainsKey(id)) _ClearSelection(null);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث قائمة الموردين في مكوّن البحث");
            clsDialogs.Error("تعذر تحديث قائمة الموردين. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>زر «جديد»: يفتح دليل الموردين من DI عبر البيت الواحد لفتح النماذج (RULE-N132).</summary>
    private void btnAddNew_Click(object? sender, EventArgs e)
    {
        if (!_EnsureAttached()) return;

        try
        {
            // RULE-N133: تُفحص النافذة المفتوحة **قبل** إنشاء نسخة جديدة — فلا تتسرّب نسخة حديثة.
            var existing = Application.OpenForms.OfType<frmCRUDCSupplierMaster>().FirstOrDefault();
            if (existing is { IsDisposed: false })
            {
                existing.Activate();
                existing.BringToFront();
                return;
            }

            var master = _serviceProvider!.GetRequiredService<frmCRUDCSupplierMaster>();
            clsGlobal._OpenForm(master);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح دليل الموردين من بطاقة المورد");
            clsDialogs.Error("تعذر فتح دليل الموردين. يرجى إعادة المحاولة.");
        }
    }

    // ── الحالة الداخلية ───────────────────────────────────────────────────────

    private ISupplierDesktopService Service
        => _serviceProvider!.GetRequiredService<ISupplierDesktopService>();

    private bool _EnsureAttached()
    {
        if (_serviceProvider is not null) return true;

        clsDialogs.Warning(NotAttachedMessage);
        return false;
    }

    /// <summary>
    /// بحث Enter على النص المكتوب — يُستدعى بلا انتظار من معالج متزامن ⇒ <b>هو</b> حدّ الخطأ
    /// (RULE-N205). نجاحه يُطلق مساراً واحداً: تحديد الاقتراح ⇒ <c>SelectedIndexChanged</c> ⇒ تحميل.
    /// </summary>
    private async Task _SearchTypedAsync()
    {
        try
        {
            if (!_EnsureAttached()) return;

            string typed = cbSupplier.Text.Trim();

            if (typed.Length == 0)
            {
                _ClearSelection(EmptySearchMessage);
                return;
            }

            if (!await _EnsureListAsync(CancellationToken.None))
            {
                _ClearSelection(ListLoadFailedMessage);
                return;
            }

            var pick = _ResolveTyped(typed);

            if (pick is null)
            {
                _ClearSelection(NoMatchMessage);
                return;
            }

            if (ReferenceEquals(cbSupplier.SelectedItem, pick))
                await LoadSupplierAsync(pick.Id);   // مُحدَّد أصلاً ⇒ لا حدث تغيير ليُعتمد عليه
            else
                cbSupplier.SelectedItem = pick;     // يُطلق المسار الواحد
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء البحث عن مورد من مربع الاقتراح");
            clsDialogs.Error("تعذر تنفيذ البحث. يرجى المحاولة مرة أخرى.");
        }
    }

    /// <summary>يعرض سجلاً ويُبلّغ الحاضن — الإبلاغ مقصور على وضع التصفية المفعّلة (نمط المرجع).</summary>
    private void _Show(SupplierDto supplier, bool syncCombo)
    {
        if (syncCombo) _SyncComboTo(supplier);

        ctrlSupplierCard1.LoadData(supplier);

        if (FilterEnabled) SupplierSelected?.Invoke(this, supplier);
    }

    /// <summary>يُصفّر البطاقة ويُبلّغ الحاضن بالتصفير (حتى يُعطّل زر «اختيار» في المنتقي).</summary>
    private void _ClearSelection(string? message)
    {
        ctrlSupplierCard1.ResetSupplierInfo();

        _syncingCombo = true;
        try
        {
            cbSupplier.SelectedIndex = -1;
            cbSupplier.Text = string.Empty;
        }
        finally
        {
            _syncingCombo = false;
        }

        if (!string.IsNullOrWhiteSpace(message)) clsDialogs.Warning(message);

        if (FilterEnabled) SupplierSelected?.Invoke(this, null);
    }

    // ── عناصر داخلية ──────────────────────────────────────────────────────────

    /// <summary>اقتراح واحد في صندوق البحث: معرّف + نص معروض (DisplayMember).</summary>
    private sealed record SupplierPick(int Id, string Display);
}
