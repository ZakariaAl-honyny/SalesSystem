using Serilog;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Services;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Models;
using SalesSystem.Desktop.Screens.CashDocuments.Forms;
using SalesSystem.Desktop.Screens.CustomerReceipts.Forms;

using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Screens.Users.Forms;
using SalesSystem.Desktop.Screens.Units.Forms;
using SalesSystem.Desktop.Screens.Sales.Forms;
using SalesSystem.Desktop.Screens.POS.Forms;
using SalesSystem.Desktop.Screens.Products.Forms;
using SalesSystem.Desktop.Screens.Purchases.Forms;
using SalesSystem.Desktop.Screens.Returns.Forms;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Screens.Categories.Forms;
using SalesSystem.Desktop.Screens.Payments.Forms;
using SalesSystem.Desktop.Screens.Expenses.Forms;
using SalesSystem.Desktop.Screens.CashBoxes.Forms;
using SalesSystem.Desktop.Screens.Inventory.Forms;
using SalesSystem.Desktop.Screens.Warehouses.Forms;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.Desktop.Screens.Reports.Forms;
using SalesSystem.Desktop.Screens.Settings.Forms;
using SalesSystem.Desktop.Screens.Dashboard.Forms;
using System.Diagnostics;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Configuration;
 
namespace SalesSystem.Desktop.Screens;

public partial class frmMain : Form
{
    private readonly ISessionService _sessionService;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>لاحقة عنوان النافذة في وضع التجربة (§2.16) — تُضاف **مرة واحدة** لا بالتراكم.</summary>
    private const string MockModeTitleSuffix = "  — وضع التجربة (Mock)";

    /// <summary>عنوان النافذة الأصلي كما في المصمّم — تُبنى منه لاحقة الوضع بلا تكرار.</summary>
    private string _baseWindowTitle = string.Empty;

    public frmMain(ISessionService sessionService, IServiceProvider serviceProvider)
    {
        _sessionService = sessionService;
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // هيكل MDI للتنقّل بلا حقول إدخال — لا توصيل لوحة مفاتيح (RULE-N40 يستثني الشاشات الهيكلية)

        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;

        ApplyUiTheme();   // RULE-N50 — آخر خطوة في تهيئة المظهر
    }

    // ── المظهر (RULE-N50/N53/N54) ─────────────────────────────────────────────

    /// <summary>
    /// مظهر الهيكل: شريط القوائم من لوحة الثيم الأخضر (لا قيم لونية جديدة هنا)،
    /// وتنتهي الدالة بـ <see cref="GreenThemeHelper.Apply(Form)"/> كآخر سطر (RULE-N50).
    /// <para>
    /// <c>frmMain</c> حاوية MDI للتنقّل لا شاشة بيانات: أسطح المحتوى (منطقة MDI)
    /// تُترك كما ضبطها المصمّم (RULE-N139/RULE-N140) ولا تُعاد تلوينها.
    /// </para>
    /// </summary>
    private void ApplyUiTheme()
    {
        msMainMenu.BackColor = GreenThemeHelper.BarBackground;   // RULE-N54
        msMainMenu.ForeColor = GreenThemeHelper.TextStrong;      // RULE-N53

        // لون نص النموذج = نفس قيمة المصمّم (Color.FromArgb(33,37,41)) من اللوحة الحيّة (RULE-N140)
        ForeColor = ThemePalette.Get(ThemePalette.GridCellTextColor);

        GreenThemeHelper.Apply(this);                            // ← الأخير دائماً (RULE-N50)
    }

    /// <summary>
    /// عنوان النافذة = العنوان المصمَّم + لاحقة الوضع إن كان التطبيق على البيانات الوهمية.
    /// <see cref="AppSettings.Current"/> هو البيت الوحيد لاكتشاف الوضع (§2.16 / RULE-N168)،
    /// والكتابة هنا **إحلال** لا إضافة، فلا تتكرر اللاحقة مع كل تحميل.
    /// </summary>
    private void ApplyWindowTitle()
    {
        if (_baseWindowTitle.Length == 0)
            _baseWindowTitle = Text;

        Text = AppSettings.Current.UseMockData
            ? _baseWindowTitle + MockModeTitleSuffix
            : _baseWindowTitle;
    }

    private void frmMain_Load(object sender, EventArgs e)
    {
        if (!_sessionService.IsAuthenticated)
        {
            Application.Exit();
            return;
        }

        // Store reference for clsGlobal._OpenForm()
        clsGlobal.frmMdiMain = this;

        // لون منطقة MDI = خلفية النموذج المصمَّمة (RULE-N139/RULE-N140: التشغيل = المصمّم)
        var MdiContainerPage = this.Controls.OfType<MdiClient>().FirstOrDefault();
        if (MdiContainerPage != null)
            MdiContainerPage.BackColor = GreenThemeHelper.FormBackground;

        // لاحقة وضع التجربة (§2.16) — إحلال لا تراكم
        ApplyWindowTitle();
    }

    // ── فتح الشاشات (RULE-N02 / RULE-N132 / RULE-N133) ────────────────────────

    /// <summary>
    /// يفتح الشاشة المطلوبة من حاوية DI حصراً — ممنوع إنشاء النماذج يدوياً (RULE-N02).
    /// يفحص النوافذ المفتوحة **قبل** إنشاء النسخة فلا تُنشأ نسخة مهملة (RULE-N133)،
    /// ثم يفوّض الفتح إلى النمط المعتمد <see cref="clsGlobal._OpenForm"/> (RULE-N132).
    /// </summary>
    private void OpenScreen<T>() where T : Form
    {
        string screenName = typeof(T).Name;

        foreach (Form openForm in Application.OpenForms)
        {
            // m1 — النوع الفعلي لا مجرد الاسم: يمنع إنشاء نسخة Transient مكرّرة قبل الفحص (RULE-N133).
            if (openForm is not T)
                continue;

            // النافذة مفتوحة: إعادة تنشيطها بدل تكرارها
            openForm.WindowState = FormWindowState.Normal;
            openForm.Activate();
            return;
        }

        try
        {
            var screen = _serviceProvider.GetRequiredService<T>();
            if (clsGlobal._OpenForm(screen) is null)
            {
                screen.Dispose();
                clsDialogs.Error("تعذر فتح الشاشة المطلوبة. يرجى المحاولة مرة أخرى.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح الشاشة {Screen}", screenName);
            clsDialogs.Error("تعذر فتح الشاشة المطلوبة. يرجى المحاولة مرة أخرى.");
        }
    }

    /// <summary>
    /// يفتح شاشة المستند الموحّدة <c>frmAddUpdateSalesInvoice</c> بالوضع المطلوب (بيع/مرتجع) — TASK-017.
    /// تُعاد تنشيط النسخة المفتوحة وتُبدأ منها وثيقة جديدة بدل فتح نافذة ثانية (RULE-N133).
    /// بدء المستند على نسخة مفتوحة يمرّ بـ<c>TryStartNewDocument</c> فلا يُفقد مستند محمَّل أو سطور
    /// غير محفوظة بلا تأكيد عربي — والرفض يُبقي النافذة كما هي.
    /// </summary>
    private void OpenSalesDocument(SalesDocumentMode mode)
        => OpenDocument<frmAddUpdateSalesInvoice, SalesDocumentMode>(
            mode,
            static (form, m) => form.TryStartNewDocument(m),
            static (form, m) => form.StartNewDocument(m));

    /// <summary>
    /// مسار واحد لفتح شاشتَي المستند (البيع والشراء) — تُعاد تنشيط النسخة المفتوحة
    /// وتُبدأ منها وثيقة جديدة بعد تأكيد (RULE-N133)، وإن فشل الفتح يُتخلّص من النموذج برسالة عربية.
    /// </summary>
    private void OpenDocument<TForm, TMode>(
        TMode mode,
        Func<TForm, TMode, bool> tryStartNew,
        Action<TForm, TMode> startNew)
        where TForm : Form
    {
        try
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is not TForm existing)
                    continue;

                if (!tryStartNew(existing, mode))
                {
                    // المستخدم رفض بدء مستند جديد: تبقى النافذة كما هي بلا فقدان غير المحفوظ.
                    ActivateDocumentWindow(existing);
                    return;
                }

                ActivateDocumentWindow(existing);
                return;
            }

            var editor = _serviceProvider.GetRequiredService<TForm>();
            startNew(editor, mode);
            if (clsGlobal._OpenForm(editor) is null)
            {
                editor.Dispose();
                clsDialogs.Error("تعذر فتح الشاشة المطلوبة. يرجى المحاولة مرة أخرى.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح شاشة المستند {Mode}", mode);
            clsDialogs.Error("تعذر فتح الشاشة المطلوبة. يرجى المحاولة مرة أخرى.");
        }
    }

    /// <summary>إعادة النافذة المفتوحة إلى المقدمة بحالة طبيعية — مطابق لسلوك <see cref="clsGlobal"/>.</summary>
    private static void ActivateDocumentWindow(Form window)
    {
        window.WindowState = FormWindowState.Normal;
        window.Activate();
        window.BringToFront();
    }

    // ── لوحة التحكم (Dashboard) ───────────────────────────────────────────────

    private void msbtnDashboard_Click(object sender, EventArgs e)
        => OpenScreen<frmDashboard>();

    // ── المنتجات (Products) ───────────────────────────────────────────────────

    private void msbtnManageProducts_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDCProductMaster>();

    private void msbtnImportProducts_Click(object sender, EventArgs e)
        => OpenScreen<frmImportProductsExcel>();

    private void msbtnManageCategories_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDCategoryMaster>();

    private void msbtnManageUnits_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDUnitMaster>();

    // ── العملاء والموردون ────────────────────────────────────────────────────

    private void msbtnManageCustomers_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDCustomerMaster>();

    private void msbtnManageSuppliers_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDCSupplierMaster>();

    // ── المخزون (Warehouse / Inventory) ─────────────────────────────────────

    private void msbtnManageWarehouses_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDWarehouseMaster>();

    private void msbtnInventoryTransactions_Click(object sender, EventArgs e)
        => OpenScreen<frmListInventoryTransactions>();

    private void msbtnInventoryBatches_Click(object sender, EventArgs e)
        => OpenScreen<frmListInventoryBatches>();

    private void msbtnInventoryAdjustments_Click(object sender, EventArgs e)
        => OpenScreen<frmListInventoryAdjustments>();

    private void msbtnOpeningStock_Click(object sender, EventArgs e)
        => OpenScreen<frmOpeningStock>();

    private void msbtnOpeningStockImportExcel_Click(object sender, EventArgs e)
        => OpenScreen<frmImportOpeningStockExcel>();

    /// <summary>عرض توزيع الدفعات (FIFO / FEFO).</summary>
    private void msbtnInventoryFifo_Click(object sender, EventArgs e)
        => OpenScreen<frmInventoryFifo>();

    /// <summary>طباعة باركود الأصناف.</summary>
    private void msbtnInventoryBarcode_Click(object sender, EventArgs e)
        => OpenScreen<frmInventoryBarcode>();

    // ── المشتريات (Purchases) ────────────────────────────────────────────────

    private void msbtnManagePurchases_Click(object sender, EventArgs e)
        => OpenScreen<frmListPurchases>();

    private void msbtnPurchaseInvoice_Click(object sender, EventArgs e)
        => OpenPurchaseDocument(PurchaseDocumentMode.Purchase);

    private void msbtnPurchaseReturn_Click(object sender, EventArgs e)
        => OpenPurchaseDocument(PurchaseDocumentMode.PurchaseReturn);

    /// <summary>
    /// يفتح شاشة مستند الشراء الموحّدة <c>frmAddUpdatePurchaseInvoice</c> بالوضع المطلوب — TASK-018.
    /// تُعاد تنشيط النسخة المفتوحة وتُبدأ منها وثيقة جديدة بعد تأكيد (RULE-N133) بدل فتح نافذة ثانية.
    /// </summary>
    private void OpenPurchaseDocument(PurchaseDocumentMode mode)
        => OpenDocument<frmAddUpdatePurchaseInvoice, PurchaseDocumentMode>(
            mode,
            static (form, m) => form.TryStartNewDocument(m),
            static (form, m) => form.StartNewDocument(m));

    // ── المبيعات (Sales) ─────────────────────────────────────────────────────

    private void msbtnManageSales_Click(object sender, EventArgs e)
        => OpenScreen<frmListSales>();

    private void msbtnSalesInvoice_Click(object sender, EventArgs e)
        => OpenSalesDocument(SalesDocumentMode.Sale);

    private void msbtnSalesReturn_Click(object sender, EventArgs e)
        => OpenSalesDocument(SalesDocumentMode.SaleReturn);

    private void msbtnReturnsList_Click(object sender, EventArgs e)
        => OpenScreen<frmListReturns>();

    // ── المبيعات — نقطة البيع وأدوات الفاتورة (جديد) ────────────────

    private void msbtnPOS_Click(object sender, EventArgs e)
        => OpenScreen<frmPOS>();

    // ── الخزينة (Treasury) ───────────────────────────────────────────────────

    private void msbtnCashBoxes_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDCashBoxMaster>();

    private void msbtnCashBoxTransactions_Click(object sender, EventArgs e)
        => OpenScreen<frmCashBoxTransactions>();

    private void msbtnExpenses_Click(object sender, EventArgs e)
        => OpenCashDocuments(CashDocumentKind.Expense);

    /// <summary>
    /// يفتح الشاشة العامة للسندات النقدية <c>frmCashDocumentsMaster</c> بالتركيبة المطلوبة — <c>TASK-084</c>.
    /// نفس النمط المُشهَد لشاشات المستند الموحّدة (RULE-N133): تُعاد تنشيط النسخة المفتوحة وتُبدأ منها
    /// التركيبة المطلوبة بعد تأكيد عند وجود بيانات غير محفوظة — وإن رفض المستخدم تبقى النافذة كما هي.
    /// <para>
    /// <b>حماية الوضع الحقيقي (RULE-N168):</b> عقد الشاشة العامة مسجَّل في فرع المحاكاة وحده (Stage A)،
    /// فإن لم يكن مسجّلاً في الحاوية تُفتح الشاشة القديمة المناسبة للتركيبة بدل تعطّل الفتح.
    /// </para>
    /// </summary>
    private void OpenCashDocuments(CashDocumentKind kind)
    {
        if (_serviceProvider.GetService<ICashDocumentsDesktopService>() is null)
        {
            OpenLegacyCashDocumentScreen(kind);
            return;
        }

        OpenDocument<frmCashDocumentsMaster, CashDocumentKind>(
            kind,
            static (form, k) => form.TryStartNewDocument(k),
            static (form, k) => form.StartNewDocument(k));
    }

    /// <summary>الشاشات القديمة القائمة — تُفتح حين لا يتوفر عقد الشاشة العامة (الوضع الحقيقي · Stage A).</summary>
    private void OpenLegacyCashDocumentScreen(CashDocumentKind kind)
    {
        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
            case CashDocumentKind.CustomerReceiptReversal:
                OpenScreen<frmCRUDCustomerReceiptsMaster>();
                break;

            case CashDocumentKind.SupplierPayment:
            case CashDocumentKind.SupplierPaymentReversal:
                OpenScreen<frmCRUDSupplierPaymentsMaster>();
                break;

            case CashDocumentKind.Expense:
                OpenScreen<frmCRUDCExpensesMaster>();
                break;

            default:
                OpenScreen<frmCRUDCExpensesMaster>();
                break;
        }
    }

    private void msbtnCustomerReceipts_Click(object sender, EventArgs e)
        => OpenCashDocuments(CashDocumentKind.CustomerReceipt);

    private void msbtnSupplierPayments_Click(object sender, EventArgs e)
        => OpenCashDocuments(CashDocumentKind.SupplierPayment);

    // ── بيانات (Data / Users) ────────────────────────────────────────────────

    private void msbtnManageUsers_Click(object sender, EventArgs e)
        => OpenScreen<frmCRUDUserMaster>();

    // ── تقارير (Reports) ─────────────────────────────────────────────────────
    // RULE-N70/N71/N72: تقرير واحد = شاشة واحدة، كل تقرير يُفتح من عنصره في تصنيفه.

    // تقارير المبيعات
    private void msReportSalesReport_Click(object sender, EventArgs e)
        => OpenScreen<frmSalesReport>();

    private void msReportDailySales_Click(object sender, EventArgs e)
        => OpenScreen<frmDailySalesReport>();

    private void msReportSalesByCustomer_Click(object sender, EventArgs e)
        => OpenScreen<frmSalesByCustomerReport>();

    private void msReportSalesByProduct_Click(object sender, EventArgs e)
        => OpenScreen<frmSalesByProductReport>();

    private void msReportSalesByCategory_Click(object sender, EventArgs e)
        => OpenScreen<frmSalesByCategoryReport>();

    private void msReportProfitByCustomer_Click(object sender, EventArgs e)
        => OpenScreen<frmProfitByCustomerReport>();

    private void msReportProductProfitability_Click(object sender, EventArgs e)
        => OpenScreen<frmProductProfitabilityReport>();

    private void msReportReturns_Click(object sender, EventArgs e)
        => OpenScreen<frmReturnsReport>();

    // تقارير المشتريات
    private void msReportPurchasesReport_Click(object sender, EventArgs e)
        => OpenScreen<frmPurchasesReport>();

    private void msReportPurchasesBySupplier_Click(object sender, EventArgs e)
        => OpenScreen<frmPurchasesBySupplierReport>();

    private void msReportPurchasesByProduct_Click(object sender, EventArgs e)
        => OpenScreen<frmPurchasesByProductReport>();

    // تقارير المخزون
    private void msReportInventoryReport_Click(object sender, EventArgs e)
        => OpenScreen<frmInventoryReport>();

    private void msReportStockBalance_Click(object sender, EventArgs e)
        => OpenScreen<frmStockBalanceReport>();

    private void msReportWarehouseMovement_Click(object sender, EventArgs e)
        => OpenScreen<frmWarehouseMovementReport>();

    private void msReportDetailedStockLedger_Click(object sender, EventArgs e)
        => OpenScreen<frmDetailedStockLedgerReport>();

    private void msReportProductMovement_Click(object sender, EventArgs e)
        => OpenScreen<frmProductMovementReport>();

    private void msReportLowStock_Click(object sender, EventArgs e)
        => OpenScreen<frmLowStockReport>();

    private void msReportExpiredProducts_Click(object sender, EventArgs e)
        => OpenScreen<frmExpiredProductsReport>();

    // التقارير المالية
    private void msReportIncomeStatement_Click(object sender, EventArgs e)
        => OpenScreen<frmIncomeStatementReport>();

    private void msReportCashFlow_Click(object sender, EventArgs e)
        => OpenScreen<frmCashFlowReport>();

    private void msReportAccountStatement_Click(object sender, EventArgs e)
        => OpenScreen<frmAccountStatementReport>();

    // تقارير العملاء والموردين
    private void msReportCustomerBalance_Click(object sender, EventArgs e)
        => OpenScreen<frmCustomerBalanceReport>();

    private void msReportSupplierBalance_Click(object sender, EventArgs e)
        => OpenScreen<frmSupplierBalanceReport>();

    private void msReportAging_Click(object sender, EventArgs e)
        => OpenScreen<frmAgingReport>();

    private void msReportCustomerStatement_Click(object sender, EventArgs e)
        => OpenScreen<frmCustomerStatement>();

    // تقارير الصندوق
    private void msReportCashBoxSummary_Click(object sender, EventArgs e)
        => OpenScreen<frmCashBoxSummaryReport>();

    private void msReportDailyClosure_Click(object sender, EventArgs e)
        => OpenScreen<frmDailyClosureReport>();

    // ── أدوات (Tools) ────────────────────────────────────────────────────────

    private void msbtnCalculator_Click(object sender, EventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح آلة حاسبة ويندوز");
            clsDialogs.Error("تعذر فتح آلة حاسبة ويندوز. يرجى المحاولة مرة أخرى.");
        }
    }

    // ── الإعدادات (Settings) ──────────────────────────────────────────────────

    /// <summary>
    /// يفتح شاشة «ألوان النظام» من الحاوية (RULE-N02) عبر النمط المعتمد
    /// <see cref="OpenScreen{T}"/> — الشاشة تُعدّل <see cref="ThemePalette"/> ثم
    /// تُعيد تلوين كل النماذج المفتوحة بلا إغلاق أي منها.
    /// </summary>
    private void msbtnSystemColors_Click(object sender, EventArgs e)
        => OpenScreen<frmChangeSystemColorsSettings>();

    /// <summary>
    /// يفتح شاشة «إعدادات التنسيق» من الحاوية (RULE-N02) عبر النمط المعتمد
    /// <see cref="OpenScreen{T}"/> — الشاشة تُعدّل تنسيق الأرقام والتواريخ والمبالغ.
    /// </summary>
    private void msbtnFormatSettings_Click(object sender, EventArgs e)
        => OpenScreen<frmFormatingSetting>();

    private void msbtnBackup_Click(object sender, EventArgs e)
        => OpenScreen<frmBackup>();

    // ── إعدادات الحساب (Logout) ──────────────────────────────────────────────

    private void msbtnLogout_Click(object sender, EventArgs e)
    {
        try
        {
            SessionManager.Clear();
            _sessionService.SignOut();
            Application.Restart();
        }
        catch (Exception ex)
        {
            // إعادة التشغيل قد تُرفض من المضيف — لا نُبقي شاشة رئيسية بجلسة مسجَّلة الخروج
            Log.Error(ex, "تعذر إعادة تشغيل التطبيق بعد تسجيل الخروج");
            Application.Exit();
        }
    }

    // ── إعدادات الحساب (Account) ─────────────────────────────────────────────

    private void msbtnChangePassword_Click(object sender, EventArgs e)
    {
        try
        {
            using var frm = _serviceProvider.GetRequiredService<frmPasswordChange>();
            frm.ShowDialog(this);
        }
        catch (Exception ex)
        {
            // نفس نمط OpenScreen: لا يُترك الاستثناء للمعالج العام برسالة «خطأ غير متوقع»
            Log.Error(ex, "تعذر فتح شاشة تغيير كلمة المرور");
            clsDialogs.Error("تعذر فتح شاشة تغيير كلمة المرور. يرجى المحاولة مرة أخرى.");
        }
    }
}
