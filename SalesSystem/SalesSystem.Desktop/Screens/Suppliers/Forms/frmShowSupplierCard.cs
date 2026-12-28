using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using Serilog;

namespace SalesSystem.Desktop.Suppliers.Forms;

/// <summary>
/// نموذج عرض بطاقة المورد (F-002) — غلاف <b>رقيق</b> حول <c>ctrlSupplierCard</c>:
/// يجلب السجل عبر <c>ISupplierDesktopService.GetByIdAsync</c> ويمرّره للبطاقة،
/// ويُغلقه/يفتح شاشة الدليل عبر البيت الواحد <see cref="clsGlobal._OpenForm"/> (RULE-N132).
/// </summary>
public partial class frmShowSupplierCard : Form
{
    private readonly IServiceProvider? _serviceProvider;

    /// <summary>
    /// منشئ التصميم — عام حتى يفتح النموذج في مصمّم Visual Studio بلا خدمات
    /// (RULE-N134: «المصمّم = التشغيل»)؛ حاوية DI تختار المُنشئ الأكثر وسائط.
    /// </summary>
    public frmShowSupplierCard()
    {
        InitializeComponent();

        // RULE-N40…RULE-N47 — الحقول/الروابط في هذه النافذة لا تُدخل بيانات، فالمستهلك منها
        // التحديد والتظليل والأسهم ومظهر التعطيل والاختصارات (RULE-N95).
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);
        KeyboardHelper.WireButtonDisabledVisual(btnEdit, btnClose);   // RULE-N43
        KeyboardHelper.WireGlobalShortcuts(this, (Keys.Escape, Close)); // RULE-N47

        // رابط البطاقة يُنفّذ نفس زر «تعديل» — مسار واحد للفتح، بلا منطق مكرر (RULE-N169).
        ctrlSupplierCard1.EditRequested += (_, _) => btnEdit.PerformClick();

        ApplyUiTheme();
        _UpdateButtonsState();
    }

    public frmShowSupplierCard(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
    }

    private ISupplierDesktopService Service
        => _serviceProvider!.GetRequiredService<ISupplierDesktopService>();

    // ── التحميل ───────────────────────────────────────────────────────────────

    /// <summary>
    /// يحمّل بطاقة المورد بمعرّفه. عند فشل القراءة: رسالة عربية عبر <see cref="clsDialogs"/> + تصفير
    /// البطاقة (لا يُعرض نصف سجل ولا يُسرَّب نص استثناء للمستخدم).
    /// </summary>
    public async Task LoadSupplierAsync(int id, CancellationToken ct = default)
    {
        if (_serviceProvider is null) return;

        if (id <= 0)
        {
            clsDialogs.Warning("تعذر تحميل بطاقة المورد: المعرّف غير صالح.");
            ctrlSupplierCard1.ResetSupplierInfo();
            _UpdateButtonsState();
            return;
        }

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await Service.GetByIdAsync(id, ct);

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Warning(result.Error ?? "تعذر تحميل بطاقة المورد. يرجى إعادة المحاولة.");
                ctrlSupplierCard1.ResetSupplierInfo();
                return;
            }

            ctrlSupplierCard1.LoadData(result.Value);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل بطاقة المورد {SupplierId}", id);
            clsDialogs.Warning("تعذر تحميل بطاقة المورد. يرجى إعادة المحاولة.");
            ctrlSupplierCard1.ResetSupplierInfo();
        }
        finally
        {
            Cursor = Cursors.Default;
            _UpdateButtonsState();
        }
    }

    // ── المظهر ────────────────────────────────────────────────────────────────

    /// <summary>الثيم (RULE-N50): آخر خطوة دائماً هي <c>GreenThemeHelper.Apply</c>.</summary>
    private void ApplyUiTheme()
    {
        // lblMode يُلوَّن تلقائياً عبر Walk داخل Apply (RULE-N53) — لا lblTitle ميتاً.
        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── آلة حالة الأزرار (RULE-N43) ───────────────────────────────────────────

    /// <summary>«تعديل» يعمل على بطاقة تحمل سجلاً فقط — لا زر بلا هدف.</summary>
    private void _UpdateButtonsState()
    {
        btnEdit.Enabled = ctrlSupplierCard1.SupplierId.HasValue;
    }

    // ── المعالجات ─────────────────────────────────────────────────────────────

    /// <summary>
    /// «تعديل»: يفتح شاشة الدليل من DI (RULE-N02) عبر البيت الواحد لفتح النماذج (RULE-N132)،
    /// ثم تُغلق البطاقة لأنها قراءة فقط ولن تعرض التعديل الحادث.
    /// </summary>
    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (ctrlSupplierCard1.SupplierId is null) return;

        if (_serviceProvider is null)
        {
            clsDialogs.Warning("تعذر فتح دليل الموردين: الشاشة غير مهيأة.");
            return;
        }

        try
        {
            // RULE-N133: تُفحص النافذة المفتوحة **قبل** إنشاء نسخة جديدة — فلا تتسرّب نسخة حديثة.
            var existing = Application.OpenForms.OfType<frmCRUDCSupplierMaster>().FirstOrDefault();
            if (existing is { IsDisposed: false })
            {
                existing.Activate();
                existing.BringToFront();
                Close();
                return;
            }

            var master = _serviceProvider.GetRequiredService<frmCRUDCSupplierMaster>();
            clsGlobal._OpenForm(master);
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح دليل الموردين من بطاقة المورد");
            clsDialogs.Error("تعذر فتح دليل الموردين. يرجى إعادة المحاولة.");
        }
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
