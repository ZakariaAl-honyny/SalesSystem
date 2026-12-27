# G7 — التسويات المخزنية والمرتجعات

- **الترتيب:** 7 من 9 · **الاعتمادية:** G4, G5, G6 · **الحالة:** `In Progress` (بانتظار اختبار المالك اليدوي)
- **الشاشات الفعلية (3 + 6 تقارير):** `frmAddUpdateInventoryAdjustment`, `frmListInventoryAdjustments`, `frmListReturns`
- **التقارير الأساسية:** `frmReturnsReport`, `frmDetailedStockLedgerReport`, `frmProductMovementReport`, `frmWarehouseMovementReport`, `frmLowStockReport`, `frmExpiredProductsReport`
- **الحالة المقيسة (2026-12-27):** البناء **0 Errors / 103 Warnings** · الاختبارات الآلية **116/116 Passed** · `code-reviewer`: **`PASS WITH NOTES` — 0 Blocker · 0 Major · 2 Minor + مؤجَّلات** (المراجعة الأولى `FAIL`: 0 Blocker · 1 Major · 5 Minor ← جولة إصلاح 6 ملفات ← المراجعة التفاضلية `PASS WITH NOTES`) · اختبار المالك اليدوي **بانتظار — لم يُنفَّذ بعد**
- **ملاحظة قبل الاختبار (بذرة المرتجع 1002):** المرتجع المزروع `1002` (الأصناف 6/7 تنتهي) سيرفض إلغاؤه في وضع التجربة برسالة تاريخ الانتهاء — سلوك مطابق للخدمة الحقيقية (العيب في البذرة: `ISS-094` · `Deferred`)؛ لاختبار الإلغاء استخدم مرتجعاً لصنف لا ينتهي (مرتجع المبيعات 1 · مرتجعات الشراء 1/2)

## حالات الاختبار المرتبطة (`TC-G7-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G7-001` | تسوية مخزون بالفرق الموقّع `Actual - Expected` (`RULE-N225`) | Unit + Integration | Unit: `Passed` (`6/6` اختبارات جديدة ضمن `116/116`) · Integration: Not Run |
| `TC-G7-002` | مرتجع بيع/شراء (كلي وجزئي) ومنع تجاوز الكمية المباعة/المشتراة | Integration + Manual | Not Run |
| `TC-G7-003` | إلغاء التسوية/المرتجع وعكس الأثر بدقة | Integration + Manual | Not Run |

## قرارات المالك (2026-12-27)
- **قرار 2أ:** حكم «الفرق الصفري» في البيت الواحد `InventoryAdjustmentLine.Create` (ونصّه الموحّد «الكمية الفعلية مساوية للمتوقعة — لا يوجد فرق يُسوّى» · BLL + Mock + الشاشة) ويُرفض في `PostAsync` قبل المعاملة (`ISS-085`).
- **قرار 3أ:** تأجيل عرض رقم الطرف/المخزن (`Id`) بجانب الاسم في شبكات القوائم — يُسجَّل مؤجَّلاً (`ISS-090` · `Deferred`).
- **قرار 4أ:** فتح محرّر التسوية من `frmListInventoryAdjustments` **غير نمطي** عبر `clsGlobal._OpenForm` مع تحديث الشبكة عند الإغلاق (`ISS-089` · `RULE-N132`).

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-078` | `frmProductMovementReport.cs/.Designer.cs` | Major | `Fixed — بانتظار اختبار المالك` | `AutoGenerateColumns` + حذف أعمدة مصمّم ميتة + `ShowKeyColumn` (`RULE-N254`) |
| `ISS-079` | `frmListReturns` + `frmListInventoryAdjustments` | Major | `Fixed — بانتظار اختبار المالك` | `WireEnterAsTab(gbFilter, _PrimaryActionButton)` + `WireModeEnter` (`RULE-N193` · `L-29`) |
| `ISS-080` | `frmListReturns` + `frmListInventoryAdjustments` | Major | `Fixed — بانتظار اختبار المالك` | حذف `cbFilterBy` + بحث مباشر + `PlaceholderText` (`L-07`) |
| `ISS-081` | `Direct*` (3) + `Mock*` + BLL | Major | `Fixed — بانتظار اختبار المالك` | تمرير `includeInactive` · `ignoreQueryFilters` · إخفاء الملغاة في Mock |
| `ISS-082` | `SalesReturnService` + `PurchaseReturnService` + `InventoryAdjustmentService` | Blocker | `Fixed — بانتظار اختبار المالك` | `FirstOrDefaultIgnoreFiltersAsync` + حارس مبكر «ملغاة بالفعل» (`L-24`) |
| `ISS-083` | `frmAddUpdateInventoryAdjustment` | Major | `Fixed — بانتظار اختبار المالك` | `UnsavedChangesHelper.Attach` + بصمة مسودة + إزالة تأكيد مكرر (`L-30`) |
| `ISS-084` | `SalesReturnService` | Blocker | `Fixed — بانتظار اختبار المالك` | `ResolveLineExpiryAsync` + `lineExpiries[]` قبل أي كتابة (`RULE-N217`) |
| `ISS-085` | `InventoryAdjustmentLine` + `InventoryAdjustmentService` + Mock + الشاشة | Major | `Fixed — بانتظار اختبار المالك` | بيت واحد لحكم الفرق الصفري + نص موحّد (`RULE-N225`) |
| `ISS-086` | `ReportRepository.GetReturnsReportAsync` + `MockReportDesktopService` | Major | `Fixed — بانتظار اختبار المالك` | إسقاط وتمرير `ReturnReason`/`Notes` |
| `ISS-087` | `ReportDtos` + `ReportRepository` + Mock + 3 تقارير | Major | `Fixed — بانتظار اختبار المالك` | حقول مفاتيح (`ProductId`/`ReferenceId`/`ReturnId`/`PartyId`) + `ShowKeyColumn` |
| `ISS-088` | `frmListInventoryAdjustments` | Minor | `Fixed — بانتظار اختبار المالك` | `F3`/`F4` + `_GlobalEscape` + `clsDialogs.Warning` + عناوين «الرقم»/«رقم التسوية» |
| `ISS-089` | `frmListInventoryAdjustments` | Minor | `Fixed — بانتظار اختبار المالك` | `_OpenEditor` عبر `clsGlobal._OpenForm` (`RULE-N132`) |
| `ISS-090` | شبكات القوائم | Minor | `Deferred` | عرض رقم الطرف/المخزن — مؤجَّل بقرار المالك 3أ |
| `ISS-091` | 4 خدمات BLL + 4 Mock (تاريخ الانتهاء) | Minor | `Deferred` | تكرار حكم `RULE-N217` — بيت واحد في `Business/Helpers/` (شريحة مستقلة) |
| `ISS-092` | 4 شاشات قوائم (`_OpenEditor`) | Minor | `Deferred` | توحيد `_OpenEditor` في Helper (شريحة مستقلة) |
| `ISS-093` | `MockInventoryAdjustmentDesktopService` | Minor | `Deferred` | نص رفض Mock يخالف BLL (أول مساس) |
| `ISS-094` | بذور `MockData` (6/7/8 · المرتجع 1002) | Minor | `Deferred` | بذرة بلا `ExpiryDate` — بانتظار قرار المالك |

## بوابة الإغلاق
- [x] `dotnet build` ناجح (`0 Errors / 103 Warnings`) · [x] اختبارات آلية ناجحة (`116/116`) · [x] `code-reviewer`: `PASS WITH NOTES` (0 Blocker · 0 Major · 2 Minor + مؤجَّلات) · [ ] اختبار المالك اليدوي (`MANUAL-CHECKLIST.md` — 10 خطوات)
