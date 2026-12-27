// -----------------------------------------------------------------------------
// DefaultSelectionHelper.cs — البيت الواحد لاختيار المخزن/الصندوق الافتراضي (RULE-N169 · RULE-N192)
//
// الهدف: كل شاشة تحتوي قائمة مخزن أو صندوق تعرض «الاسم (الرقم)» وتوسم الافتراضي
// بـ«— افتراضي» وتختاره تلقائياً — بمنطق واحد مشترك يُستهلك من كل الشاشات بلا نسخ
// (RULE-N169…RULE-N172)، وتُقرأ مفاتيحه وافتراضياته حيّة من DefaultSelectionOptions.
//
// الاستهلاك (سطر لكل شاشة):
//     await DefaultSelectionHelper.ApplyWarehouseDefaultAsync(_serviceProvider, cmbWarehouse, warehouses);
//     await DefaultSelectionHelper.ApplyCashBoxDefaultAsync(_serviceProvider, cmbCashBox, cashBoxes);
//     if (!DefaultSelectionHelper.EnsureWarehouseSelected(cmbWarehouse)) return;
//
// قواعد ملزمة:
//   • لا ألوان ولا استدعاء رسائل إلا في EnsureWarehouseSelected عبر clsDialogs وحده.
//   • قراءة الإعدادات هي الحدّ الوحيد المسموح فيه بـ try/catch — أي فشل/غياب ⇒ بلا افتراضي
//     بلا رمي وبلا رسالة (RULE-N205).
//   • ترتيب الربط ملزم: DisplayMember/ValueMember قبل DataSource (قاعدة WinForms).
// -----------------------------------------------------------------------------

using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لقيم اختيار المخزن/الصندوق الافتراضي المشتركة (<c>RULE-N192</c>):
/// مفاتيح <c>SystemSettings</c> الافتراضية وسلوك الرجوع إلى أول نشط — تُقرأ حيّة عند كل استخدام
/// فتغييرها من هنا يسري على كل الشاشات بلا لمسها.
/// </summary>
public static class DefaultSelectionOptions
{
    // الافتراضيات المعلنة مرة واحدة — نقطة الاسترجاع ResetToDefaults تستخدمها.
    private const string DefaultWarehouseKey = "DefaultWarehouse";
    private const string DefaultCashBoxKey = "DefaultCashBox";
    private const string DefaultCashCustomerKey = "DefaultCashCustomerId";
    private const string DefaultCashSupplierKey = "DefaultCashSupplierId";
    private const bool DefaultFallback = true;

    /// <summary>مفتاح إعداد معرف المخزن الافتراضي في <c>SystemSettings</c>.</summary>
    public static string WarehouseSettingKey { get; set; } = DefaultWarehouseKey;

    /// <summary>مفتاح إعداد معرف الصندوق الافتراضي في <c>SystemSettings</c>.</summary>
    public static string CashBoxSettingKey { get; set; } = DefaultCashBoxKey;

    /// <summary>مفتاح إعداد معرّف العميل النقدي الافتراضي في SystemSettings.</summary>
    public static string CashCustomerSettingKey { get; set; } = DefaultCashCustomerKey;

    /// <summary>مفتاح إعداد معرّف المورد النقدي الافتراضي في SystemSettings.</summary>
    public static string CashSupplierSettingKey { get; set; } = DefaultCashSupplierKey;

    /// <summary>عند غياب الافتراضي: اختيار أول عنصر نشط (بالأصغر <c>Id</c>) بدلاً من ترك الاختيار فارغاً.</summary>
    public static bool FallbackToFirstActive { get; set; } = DefaultFallback;

    /// <summary>يُعيد القيم الخمس إلى افتراضياتها المعلنة أعلاه.</summary>
    public static void ResetToDefaults()
    {
        WarehouseSettingKey = DefaultWarehouseKey;
        CashBoxSettingKey = DefaultCashBoxKey;
        CashCustomerSettingKey = DefaultCashCustomerKey;
        CashSupplierSettingKey = DefaultCashSupplierKey;
        FallbackToFirstActive = DefaultFallback;
    }
}

/// <summary>عنصر قائمة المخزن المعروض في <c>ComboBox</c> (Id من نفس نوع <see cref="WarehouseDto.Id"/>).</summary>
public sealed record WarehouseOption(short Id, string Name, string Display);

/// <summary>عنصر قائمة الصندوق المعروض في <c>ComboBox</c> (Id من نفس نوع <see cref="CashBoxDto.Id"/>).</summary>
public sealed record CashBoxOption(int Id, string Name, string Display);

/// <summary>
/// منطق عرض واختيار المخزن/الصندوق الافتراضي في مكان واحد (<c>RULE-N169</c>…<c>RULE-N172</c>).
/// </summary>
public static class DefaultSelectionHelper
{
    /// <summary>
    /// يبني قائمة المخازن بنمط «الاسم (الرقم)» ووسم «— افتراضي» للافتراضي النشط،
    /// ويربط <paramref name="combo"/> بها ثم يختار الافتراضي (أو أول نشط بالأصغر <c>Id</c> عند التفعيل).
    /// </summary>
    public static async Task ApplyWarehouseDefaultAsync(
        IServiceProvider serviceProvider,
        ComboBox combo,
        IEnumerable<WarehouseDto> warehouses,
        bool applySelection = true,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(combo);
        ArgumentNullException.ThrowIfNull(warehouses);

        var defaultId = await ReadDefaultIdAsync(
            serviceProvider, DefaultSelectionOptions.WarehouseSettingKey, ct);

        var options = new List<WarehouseOption>();
        var defaultActiveIndex = -1;
        var firstActiveIndex = -1;
        short? smallestActiveId = null;

        foreach (var warehouse in warehouses)
        {
            var index = options.Count;
            var isDefaultActive = defaultId.HasValue
                && warehouse.Id == defaultId.Value
                && warehouse.IsActive;

            var display = isDefaultActive
                ? $"{warehouse.Name} ({warehouse.Id}) — افتراضي"
                : $"{warehouse.Name} ({warehouse.Id})";

            if (isDefaultActive)
                defaultActiveIndex = index;

            if (warehouse.IsActive && (smallestActiveId is null || warehouse.Id < smallestActiveId.Value))
            {
                smallestActiveId = warehouse.Id;
                firstActiveIndex = index;
            }

            options.Add(new WarehouseOption(warehouse.Id, warehouse.Name, display));
        }

        var previousSelectedValue = applySelection ? null : combo.SelectedValue;
        BindAndApplySelection(
            combo, options, defaultActiveIndex, firstActiveIndex, applySelection,
            previousSelectedValue, nameof(WarehouseOption.Display), nameof(WarehouseOption.Id));
    }

    /// <summary>
    /// يبني قائمة الصناديق بنمط «الاسم (الرقم)» ووسم «— افتراضي» للافتراضي النشط،
    /// ويربط <paramref name="combo"/> بها ثم يختار الافتراضي (أو أول نشط بالأصغر <c>Id</c> عند التفعيل).
    /// </summary>
    public static async Task ApplyCashBoxDefaultAsync(
        IServiceProvider serviceProvider,
        ComboBox combo,
        IEnumerable<CashBoxDto> cashBoxes,
        bool applySelection = true,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(combo);
        ArgumentNullException.ThrowIfNull(cashBoxes);

        var defaultId = await ReadDefaultIdAsync(
            serviceProvider, DefaultSelectionOptions.CashBoxSettingKey, ct);

        var options = new List<CashBoxOption>();
        var defaultActiveIndex = -1;
        var firstActiveIndex = -1;
        int? smallestActiveId = null;

        foreach (var cashBox in cashBoxes)
        {
            var index = options.Count;
            var isDefaultActive = defaultId.HasValue
                && cashBox.Id == defaultId.Value
                && cashBox.IsActive;

            var display = isDefaultActive
                ? $"{cashBox.Name} ({cashBox.Id}) — افتراضي"
                : $"{cashBox.Name} ({cashBox.Id})";

            if (isDefaultActive)
                defaultActiveIndex = index;

            if (cashBox.IsActive && (smallestActiveId is null || cashBox.Id < smallestActiveId.Value))
            {
                smallestActiveId = cashBox.Id;
                firstActiveIndex = index;
            }

            options.Add(new CashBoxOption(cashBox.Id, cashBox.Name, display));
        }

        var previousSelectedValue = applySelection ? null : combo.SelectedValue;
        BindAndApplySelection(
            combo, options, defaultActiveIndex, firstActiveIndex, applySelection,
            previousSelectedValue, nameof(CashBoxOption.Display), nameof(CashBoxOption.Id));
    }

    /// <summary>
    /// يربط قائمة المخازن بمربع اختيار «افتراضي» السلوك المعتمد في شاشات الحركات (2026-12-23):
    /// مستند جديد + افتراضي نشط موجود ⇒ المربع محدد والقائمة معطّلة ومختارة على الافتراضي؛
    /// غير ذلك ⇒ المربع غير محدد والقائمة مفعّلة (وفي التعديل لا يُصفَّر الاختيار — الشاشة تضبطه).
    /// يُوصِّل حدث <c>CheckedChanged</c> مرة واحدة لكل مربع بلا تكرار عند إعادة التحميل.
    /// </summary>
    public static async Task<bool> BindWarehouseDefaultToggleAsync(
        IServiceProvider serviceProvider, CheckBox chkDefault, ComboBox cmbWarehouse,
        IReadOnlyList<WarehouseDto> warehouses, bool isNewDocument, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(chkDefault);
        ArgumentNullException.ThrowIfNull(cmbWarehouse);
        ArgumentNullException.ThrowIfNull(warehouses);

        await ApplyWarehouseDefaultAsync(
            serviceProvider, cmbWarehouse, warehouses,
            applySelection: isNewDocument, ct: ct);

        var defaultId = await ReadDefaultWarehouseIdAsync(serviceProvider, ct);
        return BindToggleCore(
            chkDefault, cmbWarehouse, warehouses, defaultId,
            w => w.Id, w => w.IsActive, isNewDocument);
    }

    /// <summary>
    /// يربط قائمة الصناديق بمربع اختيار «افتراضي» بنفس سلوك <see cref="BindWarehouseDefaultToggleAsync"/>.
    /// </summary>
    public static async Task<bool> BindCashBoxDefaultToggleAsync(
        IServiceProvider serviceProvider, CheckBox chkDefault, ComboBox cmbCashBox,
        IReadOnlyList<CashBoxDto> cashBoxes, bool isNewDocument, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(chkDefault);
        ArgumentNullException.ThrowIfNull(cmbCashBox);
        ArgumentNullException.ThrowIfNull(cashBoxes);

        await ApplyCashBoxDefaultAsync(
            serviceProvider, cmbCashBox, cashBoxes,
            applySelection: isNewDocument, ct: ct);

        var defaultId = await ReadDefaultCashBoxIdAsync(serviceProvider, ct);
        return BindToggleCore(
            chkDefault, cmbCashBox, cashBoxes, defaultId,
            b => b.Id, b => b.IsActive, isNewDocument);
    }

    /// <summary>يحكم تفعيل المربع والقائمة معاً من مكان واحد: القائمة معطّلة متى كان المربع محدداً.</summary>
    public static void ApplyToggleEnabled(CheckBox chkDefault, ComboBox combo, bool fieldsEnabled)
    {
        chkDefault.Enabled = fieldsEnabled;
        combo.Enabled = fieldsEnabled && !chkDefault.Checked;
    }

    /// <summary>
    /// يُعيد المربع/القائمة إلى حالة «مستند جديد» بناءً على آخر ربط (بلا قراءة إعدادات جديدة):
    /// إن وُجد افتراضي نشط ⇒ المربع محدد والقائمة معطّلة على الافتراضي (الاختيار = DefaultActiveIndex)؛
    /// وإلا ⇒ المربع غير محدد والقائمة مفعّلة على أول نشط (الاختيار = FirstActiveIndex) وبلا افتراضي تبقى -1 إن لا نشط.
    /// </summary>
    public static void ReapplyDefaultState(CheckBox chkDefault, bool fieldsEnabled = true)
    {
        if (chkDefault is null || !ToggleBindings.TryGetValue(chkDefault, out var binding))
            return;

        if (binding.Combo.IsDisposed)
            return;

        if (binding.DefaultActiveIndex >= 0)
        {
            SetCheckedSuppressed(chkDefault, binding, true);
            binding.Combo.SelectedIndex = binding.DefaultActiveIndex;
            binding.Combo.Enabled = false;
        }
        else
        {
            SetCheckedSuppressed(chkDefault, binding, false);
            binding.Combo.SelectedIndex = binding.FirstActiveIndex;
            binding.Combo.Enabled = fieldsEnabled;
        }

        chkDefault.Enabled = fieldsEnabled;
    }

    /// <summary>
    /// يتحقق أن <paramref name="cmbWarehouse"/> يحمل مخزناً محدداً (قيمة رقمية موجبة)؛
    /// وإلا يعرض التحذير العربي الواحد من <see cref="WarehouseMessageHelper.SelectWarehouseFirstMessage"/>
    /// ويركّز الحقل إن أمكن ثم يُعيد <c>false</c>.
    /// </summary>
    public static bool EnsureWarehouseSelected(ComboBox cmbWarehouse)
    {
        if (cmbWarehouse is null)
            return false;

        var selectedValue = cmbWarehouse.SelectedValue;
        int warehouseId;

        if (selectedValue is short shortId)
            warehouseId = shortId;
        else if (selectedValue is int intId)
            warehouseId = intId;
        else if (selectedValue is long longId)
            warehouseId = (int)longId;
        else if (selectedValue is string text)
            warehouseId = int.TryParse(text, out var parsedId) ? parsedId : 0;
        else
            warehouseId = 0;

        if (warehouseId > 0)
            return true;

        clsDialogs.Warning(WarehouseMessageHelper.SelectWarehouseFirstMessage);
        if (cmbWarehouse.CanFocus)
            cmbWarehouse.Focus();

        return false;
    }

    // ── البيت الواحد لقراءة الافتراضي من SystemSettings (RULE-N205: الحدّ الوحيد بـ try/catch) ──

    /// <summary>
    /// يقرأ معرّف المخزن الافتراضي من <c>SystemSettings</c> (مفتاح <see cref="DefaultSelectionOptions.WarehouseSettingKey"/>)
    /// — نفس سلوك <see cref="ReadDefaultIdAsync"/>: بلا رمي، و<c>null</c> عند أي فشل/غياب.
    /// يُستهلك في شاشات الماستر لعمود «الافتراضي ✓» بلا قراءة/تحليل مكرّر للإعداد (<c>RULE-N172</c>).
    /// </summary>
    public static Task<int?> ReadDefaultWarehouseIdAsync(
        IServiceProvider serviceProvider, CancellationToken ct = default)
        => ReadDefaultIdAsync(serviceProvider, DefaultSelectionOptions.WarehouseSettingKey, ct);

    /// <summary>
    /// يقرأ معرّف الصندوق الافتراضي من <c>SystemSettings</c> (مفتاح <see cref="DefaultSelectionOptions.CashBoxSettingKey"/>)
    /// — نفس سلوك <see cref="ReadDefaultIdAsync"/>: بلا رمي، و<c>null</c> عند أي فشل/غياب.
    /// يُستهلك في شاشات الماستر لعمود «الافتراضي ✓» بلا قراءة/تحليل مكرّر للإعداد (<c>RULE-N172</c>).
    /// </summary>
    public static Task<int?> ReadDefaultCashBoxIdAsync(
        IServiceProvider serviceProvider, CancellationToken ct = default)
        => ReadDefaultIdAsync(serviceProvider, DefaultSelectionOptions.CashBoxSettingKey, ct);

    /// <summary>
    /// يقرأ معرّف العميل النقدي الافتراضي من <c>SystemSettings</c> (مفتاح <see cref="DefaultSelectionOptions.CashCustomerSettingKey"/>)
    /// — نفس سلوك <see cref="ReadDefaultIdAsync"/>: بلا رمي، و<c>null</c> عند أي فشل/غياب/قيمة غير موجبة.
    /// </summary>
    public static Task<int?> ReadDefaultCashCustomerIdAsync(
        IServiceProvider serviceProvider, CancellationToken ct = default)
        => ReadDefaultIdAsync(serviceProvider, DefaultSelectionOptions.CashCustomerSettingKey, ct);

    /// <summary>
    /// يقرأ معرّف المورد النقدي الافتراضي من <c>SystemSettings</c> (مفتاح <see cref="DefaultSelectionOptions.CashSupplierSettingKey"/>)
    /// — نفس سلوك <see cref="ReadDefaultIdAsync"/>: بلا رمي، و<c>null</c> عند أي فشل/غياب/قيمة غير موجبة.
    /// </summary>
    public static Task<int?> ReadDefaultCashSupplierIdAsync(
        IServiceProvider serviceProvider, CancellationToken ct = default)
        => ReadDefaultIdAsync(serviceProvider, DefaultSelectionOptions.CashSupplierSettingKey, ct);

    /// <summary>
    /// يقرأ قيمة المفتاح من <c>SystemSettings</c> ويعيدها رقماً موجباً؛
    /// أي فشل/غياب/قيمة غير صالحة ⇒ <c>null</c> بلا رمي وبلا رسالة.
    /// </summary>
    private static async Task<int?> ReadDefaultIdAsync(
        IServiceProvider serviceProvider, string settingKey, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(settingKey))
                return null;

            var settingsService = serviceProvider.GetRequiredService<ISettingsDesktopService>();
            var result = await settingsService.GetAllSystemSettingsAsync(ct);

            if (!result.IsSuccess || result.Value is null)
                return null;

            if (!result.Value.TryGetValue(settingKey, out var raw) || string.IsNullOrWhiteSpace(raw))
                return null;

            return int.TryParse(raw.Trim(), out var id) && id > 0 ? id : null;
        }
        catch (Exception)
        {
            // قراءة الإعدادات لا تُسقط الشاشة — أي فشل يعني «بلا افتراضي» بلا رسالة.
            return null;
        }
    }

    // ── الربط والاختيار الموحّد (RULE-N192: سياسة الاختيار تُقرأ حيّة من DefaultSelectionOptions) ──

    private static void BindAndApplySelection<TOption>(
        ComboBox combo,
        List<TOption> options,
        int defaultActiveIndex,
        int firstActiveIndex,
        bool applySelection,
        object? previousSelectedValue,
        string displayMember,
        string valueMember)
    {
        // ترتيب الربط ملزم: DisplayMember/ValueMember قبل DataSource (قاعدة WinForms).
        combo.DisplayMember = displayMember;
        combo.ValueMember = valueMember;
        combo.DataSource = options;

        if (applySelection)
        {
            combo.SelectedIndex = options.Count == 0
                ? -1
                : defaultActiveIndex >= 0
                    ? defaultActiveIndex
                    : DefaultSelectionOptions.FallbackToFirstActive ? firstActiveIndex : -1;
            return;
        }

        if (options.Count == 0)
        {
            combo.SelectedIndex = -1;
            return;
        }

        if (previousSelectedValue is null or DBNull)
            combo.SelectedIndex = -1;
        else
            combo.SelectedValue = previousSelectedValue;
    }

    // ── ربط مربع «افتراضي» (السلوك المعتمد في شاشات الحركات — 2026-12-23) ──

    /// <summary>
    /// ربط مشترك لحدث مربع «افتراضي» مع حالته لكل مربع على حدة:
    /// يُلغى أي اشتراك سابق ثم يُوصَّل واحد فقط (لا تكرار عند إعادة التحميل).
    /// </summary>
    private static readonly ConditionalWeakTable<CheckBox, ToggleBinding> ToggleBindings = new();

    /// <summary>حالة ربط مربع «افتراضي» بقائمته: مواضع الافتراضي النشط وأول نشط وراية الكتم اللحظي.</summary>
    private sealed class ToggleBinding
    {
        public ToggleBinding(ComboBox combo, int defaultActiveIndex, int firstActiveIndex)
        {
            Combo = combo;
            DefaultActiveIndex = defaultActiveIndex;
            FirstActiveIndex = firstActiveIndex;
        }

        public ComboBox Combo { get; }

        /// <summary>فهرس العنصر المطابق للافتراضي النشط في القائمة المربوطة، أو <c>-1</c> إن لم يوجد.</summary>
        public int DefaultActiveIndex { get; }

        /// <summary>فهرس أول عنصر نشط بالأصغر <c>Id</c> في القائمة المربوطة، أو <c>-1</c> إن لم يوجد نشط.</summary>
        public int FirstActiveIndex { get; }

        /// <summary>راية كتم داخلية: تُمنع معالجة <c>CheckedChanged</c> أثناء الضبط البرمجي.</summary>
        public bool Suppress { get; set; }
    }

    /// <summary>
    /// يحسب وجود افتراضي نشط وفهرسه وفهرس أول نشط بالأصغر <c>Id</c>، ثم يربط الحالة والمربع
    /// ويطبّق حالة الفتح الأولية:
    /// <c>isNewDocument && hasValidDefault</c> ⇒ محدد وقائمة معطّلة ويرجع <c>true</c>؛
    /// غير ذلك ⇒ غير محدد وقائمة مفعّلة ويرجع <c>false</c>.
    /// </summary>
    private static bool BindToggleCore<TItem>(
        CheckBox chkDefault,
        ComboBox combo,
        IReadOnlyList<TItem> items,
        int? defaultId,
        Func<TItem, int> idOf,
        Func<TItem, bool> isActiveOf,
        bool isNewDocument)
    {
        var defaultActiveIndex = -1;
        var firstActiveIndex = -1;
        var hasValidDefault = false;
        int? smallestActiveId = null;

        for (var i = 0; i < items.Count; i++)
        {
            var id = idOf(items[i]);
            var isActive = isActiveOf(items[i]);

            if (isActive && (smallestActiveId is null || id < smallestActiveId.Value))
            {
                smallestActiveId = id;
                firstActiveIndex = i;
            }

            if (defaultId.HasValue && id == defaultId.Value && isActive)
            {
                hasValidDefault = true;
                defaultActiveIndex = i;
            }
        }

        var binding = new ToggleBinding(combo, defaultActiveIndex, firstActiveIndex);
        chkDefault.CheckedChanged -= OnToggleChanged;
        chkDefault.CheckedChanged += OnToggleChanged;
        ToggleBindings.Remove(chkDefault);
        ToggleBindings.Add(chkDefault, binding);

        var applyDefault = isNewDocument && hasValidDefault;
        SetCheckedSuppressed(chkDefault, binding, applyDefault);
        combo.Enabled = !applyDefault;

        return applyDefault;
    }

    /// <summary>يضبط <c>Checked</c> برمجياً مع كتم معالجة الحدث لحظياً (بلا استدعاء منطق المستخدم).</summary>
    private static void SetCheckedSuppressed(CheckBox chkDefault, ToggleBinding binding, bool value)
    {
        binding.Suppress = true;
        try
        {
            chkDefault.Checked = value;
        }
        finally
        {
            binding.Suppress = false;
        }
    }

    /// <summary>
    /// معالج <c>CheckedChanged</c>: محدد ⇒ يُختار الافتراضي النشط وتُعطَّل القائمة؛ وإن لم يوجد
    /// افتراضي نشط يُعاد المربع غير محدد وتبقى القائمة مفعّلة فارغة (حالة ممنوعة: مربع محدد وقائمة معطّلة).
    /// غير محدد ⇒ تُفعَّل القائمة وتُصفَّر (<c>SelectedIndex = -1</c>) بلا اختيار.
    /// </summary>
    private static void OnToggleChanged(object? sender, EventArgs e)
    {
        if (sender is not CheckBox chkDefault || chkDefault.IsDisposed)
            return;

        if (!ToggleBindings.TryGetValue(chkDefault, out var binding) || binding.Suppress)
            return;

        if (binding.Combo.IsDisposed)
            return;

        if (chkDefault.Checked)
        {
            if (binding.DefaultActiveIndex < 0)
            {
                // لا يُسمح بحالة «مربع محدد + قائمة معطّلة وفارغة»: القائمة تبقى مفعّلة فارغة
                // فيمنعها الحارس/التحقق برسالة واضحة.
                SetCheckedSuppressed(chkDefault, binding, false);
                binding.Combo.Enabled = true;
                binding.Combo.SelectedIndex = -1;
                return;
            }

            binding.Combo.SelectedIndex = binding.DefaultActiveIndex;
            binding.Combo.Enabled = false;
        }
        else
        {
            binding.Combo.Enabled = true;
            binding.Combo.SelectedIndex = -1;
        }
    }
}
