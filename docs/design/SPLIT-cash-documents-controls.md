# SPLIT-cash-documents-controls — تقسيم شاشة السندات النقدية العامة إلى `ctrl*` (فصل المسؤوليات)

| الحقل | القيمة |
|---|---|
| **العنوان** | تقسيم `frmCashDocumentsMaster` إلى UserControls (`ICashDocumentEditor` + 4 عناصر تحرير) — الشاشة تصير Shell خفيفاً والتبديل بالـradio إظهار/إخفاء |
| **التاريخ** | 2026-12-28 |
| **الحالة** | **مسودة تصميم تقني — المرحلة 0 (وثيقة فقط).** لا كود ولا مصمّمات ولا بناء ولا اختبار آلي ولا `git` — بانتظار اعتماد المالك ثم تنفيذ المرحلة 1 (Pilot T5) |
| **المؤلف** | `EMP-003` — مصمم تجربة/واجهة المستخدم — نطاق الكتابة: `docs/design/**` فقط |
| **المرجع** | قرار المالك 2026-12-28 (تقسيم الشاشة العامة إلى `ctrl*` — `TASK‑089`) · التصميم البصري المعتمد: `docs/design/SCREEN-cash-documents-master.md` (لا يُعدَّل — يُقرأ للمرجعية فقط) · المتطلبات: `docs/product/REQ-cash-documents-master.md` (R‑12 · R‑15…R‑20 — للعلم فقط) · `docs/design/SCREEN-LAYOUT-LAW.md` (`RULE‑N255`) · `AGENTS.md` (§2.18 · §2.19 · §2.21 · §2.22 · §2.30 · §2.36 · §2.38 · §2.40 · §2.44 · §2.56) |
| **الملفات المقيسة** | `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Forms/frmCashDocumentsMaster.cs` (**3,262 سطراً** — آخر سطر مقيس 3261) · `frmCashDocumentsMaster.Designer.cs` (عناصره مقيسة: إعلان 23–142 · parenting 172–1795) · `Screens/CashDocuments/` **لا يحوي اليوم إلا `Forms/`** (مقيس — لا مجلد `Controls/`) · النمط المرجعي للمكوّن: `Screens/Suppliers/Controls/ctrlSupplierCardWithFilter.cs` (`Attach(IServiceProvider)` السطر 108) |
| **حدود القياس** | كل أرقام الأسطر والأعداد في هذه الوثيقة **مقيسة بـ`grep`/`read`** على الملفات أعلاه. ما لم يُقس يوصَف صراحةً «لم يُقَس». عدد الاختبارات الآلية (≥173) **من البريف ولم يُعَدّ هنا**. |

> **العلاقة بـ`SCREEN-cash-documents-master.md`:** هذا التقسيم **لا يغيّر الشكل البصري ولا السلوك 1:1** — هو إعادة تنظيم بنيوي (Separation of Concerns) للشيفرة داخل الواجهة. المرجع البصري والسلوكي الوحيد يبقى `SCREEN-cash-documents-master.md`. أي تناقض بينه وبين هذه الوثيقة في **الشكل/السلوك** ⇒ **يُغلَب التصميم البصري**؛ وهذه الوثيقة تحكم **التقسيم والعقد والملفات**.

---

## 1. الهدف والمبادئ

### 1.1 الهدف

فكّ شاشة واحدة ضخمة (**3,262 سطراً** في `.cs` ومصمّم يحوي كل العناصر معاً — مقيس) تحمل **5 تركيبات (T1…T5)** و6 حالات تشابكت داخل ملف واحد (`_kind` × `_mode` × `_expenseEditLocked` × `IsLinkKind` × `IsReversal`…) إلى:

- **Shell خفيف:** يملك الاختيار (radio) + شريط الأوامر + الشبكة + الملخص + التصفية + `lblMode` + آلة الحالة.
- **4 عناصر تحرير (`ctrl*`):** كل عنصر يملك حقول تركيبته فقط في مصمّمه هو، وقوائمه، وتحقيقه، والبيان التلقائي، و`BuildSaveRequest`.

### 1.2 المبادئ الحاكمة

| # | المبدأ | الأثر العملي المقيس/المتوقّع |
|---|---|---|
| م‑1 | **فصل المسؤوليات:** العنصر يملك «حقول تركيبته + تحققها + طلب حفظها»؛ الشل يملك «الاختيار + القائمة + دورة الحفظ/الترحيل/الإلغاء + الوضع» | لا يعرف الشل حقول أي تركيب، ولا يعرف العنصر الشبكة ولا التصفية ولا الخدمة الطرفية |
| م‑2 | **إظهار/إخفاء بدل إعادة التموضع:** لا نقل `Location/Size` وقت التشغيل | `_ApplyFieldsLayout` (1028–1101) وثوابت المواضع (178–186 · 235–258) **تتحلل**: كل عنصر يعلن مواضعه الحرفية في `*.Designer.cs` الخاص به (المصمّم = التشغيل — `RULE‑N134`/`N140`) |
| م‑3 | **لا تغيير سلوك 1:1:** نفس النصوص ونفس الرسائل ونفس الأزرار ونفس حالات التفعيل | جدول «التحصيل» (§8) يذكر لكل دالة مقيسة **مصيرها** (تبقى في الشل / تنتقل / تتحلل) |
| م‑4 | **المكان الواحد (`RULE‑N169`…`N172`):** المشتركات تبقى في بيوتها | `AutoNotesHelper` · `DocumentNumberHelper` · `NumericInputHelper` · `DefaultSelectionHelper` · `DocumentTextHelper` · `KeyboardHelper` · `GreenThemeHelper` · `LiveTafqeetHelper` · `RequiredFieldHelper` — **لا نسخة ثانية داخل أي `ctrl*`** |
| م‑5 | **المكوّن ليس `Form`:** `UserControl` باسم `ctrl*` ومُسجَّل في DI (`RULE‑N67`) | `services.AddTransient<ctrlExpenseEditor>();` … إلخ — ولا `new ctrl*()` (`RULE‑N02`/`N03`) |
| م‑6 | **Pilot-first (`RULE‑N184`):** شاشة/عنصر واحد أولاً | المرحلة 1 = `ctrlExpenseEditor` (T5) وحده — بلا لمس T1–T4، ثم شهادة المالك، ثم الباقي |

---

## 2. المعمار

### 2.1 الشكل العام

```text
frmCashDocumentsMaster (Shell — Form)
├─ lblMode                        ← يبقى في الشل (RULE-N44)
├─ pnlDocType                     ← يبقى في الشل: pnlParty(3) · pnlOperation(2) · pnlLinkMode(2) · lblNoPartyHint
├─ pnlFields  [Dock=Top = حاوية المحرر] ← تحوي العنصر المفعّل وحده (Dock=Fill) والباقي Visible=false
│     ├─ ctrlCustomerReceiptEditor  (T1)  ┐
│     ├─ ctrlSupplierPaymentEditor  (T2)  │ كلها مُعلنة ومُنشأة عبر DI
│     ├─ ctrlReversalEditor ×2      (T3·T4)│ وتُبدَّل Visible فقط
│     └─ ctrlExpenseEditor          (T5)  ┘
├─ gbToolbar / flpToolbar         ← يبقى في الشل: New · Save · Edit · Post · Cancel · Refresh · Close
├─ pnlFilters / gbFilter          ← يبقى في الشل
├─ pnlGrid / dgvMain              ← يبقى في الشل (+ cmsRows)
└─ pnlSummary / lblSummary        ← يبقى في الشل
```

**قياس مرجعي مُثبِت لصلاحية الحاوية:** `pnlFields` مُعلن في المصمّم `Dock = Top` · `Location = (0, 94)` · `Size = 1495 × 310` (`Designer.cs:868-872`)؛ وارتفاعه يُضبط وقت التشغيل في `_ApplyKindLayout` (`cs:975-982`: T1=310 · T2=350 · T3/T4=468 · T5=310). ترتيب الإرساء الفعلي من أعلى لأسفل (بترتيب `pnlContent.Controls.Add` المُعلن — ويُرسي WinForms من آخر المجموعة إلى أولها — `Designer.cs:185-191`): `lblMode` → `pnlDocType` → `pnlFields` → `gbToolbar` → `pnlFilters` → `pnlGrid` (Fill) → `pnlSummary` (Bottom). **لا تُعاد هيكلة هذا الترتيب في التقسيم** (نفس الهيكل `MASTER` — `RULE‑N79`).

> **قرار مقترح (يُثبَّت في المرحلة 1):** الحاوية المضيفة تبقى **`pnlFields` نفسها** (لا إنشاء `pnlEditorHost` جديد في المرحلة 1) — في مرحلة الـPilot تُخفى `gbDocument`/`gbOriginalDocument` عند تفعيل T5 فقط ويُضاف `ctrlExpenseEditor` كابناً `Dock = Fill`. في المرحلة 3 (التنظيف) يبقى في `pnlFields` **العناصر الأربعة فقط** بلا حاويات وسيطة.

### 2.2 ما يبقى في الـShell (قائمة مغلقة)

| المجموعة | عناصر مُعلنة في مصمّم الشل (أسماء مقيسة) | مسؤولية الشل |
|---|---|---|
| الهيكل | `tlpRoot` · `pnlContent` · `lblMode` | الإطار والتوسيط (`§2.49`) · شريط الوضع (`_UpdateModeHeader` 2381–2427) |
| الاختيار | `pnlDocType` · `pnlParty` (`rbPartyCustomer` · `rbPartySupplier` · `rbPartyCashBox`) · `pnlOperation` (`rbOpReceipt` · `rbOpPayment`) · `pnlLinkMode` (`rbLinkInvoice` · `rbLinkOpen`) · `lblNoPartyHint` | قراءة النوع (`_ReadKindFromRadios` 780–792) · التبديل والحراسة (`rbKind_CheckedChanged` 794–838 · `_SwitchKind` 855–864 · `_SwitchToPaymentOperation` 841–852) · `_SyncRadios` (746) |
| حاوية المحرر | `pnlFields` | إظهار العنصر المفعّل وإخفاء البقية · ضبط الارتفاع من `editor.PreferredHeight` |
| أوامر الشاشة | `gbToolbar`/`flpToolbar`: `btnNew` · `btnSave` · `btnEdit` · `btnPost` · `btnCancelDocument` · `btnRefresh` · `btnClose` | نقر الأزرار و آلة الحالة (`_ApplyModeState` 2275–2321 · `_SetEditorEnabled` تتحلل إلى `editor.SetEditable`) |
| التصفية | `pnlFilters`/`gbFilter`: `txtFilterValue` · `cbStatus` · `dtpFrom` · `dtpTo` · `btnRangeToday` · `btnRangeMonth` · `btnRange30` · `chkOnlyCancelled` · `btnClearFilters` · `btnToggleFilters` | كل دوال التصفية (1105–1253) و`FilterPanelHelper.Attach` (333) — **بلا تغيير** |
| الشبكة | `pnlGrid` · `dgvMain` (أعمدة `colId` … `colNotes`) · `lblEmptyState` · `cmsRows` (`cmsEdit` · `cmsPost` · `cmsReverse` · `cmsCancelDocument` · `cmsRefresh`) | `_PopulateGrid` (1277) · `_UpdateSummary` (1314) · `_ApplyColumnsOrder` (991) · نصوص التصفية/الفراغ حسب النوع (941–967) · `_SelectGridRow`/`_RestoreLoadedSelection` · `_ApplyPendingSelection*` |
| الملخص | `pnlSummary` · `lblSummary` | `_UpdateSummary` (1314) |
| نقاط الدخول | — | `StartNewDocument(CashDocumentKind)` (342) · `TryStartNewDocument` (361) · `SelectDocument(int)` (376) — **تُحفظ بتوقيعاتها كما هي** (يستدعيها `frmMain` وشاشات أخرى) |
| حالت الشل | `_kind` (61) · `_mode` (160) · `_editId` (89) · `_loadedStatus` (92) · `_isSaving` (139) · `_dataLoaded` (145) · `_pendingSelectId` (148) · `_allDocuments`/`_filteredDocuments` | آلة الحالة الواحدة (`RULE‑N150`) + مصدر الحقيقة لدورة الحفظ/الترحيل/الإلغاء |

### 2.3 العقد `ICashDocumentEditor` + القاعدة `CashDocumentEditorBase`

**النمط الموثَّق للمكوّن المستقل (مقيس على `ctrlSupplierCardWithFilter`):** منشئ بلا معاملات للمصمّم (`public ctrlXxx() { InitializeComponent(); }`) + **`Attach(IServiceProvider)`** يُستدعى من الشل مرة واحدة قبل الاستخدام (`ctrlSupplierCardWithFilter.cs:108`). ولا يُحقن `IServiceProvider` في المُنشئ (`Program.cs` يُسجّل `AddTransient<ctrlXxx>()` بمنشئ فارغ — `RULE‑N67`).

```csharp
// المسار المقترح: Screens/CashDocuments/Controls/
// namespace: SalesSystem.Desktop.Screens.CashDocuments.Controls
public interface ICashDocumentEditor
{
    // الهوية والسطح
    CashDocumentKind Kind { get; }
    Control View { get; }                 // الـUserControl نفسه (للـDock والإظهار)
    int PreferredHeight { get; }          // 310 · 350 (T2) · 468 (T3/T4) · 310 (T5) — مقيسة (cs:975-982)

    // الإمكانيات (تقرأها الشل لإظهار/إخفاء أزرار gbToolbar — §2.6)
    bool SupportsPost { get; }
    bool SupportsCancel { get; }
    bool AllowsEdit { get; }
    bool SupportsLinkMode { get; }

    // الحقن والتهيئة
    void Attach(IServiceProvider serviceProvider);
    Task InitializeAsync(CancellationToken ct = default);   // القوائم المرجعية (صناديق · طرف ثالث · طرق الدفع) — مرة واحدة عند أول تفعيل

    // التحميل/الوضع
    Task LoadDocumentAsync(CashDocumentDto? document, CancellationToken ct = default); // null = وضع العرض/إعادة الضبط
    void ResetNew();                                        // وضع «إضافة» (تفريغ + افتراضيات + قفل «افتراضي»)
    Task LoadNextNumberAsync(CancellationToken ct = default); // رقم السند/المصروف التالي (نقل 2529–2538)
    void SetEditable(bool enabled);                         // _SetEditorEnabled تتحلل هنا (RULE-N154 للتعبئة)
    void SetLinkMode(bool invoiceMode);                     // T1/T2 فقط؛ لا-op لغيرها (تستدعيها الشل عند radioLink)
    bool IsEditLocked { get; }                              // T5: المحمَّل يبدأ للعرض حتى «تعديل»
    void BeginEdit();                                       // T5: فتح التحرير (زر btnEdit — 2546–2556)
    void FocusFirstField();                                 // T5=dtpDate · غيرها=btnPickParty (مقيس 2507–2515)

    // الحالة والحفظ
    bool IsDirty { get; }                                   // يستهلكها _HasUnsavedChanges في الشل (3215–3244)
    IReadOnlyList<(Control Field, string Message)> Validate(); // فارغة = صحيح؛ والعنصر يضبط errorProvider + clsInputFeedback بنفسه
    bool TryReadDocumentNumber(bool isNew, out int? enteredNo); // نقل _TryReadDocumentNumber (2727–2760)
    CashDocumentSaveRequest BuildSaveRequest(int? documentId);  // الـId مصدره الشل (_editId)
    string PartyDisplay { get; }                            // نص رسائل تأكيد T2 (اسم الطرف)

    // الأحداث
    event EventHandler? TotalsChanged;                      // عند تغيّر المبلغ/البيان/السقف
    event EventHandler? DirtyChanged;                       // عند تغيّر IsDirty
}
```

**قرار: أين نداءات الحفظ/الترحيل/الإلغاء؟** — **في الشل عبر العقد** (وليس داخل العنصر):

| النداء | البيت | السبب المقيس |
|---|---|---|
| `CreateAsync`/`UpdateAsync` + `clsDialogs.Confirm/Success/Error` + `EventBus.Publish(SupplierPaymentChangedMessage)` | **الشل** (نقل `btnSave_Click` 2619–2710 · `_SaveSuccessMessage` 2712–2724) | يملك `_isSaving` و`_editId` و`_loadedStatus`، ثم يعيد تحميل الشبكة ويحدّد السطر (`_ReloadAndSelectBrowsingAsync` 3058) |
| `PostAsync` + رسائل الترحيل (`btnPost_Click` 2927–2982) | **الشل** | يعتمد على `_editId`/`_loadedStatus` وحراسة `IsSupplierPayment` |
| `CancelAsync` + نصوص الإلغاء (`btnCancelDocument_Click` 2992+ · `_CancelPostedMessage` 2984–2990) | **الشل** | نفس الأسباب + تدخل في `dgvMain` و`cmsRows` |
| `GetAllAsync` + التصفية + الملخص | **الشل** | الشبكة كلها في الشل |
| `GetByIdAsync` (مستند محمَّل) | **الشل** (`_FillFormAsync` 1399–1411) ثم يسلّم `CashDocumentDto` للعنصر عبر `LoadDocumentAsync` | مصدر واحد للتحميل + `_SelectGridRow` |
| `GetNextNumberAsync` | **العنصر** (`LoadNextNumberAsync` — رقم المستند حقله) | حقل رقم المستند في العنصر |
| `GetReversalSourceAsync` · `GetReversalInvoicesAsync` · قراءة الفاتورة المرتبطة (`PurchaseService.GetByIdAsync` 1469 · `SalesInvoiceService.GetByIdAsync` 1490) | **العنصر** (T3/T4 · T1 · T2) | حقول الربط/الأصل داخل العنصر — تُحمَّل في `LoadDocumentAsync` كما اليوم (441–1578) |
| منتقيات الطرف والفاتورة والأصل: `frmCustomerSelection` · `frmSupplierSelection` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` | **العنصر** (يحلّها من `IServiceProvider` بعد `Attach` — `RULE‑N02`) | أزرار الاختيار حقول العنصر (`btnPickParty` 2559 · `_PickSalesInvoice` 2066 · `_PickPurchaseInvoice` 2050 · `btnPickOriginal` 1851) |
| قوائم مرجعية: الصناديق (`_BindCashBoxesAsync` 602) · الطرف الثالث (`_LoadLookupsAsync` 525–536) · طرق الدفع (`_BindPaymentMethods` 678) | **العنصر** (في `InitializeAsync`) | كلها حقول العنصر — والشل يستثني منها فقط `_LoadStatusOptions` (658) و`_SetDateRange` (728) (تصفية) |

**`CashDocumentEditorBase : UserControl, ICashDocumentEditor`** (في نفس مجلد `Controls/`):

| العضو | الوظيفة |
|---|---|
| `protected IServiceProvider ServiceProvider { get; private set; }` | يُضبط في `Attach(sp)` — وخصائص الخدمات المطبوعة النوع تُستهلك منه (`RULE‑N03`/`N04` — نمط `cs:53-57`) |
| `protected T? Resolve<T>()` أو خصائص مطبوعة | `CashDocumentsService` · `CashBoxService` · `SalesInvoiceService` · `PurchaseService` عند الحاجة فقط |
| `protected ErrorProvider ErrorProvider` · `protected ToolTip ToolTip` · `protected ToolTip LiveTip` | **مُعلنة في `*.Designer.cs` لكل عنصر** (`RULE‑N145`) — لا إنشاء وقت التشغيل |
| `protected void WireCommonKeyboard()` | يستدعي الدوال المقبولة لـ`Control` (§3 بند الن‑2) مرة واحدة في `Attach` مع حارس عدم الازدواج |
| `protected void ApplyUiTheme()` | `GreenThemeHelper.ApplyHeader(...)` إن وُجد + `GreenThemeHelper.Apply(this)` آخر سطر (`RULE‑N50`) — كما `ctrlDashboard` (`RULE‑N69`) |
| `protected void RefreshAutoNotes()` / `protected void SetNotesSilently(string)` | نسخة واحدة في القاعدة (نقل 2199–2211 · 2221–2225) — و`_BuildAutoNote` يبقى **افتراضياً مجرّداً** في كل عنصر (فرعاه/فرعه) مع استدعاء `AutoNotesHelper` |

### 2.4 العناصر الأربعة

| العنصر | النوع | التركيب | الحالة | ملاحظات رئيسية |
|---|---|---|---|---|
| `ctrlCustomerReceiptEditor` | `UserControl` | **T1** عميل + قبض (سند قبض عميل) | المرحلة 2‑أ | طرف (عميل) · مبلغ + سقف الفاتورة · صندوق + «افتراضي» · طريقة دفع · تاريخ · رقم السند · بيان + بيان تلقائي · صف الفاتورة المرتبطة + نوع الربط (المجموعة في الشل) · طرف ثالث |
| `ctrlSupplierPaymentEditor` | `UserControl` | **T2** مورد + صرف (سند صرف مورد) | المرحلة 2‑ب | طرف (مورد) · فاتورة شراء مرتبطة · صندوق · طريقة دفع · تاريخ · رقم السند (إلزامي) · بيان · طرف ثالث · **صفّ «الطرف الثالث» مستقل أسفل الصندوق** (`SupplierPaymentThirdPartyComboLocation` 183 · ارتفاع `gbDocument` 344 — 185) — يُنقل كما هو في مصمّم العنصر |
| `ctrlReversalEditor` | `UserControl` (نسختان من DI بـ`Kind`/اتجاه) | **T3** عميل + صرف · **T4** مورد + قبض | المرحلة 2‑ج | طرف (عميل/مورد) · `gbOriginalDocument` (المستند الأصلي + الملخص + العدد) · صف «الفاتورة (التخصيص)» (`RevInvoice*` 117–122) · طرف ثالث · قفل الصندوق/الأصل في التعديل (2353–2374) |
| `ctrlExpenseEditor` | `UserControl` | **T5** صندوق + صرف (مصروف) | **المرحلة 1 — الـPilot** | **بلا طرف** · تاريخ · صندوق + «افتراضي» · مبلغ + `lblAmountValue` · بيان إلزامي («البيان / ملاحظات:») · `txtExpenseNo` + `lblNetTotal`/`lblNetTotalValue` + `lblExpenseStatus`/`lblStatusValue` · طرف ثالث (أعلى اليسار — 180–181) · قفل تحميل حتى «تعديل» (`_expenseEditLocked` 109) |

**طريقة تمييز T3 عن T4 في `ctrlReversalEditor`:** يُحلّ من DI مرتان `GetRequiredService<ctrlReversalEditor>()`؛ ثم يُضبط الاتجاه قبل الاستخدام عبر `Attach(serviceProvider)` + `Initialize(kind)`? — **قرار مقترح:** يُضاف إلى `ICashDocumentEditor`/`CashDocumentEditorBase` عضو `void Configure(CashDocumentKind kind)` صالح لـ`ctrlReversalEditor` فقط (لا-op في العناصر الباقية لأن `Kind` ثابت فيها). بديل أبسط: خاصية `required CashDocumentKind Kind` تُضبط من الشل بعد الحل — لكن `Configure(kind)` أوضح ويمنع نسيان الضبط.

### 2.5 جدول «أي حقل/دلو/دالة ينتقل إلى أي control» (مقيس على Designer.cs:23-142 وparenting:172-1795)

**أ) الحقول — ملكية كل عنصر (نسخته المستقلة في `*.Designer.cs` الخاص به):**

| الحقل (الاسم كما هو) | T1 `ctrlCustomerReceiptEditor` | T2 `ctrlSupplierPaymentEditor` | T3/T4 `ctrlReversalEditor` | T5 `ctrlExpenseEditor` | الشل | ملاحظة القياس |
|---|---|---|---|---|---|---|
| `gbDocument` | ✔ | ✔ (H=344) | ✔ | ✔ | — | عنوانه يُنقل حرفياً لمصمّم كل عنصر (887–892) |
| `lblParty` · `lblPartyReq` · `tlpPartyPicker` (`txtPartyId` · `txtSelectedParty` · `btnPickParty`) | ✔ (عميل) | ✔ (مورد) | ✔ (عميل/مورد) | — | — | T5 بلا طرف (897–899) |
| `cmbThirdParty` | ✔ | ✔ | ✔ | ✔ | — | مواضع مختلفة لكل عنصر (178–183 · 1045–1046 · 1069–1072) |
| `lblAmount` · `lblAmountReq` · `numAmount` · `lblAmountValue` | ✔ («المبلغ:») | ✔ | ✔ («مبلغ العكس:» — 894) | ✔ (بلا `lblAmountValue` — 920) | — | `numAmount` يُكرَّر في مصمّم كل عنصر (صورته المستقلة) |
| `lblCashBox` · `lblCashBoxReq` · `cmbCashBox` · `chkDefaultCashBox` | ✔ | ✔ | ✔ | ✔ | — | مواضع T5/غيرها مثبتة حرفياً (248–258 · 238–245) |
| `lblPaymentMethod` · `cmbPaymentMethod` | ✔ | ✔ | ✔ | — | — | مخفيان في T5 (908–909) |
| `lblDate` · `dtpDate` | ✔ | ✔ | ✔ | ✔ | — | T5 مواضع خاصة (248–250) |
| `lblDocumentNo` · `txtDocumentNo` | ✔ | ✔ | ✔ | — | — | مخفيان في T5 (910–911) |
| `lblExpenseNo` · `txtExpenseNo` | — | — | — | ✔ | — | T5 فقط (914–915) |
| `lblNetTotal` · `lblNetTotalValue` · `lblExpenseStatus` · `lblStatusValue` | — | — | — | ✔ | — | T5 فقط (914–919) |
| `lblNotes` · `lblNotesReq` · `txtNotes` | ✔ («البيان:») | ✔ | ✔ | ✔ («البيان / ملاحظات:» — 921) | — | T5 مواضع خاصة (256–258) |
| `lblInvoice` · `txtSelectedInvoice` · `btnPickInvoice` · `btnClearInvoice` · `lblInvoiceDetails` | ✔ | ✔ | — | — | — | صف الفاتورة المرتبطة (T1/T2 — 2183–2188) |
| `gbOriginalDocument` + أبناؤه (`lblOriginalDoc` · `btnPickOriginal` · `txtOriginalNo` · `lblOriginalIdCaption` · `txtOriginalId` · `lblOriginalSummary` · `lblOriginalCount` · `lblRevInvoice` · `lblRevInvoiceReq` · `txtRevInvoice` · `txtRevInvoiceId` · `btnPickRevInvoice` · `lblRevInvoiceCap`) | — | — | ✔ | — | — | صف «الفاتورة (التخصيص)» داخل `gbOriginalDocument` (1366–1378) |
| `cmsOriginal` (ContextMenuStrip) | — | — | ✔ | — | — | 139 — يُنقل مع T3/T4 |
| `errorProvider` · `toolTip` · `liveTip` | ✔ | ✔ | ✔ | ✔ | — | نسخة مُعلنة في مصمّم كل عنصر (`RULE‑N145`) — الشل لا يحتفظ بها بعد المرحلة 3 (كل استخداماتها انتقلت: `_ValidateEditor` 2767 · `_TryReadDocumentNumber` 2727 · `_SetEditorEnabled` 2361/2371 · `LiveTafqeetHelper.Attach` 326) |
| `pnlDocType` وما فيه (`pnlParty` · `pnlOperation` · `pnlLinkMode` · `rb*` · `lblNoPartyHint`) | — | — | — | — | ✔ | **مقيس:** `pnlDocType.Controls.Add` في 1576–1579 — مجموعات الـradio في رأس الشاشة لا داخل `gbDocument` |
| `lblMode` · `pnlFields` · `gbToolbar`/`flpToolbar` + 7 أزرار · `pnlFilters`/`gbFilter` + 11 عنصراً · `pnlSummary`/`lblSummary` · `pnlGrid`/`dgvMain` + 11 عموداً · `lblEmptyState` · `cmsRows` + 6 عناصر · `tlpRoot` · `pnlContent` | — | — | — | — | ✔ | أسماء وأحداث كما هي |

**ب) الثوابت والدوال الخاصة — مصير كل واحدة:**

| العنصر الحالي (مقيس) | المصير | البيان |
|---|---|---|
| ثوابت المواضع `DefaultThirdPartyCombo*` (178–179) · `ExpenseThirdPartyCombo*` (180–181) · `SupplierPaymentThirdPartyCombo*` (183) · `gbDocument` المرتفعات (184–186) · `Default*/Expense* Location/Size` (235–258) | **تتحلل** إلى مصمّمات العناصر (قيم حرفية) | مبدأ م‑2 — لا مواضع وقت تشغيل |
| `_ApplyFieldsLayout` (1028–1101) | **تتحلل/تُحذف** | لا حاجة لها بعد أن لكل عنصر مصمّمه |
| `_ApplyKindLayout` (872–985) | **يبقى في الشل منه:** `_SyncRadios` · عناوين/نصوص الشبكة (941–948) · `_ApplyColumnsOrder` (949) · `lblEmptyState.Text` (951–958) · `txtFilterValue.PlaceholderText` (960–967) · ظهور `pnlLinkMode` (`_ApplyLinkLayout` صار للشل جزؤه الخاص بالـradio — انظر §2.6) · ظهور/نص أزرار `gbToolbar` (932–937) · `pnlFields.Height = activeEditor.PreferredHeight` | **يُحذف** منه كل نصوص حقول المحرر (881–894 · 901–921 · 970) — تنتقل حرفياً إلى مصمّم العنصر |
| `_SwitchKind` (855–864) · `rbKind_CheckedChanged` (794–838) · `_SwitchToPaymentOperation` (841–852) · `_ReadKindFromRadios` (780–792) · `_SyncRadios` (746–779) | **الشل** (بلا تغيير سلوك) | يُضاف: إخفاء العنصر السابق وإظهار الجديد + `_ActiveEditor` |
| `_ApplyModeState` (2275–2321) · `_PrimaryActionButton` (2327–2333) · `_UpdateModeHeader` (2381–2427) | **الشل** | يستدعي `_ActiveEditor.SetEditable(editable)` و`IsEditLocked`/`IsDirty` بدل حقول مباشرة |
| `_SetEditorEnabled` (2335–2378) | **تتحلل** إلى العناصر عبر `SetEditable(bool)` | لكل عنصر نسخة التحكم بحقوله (T5 بلا طرف/طريقة دفع؛ T1/T2 بقفل الطرف عند الربط 2340–2345؛ T3/T4 بقفل الصندوق/الأصل 2353–2374) |
| `_ResetForm` (2432–2483) · `_StartNewEntry` (2485–2494) · `_StartNewEntrySafe` (2496–2527) · `_LoadNextNumberAsync` (2529–2538) | **الشل** + **العنصر** عبر `LoadDocumentAsync(null)` / `ResetNew()` / `LoadNextNumberAsync()` | الحالة `_mode`/`_editId` في الشل؛ القيم في العنصر؛ `_addingDefaultCashBoxId` (158) → داخل العنصر (أساس «غير محفوظ» في وضع الإضافة) |
| `_ApplyDocumentToEditorAsync` (1413–1578) | **يُقسَّم:** حقول مشتركة (editId/status/notes/tp/date/payment/party/cashbox -> كما هي) → `LoadDocumentAsync` في العنصر؛ **والتحميل الخاص بكل تركيب:** فاتورة الشراء المرتبطة (1467–1485) → T2 · فاتورة المبيعات المرتبطة (1488–1510) → T1 · الأصل + فاتورة العكس (1513–1568) → T3/T4 · `_expenseEditLocked` (1434) → T5 | `_loaded*` الحقول حقول مقارنة «غير محفوظ» تنتقل مع العنصر؛ لا يُكرَّر `GetByIdAsync` |
| `_SetSelectedParty` (1586) · `_SelectCashBox` (1618) · `_UpdateAmountValue` (1638) · `numAmount_ValueChanged` (1644) | **العناصر** | خاصة بحقول المحرر |
| `_ClearOriginal` (1652) · `_ApplyOriginalAsync` (1672–1719) · `_ClearRevInvoice` (1725) · `_ApplyRevInvoiceVisibility` (1738–1750) · `_SetRevInvoice` (1757) · `btnPickRevInvoice_Click` (1805) · `cmsRevInvoiceItem_Click` (1837) · `btnPickOriginal_Click` (1851) · `_ShowOriginalMenu` (1898) · `cmsOriginalItem_Click` (1915) | **`ctrlReversalEditor`** | نقل مباشر |
| `_SetSelectedInvoice` (1968) · `btnPickInvoice_Click` (2011) · `_PickPurchaseInvoice` (2050) · `_PickSalesInvoice` (2066) · `btnClearInvoice_Click` (2104) · `_DraftAppliedToInvoice` (2123) | **`ctrlCustomerReceiptEditor`** (T1: مبيعات) / **`ctrlSupplierPaymentEditor`** (T2: مشتريات) — نسخة لكل عنصر من الفرع الذي يخصه | لا تبقى دالة موحّدة في الشل؛ الفرع المشترك (تعبئة الملخص/السقف) يُنسخ حسب الحاجة مع الحفاظ على الصيغ المقيسة (T1: 2905–2907) |
| `_SetLinkMode` (2145) · `rbLinkMode_CheckedChanged` (2159) · `_ApplyLinkLayout` (2178–2194) | **يُقسَّم:** الـradio والظهور العام لـ`pnlLinkMode` → الشل؛ **والجزء الخاص بحقول العنصر** (إظهار صف الفاتورة + `lblNotesReq` + تلميح `txtNotes` — 2183–2193) → `SetLinkMode(bool)` في T1/T2 | `IsOpenLinkMode` يُقرأ من حالة الشل (`rbLinkOpen.Checked`) ويُمرَّر |
| `SetNotesTextSilently` (2199) · `txtNotes_TextChanged` (2214) · `_RefreshAutoNotes` (2221) · `_BuildAutoNote` (2228–2267) | **العناصر** (الأوليان + `RefreshAutoNotes` في القاعدة؛ `_BuildAutoNote` في كل عنصر بفرعه) | `AutoNotesHelper` يبقى بيت الصيغ (7 صيغ — تعليقات 2227) |
| `_StartNewEntrySafe` — تركيز «أول حقل» (2507–2515) | **العنصر** عبر `FocusFirstField()` | T5=التاريخ · غيرها=btnPickParty |
| `btnEdit_Click` (2546–2556) | **الشل** → `_ActiveEditor.BeginEdit()` + `FocusFirstField()` | يبقى شرط T5/Draft في الشل عبر `AllowsEdit`/`IsEditLocked` |
| `btnPickParty_Click` (2559–2607) | **T1/T2/T3/T4** (كلٌ بمنتقيه حسب `IsCustomerParty`) | T5 بلا طرف ⇒ لا منتقي |
| `btnSave_Click` (2619–2710) · `_SaveSuccessMessage` (2712–2724) · `_TryReadDocumentNumber` (2727–2760) · `_ValidateEditor` (2767–2923) · `btnPost_Click` (2927–2982) · `_CancelPostedMessage` (2984–2990) · `btnCancelDocument_Click` (2992+) | **الشل** للحفظ/الترحيل/الإلغاء — و**العنصر** للتحقق (`Validate`) وقراءة الرقم (`TryReadDocumentNumber`) وبناء الطلب (`BuildSaveRequest`) | الرسائل التصحيحية لكل تركيب تنتقل إلى عنصرها (2830–2872 للعكس · 2874–2917 للربط · 2774–2778 للمصروف) |
| `_HasUnsavedChanges` (3215–3244) | **الشل** (الحارس) + **العناصر** (`IsDirty`) | التعبير يجمع `_mode` (الشل) مع `_ActiveEditor.IsDirty` |
| `_ApplyFilter` (1158) · `_ClearFilters` (1213–1253) · `_UpdateSummary` (1314) · `_PopulateGrid` (1277) · `_UpdateEmptyState` (1303) · `_ApplyColumnsOrder` (991) · `FilterPanelHelper.Attach` (333) · `_GlobalEscape` (1255) · `_ConfirmDiscardUnsavedChanges` (3212) · `btnClose_Click` (2609) · `btnRefresh_Click` (481) · `_ReloadDocumentsSafe` (632) | **الشل** | بلا تغيير |
| `cmsReverse_Click` (3110) · `cmsRows_Opening` (3177) · `cmsEdit_Click` (3067) · `cmsPost_Click` (3094) · `cmsCancelDocument_Click` (3099) | **الشل** | ⚠️ `cmsReverse_Click` يحتاج مراجعة عند تفكيك T3/T4 (يطبّق مصدراً أصلياً — يُقيَّم حينها: عضو عقد `LoadReversalSourceAsync(int)` أو مسار داخلي). **لم يُقرأ جسمه في هذه الوثيقة** — لا ادعاء سلوك |

### 2.6 التبديل وحالة الـ`gbToolbar`

**التبديل (إظهار/إخفاء — بلا إنشاء ولا إتلاف):**

1. الشل ينشئ العناصر الأربعة (T3/T4 نسختان) مرة واحدة في المُنشئ بعد `Attach(_serviceProvider)` لكلٍّ، ويضيفها إلى `pnlFields` (Dock=Fill) ثم يُخفيها جميعاً ثم يُظهر العنصر الأول (T1 افتراضياً — `_kind` في 265).
2. عند كل `_SwitchKind(kind)`:
   - `القديم.View.Visible = false` (حالته تُحفظ كما هي — لا تُفرَّغ ولا تُعاد تهيئتها)؛
   - `الجديد.View.Visible = true`؛
   - `if (!_initializedEditors.Contains(kind)) await _ActiveEditor.InitializeAsync();` (تحميل القوائم حسب الحاجة — أول تفعيل فقط)؛
   - `pnlFields.Height = _ActiveEditor.PreferredHeight`؛
   - `_ApplyKindLayout()` (الجزء الباقي في الشل: الشبكة والتصفية والـradio والأزرار) ثم `_ApplyModeState()`.
3. **الحارس:** الحارس الحالي `_HasUnsavedChanges()` → `_ConfirmDiscardUnsavedChanges()` يُستدعى من مساراتها الفعلية (التبديل 823–828 · الإغلاق 2612). في التقسيم يبقى في الشل بنفس العبارات الحرفية، ويقرأ `_mode` من الشل + `IsDirty` من العنصر المفعّل — **قرار:** عند التبديل تُستدعى إعادة الضبط للقديم (كما يفعل `_ResetForm` 2432 اليوم) لضمان عدم بقاء مسودة مخفية تُشوّش على الحارس. (مقترح: إعادة `LoadDocumentAsync(null)` للقديم بعد تأكيد المستخدم — يُثبَّت في الـPilot.)

**تفاعل `gbToolbar` مع العنصر (إمكانيات العقد):**

| الزر/البند | القاعدة الحالية (مقيس) | بعد التقسيم |
|---|---|---|
| `btnNew` | دائم (2308) | الشل |
| `btnSave` | `Enabled = editable` (2311) · النص «💾 إضافة» في Adding وإلا «💾 حفظ» (2317) | الشل: `editable` يبقى حساب الشل (`Adding` أو `Editing && Draft && !IsSupplierPayment && !IsEditLocked`) + `_ActiveEditor.SetEditable(editable)` |
| `btnEdit` | `Visible = expense` (933) · `Enabled = IsExpense && Editing && expenseLocked && Draft` (2312) | `AllowsEdit` (T5 فقط = `true`) · `IsEditLocked` |
| `btnPost` | `Visible = !supplierPayment` (932) · `cmsPost.Visible = !supplierPayment` (937) · `Enabled = _editId != null && Draft && !supplierPayment` (2313) | `SupportsPost` (T2 = `false` — الحفظ يُرحّل — R‑1) |
| `btnCancelDocument` | `Enabled = _editId != null && Draft` (2314) · النص: T2 «↺ إلغاء السند» وغيره «🚫 إلغاء المستند» (935) | `SupportsCancel` (الخمس = `true`) + النص يبقى في الشل حسب `_kind` |
| `btnRefresh` · `btnClose` | دائم | الشل |

**التسيق مع `pnlDocType` (الـradio):** `pnlLinkMode` يبقى في الشل؛ عند `rbLinkMode_CheckedChanged` (2159) يحدّث الشل حالته ثم يبلّغ العنصر المفعّل `_ActiveEditor.SetLinkMode(rbLinkInvoice.Checked)` (لا-op لغير T1/T2). وكذلك عند تبديل التركيبة يُبلَّغ العنصر الجديد بحالة الربط الحالية (`_SetLinkMode(true)` في إعادة الضبط — 2470 — تُطبَّق افتراضياً لكل تحويل جديد).

---

## 3. قواعد إلزامية في أي `ctrl*` من هذا التقسيم

| # | القاعدة | التطبيق العملي |
|---|---|---|
| ن‑1 | **`RULE‑N145` — كل عنصر دائم مُعلَن في `*.Designer.cs`** | كل حقل/زر/تسمية/`errorProvider`/`toolTip`/`liveTip` يُعلَن في مصمّم العنصر — لا بناء وقت التشغيل. لا يتبنّى Helper عنصراً غير معلن |
| ن‑2 | **`RULE‑N134`/`N140`/`N204` — الألوان** | قيم `*.Designer.cs` حرفية بصيغة `System.Drawing.Color.FromArgb(Convert.ToInt32(...), ...)` — **ممنوع** الاختلاط بصيغة `((int)(((byte)` أو الشكل المختصر؛ والمصمّم = التشغيل. `GreenThemeHelper.Apply(this)` آخر سطر في `ApplyUiTheme` للعنصر (كما `ctrlDashboard`) |
| ن‑3 | **`RULE‑N191` — Enter داخل كل عنصر ثم تسليم لزر الوضع** | `KeyboardHelper.WireEnterAsTab(Control scope, Func<Button?> primaryButton)` مقبول لـ`Control` (مقيس `KeyboardHelper.cs:158`) — الشل يوصّل **`scope = editor.View`** مع `_PrimaryActionButton` لكل عنصر **مرة واحدة** بعد `Attach` (أو عند أول تفعيل بحارس عدم الازدواج). والحقول/الأزرار داخل العنصر تُعلن `TabIndex` بترتيب العرض الحالي حرفياً (1050–1053 · 1077–1100). و`AcceptButton` يبقى يضبطه الشل (`RULE‑N147` − 2320) |
| ن‑4 | **`RULE‑N154` — مظهر التعطيل الموحّد** | لا لون تعطيل داخل العنصر؛ `WireButtonDisabledVisual` للأزرار المُفعَّلة/المُعطَّلة داخل العنصر (أزرار الاختيار 1805 · 1851 · 2011 · 2104 · 2066 …) في `Attach` — و`WireDisabledVisuals` يُستدعى من `GreenThemeHelper.Apply` |
| ن‑5 | **`RULE‑N02`/`N03`/`N67` — DI** | `services.AddTransient<ctrlCustomerReceiptEditor>()` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor` · `ctrlExpenseEditor` في `Program.cs` (بمنشئ فارغ) + حل بالـ`GetRequiredService` في الشل — **لا `new ctrl*()`** |
| ن‑6 | **`RULE‑N02` داخل العنصر** | المنتقيات (`frmCustomerSelection` …) تُحلّ من `IServiceProvider` بعد `Attach` (`ShowDialog(this)` — 2567–2581 · 2052–2072) |
| ن‑7 | **`RULE‑N183` — ترتيب الاشتراكات** | `RequiredFieldHelper.Attach` (أو ما يعادله — §5 ع‑1) **بعد** `WireFocusHighlight` في `Attach` |
| ن‑8 | **`RULE‑N50`/`N51` — الثيم والملخص** | `GreenThemeHelper.Apply(this)` في نهاية تهيئة كل عنصر — ولا `ThemeHelper` بعده |
| ن‑9 | **`RULE‑N166` — لا باك-إند** | لا لمس `Business/**`/`DataAccess/**`/`Models/**` ولا وصول مباشر للقاعدة؛ الخدمات تُستهلك كما هي (`I*DesktopService`) |
| ن‑10 | **`RULE‑N25`/`RULE‑N205`** | `async void` في العنصر بحدّ `try/catch` واحد مع `Log.Error` + `clsDialogs.Error` عربية — والحدّ الأول (المعالجات) يبقى واحداً في كل ملف |

---

## 4. المراحل (Pilot-first — `RULE‑N184`/`N156`)

| المرحلة | الوحدة/العنصر | الملفات المتأثرة (قائمة مغلقة) | معيار الخروج |
|---|---|---|---|
| **0** | هذه الوثيقة + قرارات المالك (٣) | `docs/design/SPLIT-cash-documents-controls.md` فقط | اعتماد المالك للعقد والمراحل + الإجابة على الأسئلة (§6) |
| **1** | **Pilot — `ctrlExpenseEditor` (T5)** | `docs/design/**` (هذه الوثيقة — تحديث إن لزم) · `Screens/CashDocuments/Controls/ICashDocumentEditor.cs` · `…/CashDocumentEditorBase.cs` · `…/ctrlExpenseEditor.cs` + `ctrlExpenseEditor.Designer.cs` (+ resx) · `Screens/CashDocuments/Forms/frmCashDocumentsMaster.cs/.Designer.cs` (إضافة مضيف T5 فقط + إخفاء حقول T5 من الشل عند تفعيلها — **بلا لمس سلوك T1–T4**) · `Program.cs` (4 تسجيلات DI? للتجربة: تسجيل `ctrlExpenseEditor` فقط — ثم الباقي في مراحله) · قد يلزم `Helpers/RequiredFieldHelper.cs` (ع‑1) | بناء **0 Errors** · اختبار المالك اليدوي (§5) ✅ · لا تغيير في سلوك T1–T4 (اختبار عيّنة تنحيه: فتح T1 + إضافة + حفظ) |
| **2‑أ** | **T1 — `ctrlCustomerReceiptEditor`** | `Controls/ctrlCustomerReceiptEditor*` · الشل (إخفاء/إزالة حقول T1 المضمّنة بعد الشهادة) · `Program.cs` | بناء 0 Errors + اختبار T1 (الربط/المبلغ المفتوح/البيان التلقائي/التخصيص) 1:1 |
| **2‑ب** | **T2 — `ctrlSupplierPaymentEditor`** | مثلها لـT2 | بناء 0 + اختبار T2 (الحفظ = ترحيل · رقم السند الإلزامي · فاتورة الشراء · صف الطرف الثالث) |
| **2‑ج** | **T3/T4 — `ctrlReversalEditor`** | مثلها + مراجعة `cmsReverse_Click` (3110) | بناء 0 + اختبار T3/T4 (المستند الأصلي · الفاتورة المرتبطة · السقف · قفل الأصل/الصندوق في التعديل) |
| **3** | **تنظيف الشل + إزالة الكود الميت + المراجعة** | الشل: حذف حقول T1–T5 المتبقية منه (المضمّنة) ودوال `_ApplyFieldsLayout` والثوابت المحللة والدوال المنقولة · `Program.cs` (التسجيلات الأربعة نهائية) | لا مرجع ميت في الشل · بناء **0 Errors** (`--no-incremental`) · مراجعة `code-reviewer` (قراءة فقط) · **سويت الاختبارات الآلية القائمة (≥173 — رقم البريف)**: `dotnet test --no-build` من المخوّلين فقط (`RULE‑N115`/`N117`) · `mock-qa` إن مسّ Mock (لا متوقع في هذا النطاق) |

> **قاعدة التتابع (`RULE‑N156`):** كل عنصر (2‑أ · 2‑ب · 2‑ج) = **حزمة مغلقة لوكيل واحد** (`RULE‑N265`) — لا يبدأ التالي قبل إغلاق السابق (شهادة المالك). وملف الشل `frmCashDocumentsMaster.cs/.Designer.cs` **كاتب واحد في كل موجة** (`RULE‑N158`) — فلا توازي بين عنصرين بسبب التقاطع على ملفي الشل.

---

## 5. المخاطر وضوابط السلامة

| # | الخطر | الأثر | الضابط |
|---|---|---|---|
| خ‑1 | **حذف الكود القديم قبل شهادة بديله** | كسر T1–T4 أثناء الـPilot | **ممنوع** حذف أي حقل/دالة من الشل قبل أن يشهد المالك بديله (كل مُرحَّل يُوسَم «ميت» ويُحذف في المرحلة 3 فقط) |
| خ‑2 | **`RequiredFieldHelper` يستقبل `Form` حصراً** — **مقيس:** `Attach(Form, …)` 77 · `Validate(Form)` 131 · `FirstMissing(Form)` 164 · `Clear(Form)` 252 (بينما `BlocksEnterNavigation(Control?)` 216 يقبل Control) | الحقول المطلوبة داخل عنصر `UserControl` لا تقبل الاستدعاء الحالي | **قرار مطلوب (ع‑1):** موصى به — إضافة **حِمل زائد إضافي `Control`** لنفس المنطق في البيت الواحد (`RULE‑N169`/`N172` — لا نسخة ثانية) في تغيير UI‑فقط صغير مع الـPilot؛ البديل: بقاء الحقول المشتركة المطلوبة (`cmbCashBox` · `txtNotes`) معلنة في الشل — **موصى به؟ لا** لصعوبة إبقائها بلا حقل |
| خ‑3 | **`KeyboardHelper` بمعاملات `Form`** — **مقيس:** `WireGlobalShortcuts(Form, …)` 1185 · `WireModeEnter(Form, …)` 1216؛ وبمعاملات `Control`: `WireEnterAsTab(Control, Func<Button?>)` 158 · `WireSelectAllOnFocus(Control)` 624 · `WireFocusHighlight(Control, Color)` 771 · `WireArrowNavigation(Control)` 901 | ازدواج/فقدان التوصيل | الدوال المقبولة لـ`Control` تُوصَّل مرة واحدة بحارس؛ الدوال المحصورة بـ`Form` تبقى في الشل؛ يُتحقق في الـPilot أن `WireFocusHighlight(this, …)` على مستوى النموذج يصل إلى أبناء العناصر أم يحتاج توصيلاً محلياً (**لم يُقَس سلوك المشي الداخلي** — يُقاس في الـPilot) |
| خ‑4 | **`WireEnterAsTab` نطاقه `pnlFields` حالياً (290)** | بعد التقسيم النطاق `editor.View` لكل عنصر — وقد يبقى على `pnlFields` فيشمل عدة عناصر مخفية | يوصّل الشل لكل عنصر بنطاقه هو؛ `PreviewKeyDown`/`RULE‑N193` يبقى داخل العنصر؛ يُختبر Enter من آخر حقل في T5 (تسليم لزر الوضع بلا تنفيذ) و«الحقل المطلوب الفارغ يحجب Enter» (`RULE‑N194`) — في قائمة اختبار الـPilot |
| خ‑5 | **حارس «بيانات غير محفوظة» (`_HasUnsavedChanges` 3215–3244)** يعتمد على ~15 حقلاً خاصاً | فقدان تنبيه/إفزاع كاذب | الانتقال إلى `IsDirty` في العنصر مع الحفاظ الحرفي على استثناء «افتراضي جديد» (`_addingDefaultCashBoxId` 3227–3230) — ويُختبر: (أ) فتح T5 ثم تبديل الـradio بلا إدخال ⇒ **لا** تنبيه (ب) إدخال مبلغ ثم تبديل ⇒ تنبيه |
| خ‑6 | **البيان التلقائي:** `_notesAuto`/`_suppressAutoNotes`/`_RefreshAutoNotes`/`_BuildAutoNote` (2214–2267) | فقدان «لا يُمحى تعديل المستخدم» (`R‑19‑2`) أو كتم التحميل (`R‑19‑3`) | تنتقل ككتلة واحدة إلى العنصر بلا إعادة صياغة؛ `AutoNotesHelper` هو البيت |
| خ‑7 | **قفل الطرف/العكس/الصندوق** (2340–2374) | كسر قواعد R‑12/R‑20 | تُتحقق قواعد القفل داخل `SetEditable` لكل عنصر — تُختبر T3/T4 (صلب وقفل) في مرحلتهما |
| خ‑8 | **قفل تحميل المصروف `_expenseEditLocked`** (109 · 1434 · 2546–2556) | فتح مصروف محمَّل للتحرير فوراً/زر «تعديل» معطّل | في T5: `LoadDocumentAsync` مع `IsEditLocked=true` ثم `BeginEdit` يفتحه؛ ويبقى `btnEdit.Visible` فقط لـ`AllowsEdit` |
| خ‑9 | **تداخل الموجات/الملفات** (`RULE‑N158`) | تعارض دمج | ملفا الشل كاتب واحد في كل موجة؛ كل عنصر بوكيل واحد بملفات جديدة؛ والتتابع إلزامي (لا توازي) |
| خ‑10 | **مسارات تبديل النوع** (`rbKind_CheckedChanged` 794–838 · `_SwitchToPaymentOperation` 841–852 · «صندوق+قبض» معطّل 802–807) | كسر تحويل «صندوق+قبض ⇒ صرف» | تبقى في الشل حرفياً؛ التبديل يوقف فقط إظهار/إخفاء العنصر + `InitializeAsync` أول مرة |
| خ‑11 | **`InitializeAsync` async من `async void`** (التبديل) | استثناء غير ملتقط | كل مسار `async void` يحتفظ بحدّ `try/catch` واحد (`RULE‑N25`/`N205`) في الشل + حالة `_isSaving`/`Cursor` ترجع في `finally` |
| خ‑12 | **الاختبارات الآلية** | انحدار في G8 | لا تُلمس الاختبارات في هذا النطاق؛ بعد المرحلة 3 تُشغّل القائمة القائمة كاملة من المخوّلين (`RULE‑N115`/`N117`) — عيّنة قائمة مقيسة: `SalesSystem.Tests/G8/G8CashReversalTests.cs` · `G8CustomerReceiptApplicationTests.cs` |

---

## 6. الأسئلة/القرارات المطلوبة من المالك (قبل المرحلة 1)

| # | السؤال | الاقتراح الموصى به | السبب |
|---|---|---|---|
| ع‑1 | **حقول «مطلوب» داخل العنصر:** توسيع `RequiredFieldHelper` بحِمل زائد `Control` (77/131/164/252) أم إبقاؤها في الشل؟ | **توسيع الـHelper بحِمل إضافي `Control`** (نفس المنطق، بلا نسخة ثانية — `RULE‑N172`) — تغيير Helpers صغير مذكور في بريف الـPilot | الحقول نفسها (`cmbCashBox` · `txtNotes`) تنتقل إلى العناصر؛ حِمل `Form` الحالي لا يقبل `UserControl` (مقيس) |
| ع‑2 | **مكان نداءات الحفظ/الترحيل/الإلغاء:** الشل عبر العقد أم العنصر؟ | **الشل** (كما §2.3) | يملك `_editId`/`_mode`/`_isSaving`/الشبكة/`EventBus` — والاحتفاظ بمصدر حقيقة واحد |
| ع‑3 | **مجموعة «نوع الربط» (`pnlLinkMode`)**: تبقى في رأس الشاشة `pnlDocType` (الشل) لا داخل العنصر؟ | **تبقى في الشل** — والشل يبلّغ العنصر عبر `SetLinkMode(bool)` | هي جزء من اختيار النوع في التصميم البصري (`SCREEN-cash-documents-master.md` §3.1) — نقلها يعني تغيير تخطيط |

---

## 7. معيار قبول الـPilot (`ctrlExpenseEditor` — T5)

**شروط الخروج (يقرها المالك):**
1. بناء `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=…` من المسار الرسمي بـ **0 Errors**.
2. لا تغيير سلوك 1:1 في T5 مقابل قائمة الاختبار أدناه.
3. لا تغيير في T1–T4 (عيّنة انحدار: فتح T1 ⇒ إضافة ⇒ حفظ ⇒ يظهر في الشبكة).
4. صفر عنصر يُبنى وقت التشغيل غير مُعلن في مصمّم `ctrlExpenseEditor` (`RULE‑N145`) — وصفر لون بغير صيغة `Convert.ToInt32` (`RULE‑N204`).

**قائمة الاختبار اليدوي (اختصار — الشاشة · الخطوة · النتيجة المتوقعة):**

| # | الشاشة/المدخل | الخطوة | النتيجة المتوقعة |
|---|---|---|---|
| 1 | `frmMain` ← `💸 المصروفات` | فتح الشاشة | تفتح على **T5** (صندوق + صرف) · الشريط «مصروف — وضع العرض» · `btnEdit` ظاهر و`btnPost`/`btnCancelDocument` معطّلان (لا مستند محمَّل) · حقول المصروف (رقم المصروف · التاريخ · الصندوق + «افتراضي» · المبلغ · البيان / ملاحظات · طرف ثالث) ظاهرة — **بلا** طرف/طريقة دفع/رقم سند |
| 2 | T5 — وضع العرض | الضغط على «جديد» (`F2`) | تفريغ الحقول · تفعيلها مع تفعيل «حفظ/إضافة» · تحميل رقم المصروف التالي في `txtExpenseNo` · التركيز على **التاريخ** (أول حقل قابل للتحرير) · البيان يُملأ تلقائياً عند إدخال المبلغ بعد اختيار الصندوق (صيغة `AutoNotesHelper.Expense`) |
| 3 | T5 — إضافة | إدخال مبلغ بلا صندوق ثم ضغط حفظ | رفض عربي: «يرجى اختيار الصندوق.» (أيقونة ✗ + ومضة) — ثم اختيار صندوق وإدخال مبلغ ببيان فارغ (بعد مسح البيان يدوياً) وحفظ ⇒ «بيان العملية مطلوب.» |
| 4 | T5 — إضافة سليمة | اختيار صندوق · مبلغ > 0 · بيان (أو بيان تلقائي) → «💾 إضافة» | رسالة «تم حفظ المصروف بنجاح.» · المستند يظهر في `dgvMain` محدداً في وضع العرض (محمَّل) · `pnlSummary` يُحدَّث |
| 5 | T5 — مستند محمَّل مسودة | اختيار مصروف مسودة من الشبكة | الحقول **مقفولة للعرض** (`IsEditLocked`) · `btnEdit` **مفعّل** · `btnPost`/`btnCancelDocument` مفعّلان (مسودة) |
| 6 | T5 — « تعديل» | الضغط على `btnEdit` | الحقول تُفتح (التاريخ قابل للتحرير · التركيز عليه) · `btnSave` يفعل · تعديل المبلغ ثم «💾 حفظ» ⇒ «تم تحديث المصروف بنجاح.» |
| 7 | T5 — الترحيل | `btnPost` (أو `F4`) → تأكيد النص «هل أنت متأكد من ترحيل المصروف رقم "…"؟» | «تم ترحيل المصروف بنجاح.» · الحالة تتحول لمُرحَّل · `btnPost`/`btnCancelDocument` يُعطَّلان · إلغاء المُرحَّل يظهر رسالة «لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس» |
| 8 | T5 — الإلغاء | مصروف مسودة محمَّل → `btnCancelDocument` → تأكيد «هل أنت متأكد من إلغاء المصروف رقم "…"؟» | «…» (رسالة الإلغاء الناجحة القائمة) · الحالة «ملغي» · إعادة الإلغاء ⇒ «المصروف ملغي بالفعل.» |
| 9 | التبديل بين العناصر | Radio: عميل ثم صندوق (أو العكس) | ظهور/إخفاء صحيح لعنصر المحرر · **حالة كل عنصر محفوظة** عند العودة (لا تُفرَّغ مخفية بلا تأكيد) · لا تنبيه «بيانات غير محفوظة» إن لم يُدخَل شيء، وتنبيه عند وجود إدخال |
| 10 | لوحة المفاتيح | Enter داخل حقول T5 بالتتابع (الطرف الثالث ← التاريخ ← الصندوق ← «افتراضي» ← المبلغ ← البيان) | الانتقال بترتيب العرض ثم **التسليم لزر الوضع** (بلا حفظ) · وحقل مطلوب فارغ **يحجب Enter** ويُظهر ✗ والومضة · Enter لا يحفظ من داخل الشبكة |
| 11 | الشراء/القبض — انحدار | فتح `📥 سندات قبض العملاء` (T1) ثم `F2` ثم إدخال عميل ومبلغ وحفظ | يعمل كما كان قبل التقسيم (لم يُلمس) |

> **ملاحظة سؤال الإغلاق:** بعد نجاح الاختبار يُسأل المالك «هل انتهينا؟ هل نرفع الآن؟» وفق `RULE‑N232`/`N244` — والرفع بـcommit مستقل (`RULE‑N233`) بعد الاختبار فقط.

---

## 8. ملحق — جدول «التحصيل/نقل الشيفرة»

**أ) دوال الشل التي تبقى كما هي (بلا نقل):** `_LoadDocumentsAsync` (609) · `_ReloadDocumentsSafe` (632) · `_LoadStatusOptions` (658) · `_SetDateRange` (728) · `_BindPaymentMethods`→ للعناصر (لا للشل — انظر ب) · دوال التصفية (1105–1253) · `_GlobalEscape` (1255) · `_PopulateGrid` (1277) · `_UpdateEmptyState` (1303) · `_UpdateSummary` (1314) · `_SelectGridRow` (1326) · `_RestoreLoadedSelection` (1342) · `dgvMain_CellClick` (1353) · `dgvMain_CellDoubleClick` (1384) · `_FillFormAsync` (1399) · `_ReloadAndSelectBrowsingAsync` (3058) · `cmsEdit_Click` (3067) · `cmsPost_Click` (3094) · `cmsCancelDocument_Click` (3099) · `cmsRefresh_Click` (3104) · `cmsRows_Opening` (3177) · `_ConfirmDiscardUnsavedChanges` (3212) · `_TryGetSelectedId` (3249) · `btnClose_Click` (2609) · `btnRefresh_Click` (481) · `ApplyUiTheme` (439 — مع ثيم الشل) · `frmCashDocumentsMaster_Load` (450 — مع `_isInitializing` وتشغيل `_ReloadDocumentsSafe` و`_ApplyPendingSelectionSafe` 464).

**ب) دوال تنتقل إلى العناصر (واحدة أو أكثر):**

| الدالة (السطر) | إلى |
|---|---|
| `_LoadLookupsAsync` (510–537) — جزؤه: الصناديق + الطرف الثالث | كل العناصر (في `InitializeAsync`) — وبلا `_LoadStatusOptions` (خاص بالتصفية — يبقى في الشل) |
| `_BindThirdPartyOptions` (540) · `_SetThirdPartySelection` (557) · `cmbThirdParty_SelectedIndexChanged` (590) · `_SelectedThirdParty` (550) | كل العناصر |
| `_BindCashBoxesAsync` (602–606) | كل العناصر (`DefaultSelectionHelper` يبقى البيت) |
| `_BindPaymentMethods` (678) · `_SelectPaymentMethod` (688) | T1 · T2 · T3/T4 |
| `_ApplyKindLayout` (872–985) — نصوص حقول المحرر | تتحلل إلى مصمّمات العناصر (لا دالة) |
| `_ApplyFieldsLayout` (1028–1101) | تتحلل/تُحذف |
| `_ApplyDocumentToEditorAsync` (1413–1578) | جزؤه الخاص بكل تركيب → عنصره (الفحص: 1467–1485 T2 · 1488–1510 T1 · 1513–1568 T3/T4 · 1434 T5) |
| `_SetSelectedParty` (1586) · `_SelectCashBox` (1618) · `_UpdateAmountValue` (1638) · `numAmount_ValueChanged` (1644) | T1 · T2 · T3/T4 · T5 (حسب الحقول الموجودة) |
| `_ClearOriginal` (1652) · `_ApplyOriginalAsync` (1672) · `_ClearRevInvoice` (1725) · `_ApplyRevInvoiceVisibility` (1738) · `_SetRevInvoice` (1757) · `btnPickRevInvoice_Click` (1805) · `cmsRevInvoiceItem_Click` (1837) · `btnPickOriginal_Click` (1851) · `_ShowOriginalMenu` (1898) · `cmsOriginalItem_Click` (1915) | `ctrlReversalEditor` |
| `_SetSelectedInvoice` (1968) · `btnPickInvoice_Click` (2011) · `_PickPurchaseInvoice` (2050) · `_ClearInvoice`/`btnClearInvoice_Click` (2104) · `_DraftAppliedToInvoice` (2123) | T1 (فرع المبيعات) · T2 (فرع المشتريات) |
| `_SetLinkMode` (2145) · `rbLinkMode_CheckedChanged` (2159) | الـradio في الشل + `SetLinkMode(bool)` في T1/T2 |
| `_ApplyLinkLayout` (2178–2194) | جزؤه العام → الشل · جزء العنصر (صف الفاتورة + `lblNotesReq` + التلميح) → `SetLinkMode` |
| `SetNotesTextSilently` (2199) · `txtNotes_TextChanged` (2214) · `_RefreshAutoNotes` (2221) → القاعدة · `_BuildAutoNote` (2228–2267) → كل عنصر بفرعه | كل العناصر |
| `_SetEditorEnabled` (2335–2378) | `SetEditable(bool)` في كل عنصر (بفروعه المقيسة) |
| `_ResetForm` (2432) — جزؤه الخاص بقيم المحرر · `_StartNewEntry` (2485) — التحقق من «افتراضي» · `_LoadNextNumberAsync` (2529–2538) | `LoadDocumentAsync(null)` / `ResetNew()` / `LoadNextNumberAsync()` |
| `_TryReadDocumentNumber` (2727–2760) · `_ValidateEditor` (2767–2923) | `TryReadDocumentNumber` · `Validate()` لكل عنصر (برسائله المقيسة) |
| `_HasUnsavedChanges` (3215–3244) | `IsDirty` في كل عنصر + الحارس في الشل |
| `btnPickParty_Click` (2559–2607) | T1 · T2 · T3/T4 |

**ج) «مشتركات تبقى في بيوتها» (لا تُنسخ — `RULE‑N169`/`N172`):** `AutoNotesHelper` · `DocumentNumberHelper` · `NumericInputHelper` · `DefaultSelectionHelper` · `DocumentTextHelper` · `KeyboardHelper` · `GreenThemeHelper` · `LiveTafqeetHelper` · `RequiredFieldHelper` (بعد ع‑1) · `FilterPanelHelper` · `ReportUiStandardizer` (لا علاقة) · `clsFormat`/`clsDialogs`/`clsInputFeedback`.

**د) ملاحظة قياس أخيرة:** لم يُقرأ في هذه الوثيقة جسم `cmsReverse_Click` (3110–3176) ولا `dgvMain_CellDoubleClick` (1384–1398) ولا `dgvMain_CellClick` (1353–1383) ولا `_GlobalEscape` (1255–1276) — تُراجَع في مرحلة T3/T4 عند تفكيك العكس، ولا تُدّعى سلوكياتها هنا.

---

> **حدود هذه الوثيقة:** تصميم تقني للواجهة فقط — بلا كود · بلا مصمّمات · بلا `docs/TASKS/**` · بلا `git` · بلا بناء/اختبار. **المسار الرسمي:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\docs\design\SPLIT-cash-documents-controls.md`.
