# G5 — المشتريات وإدخال البضاعة

- **الترتيب:** 5 من 9 · **الاعتمادية:** G2, G3, G4 · **الحالة:** `Owner Approved`
- **الشاشات الفعلية (3 + 2 تقرير):** `frmAddUpdatePurchaseInvoice`, `frmListPurchases`, `frmPurchaseInvoiceSelection`
- **التقارير الأساسية:** `frmPurchasesReport`, `frmPurchasesBySupplierReport`

## حالات الاختبار المرتبطة (`TC-G5-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G5-001` | إنشاء/تعديل مسودة شراء وحساب المجاميع (`decimal(18,2)`/`(18,3)`) | Unit + Manual | Not Run |
| `TC-G5-002` | ترحيل شراء: زيادة الرصيد + إنشاء دفعة + `ExpiryDate` إلزامي (`RULE-N217`) | Integration + Manual | Not Run |
| `TC-G5-003` | إلغاء فاتورة شراء وعكس الدفعة/الرصيد ومنع التعديل بعد الترحيل | Integration + Manual | Not Run |

## قرارات المالك (2026-12-26)
- **النطاق:** «الكل: Blocker + Major + Minor» — إصلاح العيوب بمستوياتها الثلاثة.
- **إلغاء الفاتورة المدفوعة (G5-02):** «رفض الإلغاء» — رسالة عربية موحّدة «لا يمكن إلغاء فاتورة مدفوعة مباشرة — استخدم مرتجع شراء» قبل أي كتابة.
- **الملغاة (G5-03):** «إصلاح الباك-إند + مواءمة Mock» — الفاتورة الملغاة قابلة للعرض في الخدمة والـMock (`status=3` · «الملغاة فقط»).
- **المحاكاة (G5-04):** «المحاكاة تقلّد الحقيقي» — `MockPurchasesData.PurchaseAutoPost = true` و`CreateAsync` يقرأه ويرحّل تلقائياً.
- **ملاحظات المراجعة:** «أصلح #1–#5 الآن» + إضافة `MockInventoryData.cs` للقائمة المغلقة لبند #4.
- **#6/#7:** مؤجَّلان مُوثَّقان (`ISS-034` · `ISS-035`).
- **قاعدة الإلغاء الجديدة (2026-12-26 — بعد جولة الاختبار):** «فواتير البيع والشراء فقط» · «إزالة زر الإلغاء + رفض في الخدمة» (للمُرحَّل) · «المسودة تبقى كما هي» · «الشراء في G5 والمبيعات في G6» — الفاتورة المُرحَّلة لا تُلغى وتُعكس بمرتجع شراء كامل أو جزئي بالكمية (`RULE-N263` · `BR-034` · `ISS-037`).

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-018` | `PurchaseReturnService.cs` | Blocker | `Closed` | قراءة ما بعد الحفظ بالفلتر العام (G5-01 · `L-24`) |
| `ISS-019` | `PurchaseService.cs` | Major | `Closed` | رفض إلغاء الفاتورة المدفوعة (G5-02) |
| `ISS-020` | `PurchaseService` + `frmListPurchases` + Mock | Major | `Closed` | عرض الملغاة (G5-03) |
| `ISS-021` | `MockPurchaseInvoiceDesktopService` + `MockPurchasesData` | Major | `Closed` | `PurchaseAutoPost` (G5-04) |
| `ISS-022` | `EffectiveExpiryDate` + `PurchaseService` + `PurchaseReturnService` | Major | `Closed` | تاريخ الانتهاء الفعلي (G5-05) |
| `ISS-023` | `MockPurchaseInvoiceDesktopService` | Major | `Closed` | حارس الدفعة المستهلكة وربط الدفعات (G5-06) |
| `ISS-024` | `frmListPurchases` | Major | `Closed` | حذف `cbFilterBy` والبحث المباشر (G5-07) |
| `ISS-025` | `PurchaseService` + `frmPurchaseInvoiceSelection` + Mock | Major | `Closed` | توسيع نطاق البحث (G5-08) |
| `ISS-026` | `PurchaseReportDto` + `ReportRepository` + Mock | Major | `Closed` | `InvoiceNo` الحقيقي (`RULE-N254` · G5-09) |
| `ISS-027` | `frmAddUpdatePurchaseInvoice` | Major | `Closed` | `ResetForm` يصفّر المورد (G5-10) |
| `ISS-028` | شاشات الشراء الثلاث (UI) | Minor | `Closed` | صغائر UI G5-11…G5-21 + ملاحظة #2 |
| `ISS-029` | `PurchaseService` + `PurchaseReturnService` | Minor | `Closed` | صغائر BLL G5-24/25/27/28 (وG5-26 مؤجَّل داخلياً) |
| `ISS-030` | Mock (3 ملفات) | Minor | `Closed` | صغائر تكافؤ Mock G5-22/23/27-جزئي |
| `ISS-031` | `PurchaseReturnService` (مراجعة #1) | Minor | `Closed` | بيت `ResolveLineExpiryAsync` (`L-25`) |
| `ISS-032` | Mock (مراجعة #3/#5) | Minor | `Closed` | بحث `Id` الدقيق + فصل نصَّي الإلغاء + ترتيب الحرّاس |
| `ISS-033` | `MockInventoryData` (مراجعة #4) | Major | `Closed` | تطابق بذور الدفعات بالهوية (`L-26`) |
| `ISS-034` | `frmAddUpdatePurchaseInvoice` (مراجعة #6) | Minor | `Deferred` | `ToString("0.###")` مكرر 3 مرات (`RULE-N172`) |
| `ISS-035` | `SalesSystem.Tests` (مراجعة #7) | Minor | `Deferred` | لا اختبارات تكامل آلية بلا مزوّد EF |
| `ISS-036` | `MockPurchasesData.cs:29` | Minor | `Deferred` | تعليق قديم بلا أثر وظيفي — يُصحَّح في أول مساس |
| `ISS-037` | `PurchaseService` + `MockPurchaseInvoiceDesktopService` + `frmListPurchases` + `frmAddUpdatePurchaseInvoice` | Major | `Closed` | قاعدة الإلغاء: لا إلغاء للمُرحَّل — العكس بمرتجع شراء كامل/جزئي (`RULE-N263`) |

## مؤجَّل معتمد (2026-12-26)
- `ISS-034` — `ToString("0.###")` مكرر 3 مرات في `frmAddUpdatePurchaseInvoice` (دَين تنسيق — `RULE-N172`).
- `ISS-035` — لا اختبارات تكامل آلية لـ`G5-01/02/04/06` (مشروع الاختبارات بلا مزوّد EF) — يبقى الاعتماد على اختبار المالك اليدوي.
- `SalesReportDto` — نفس صنف G5-09 يُسجَّل للإصلاح في `G6`.
- `SalesReturnService` — نسخة تكرير الزيادة تُوحَّد في `G6`/`G7`.
- `ThemeHelper.ApplyButtonStyle` (G5-29) — بيت مشترك مؤجَّل.
- `MockReportDesktopService.Money/Qty` — غير موحَّدة بعد.
- `MockPurchasesData.cs:29` — تعليق قديم (`ISS-036`).
- شريحة تنظيف لاحقة تحذف فرع «عكس المُرحَّل» غير القابل للوصول منطقياً في `CancelAsync` (BLL + Mock) وتبسّط الدالة لمسار المسودة.

## بوابة الإغلاق
- [x] `dotnet build` 0 Errors
- [x] اختبارات آلية 108/108 (`Passed` · 0 Failed · 0 Skipped)
- [x] `code-reviewer` `PASS` — 0 Blocker · 0 Major (4 جولات مراجعة: PASS · إصلاحات · FAIL #4 · PASS · قاعدة الإلغاء: PASS — 0 Blocker · 0 Major · 3 Minor أُصلح 1؛ الأمان `0/0/0`)
- [x] اختبار المالك اليدوي (2026-12-26 — ✅ 16/16)
- اختبار المالك اليدوي: ✅ مقبول — 16/16 (2026-12-26)

> **ملاحظة مؤرخة — تحديث GX-IDENTITY (2026-12-27):** محرر الشراء يُسند المورد الافتراضي بمعرّفه الحقيقي (1) للنقدي ويعرض حقل رقم المورد · يُمسح الافتراضي عند «آجل/مختلط» ويُعاد للنقدي · تعديل يدوي سابق على بند المورد: لا بند في `MANUAL-CHECKLIST.md` أعلاه يخصّ المورد الافتراضي (اكتُفي بفحص `ResetForm` في `ISS-027`) — يُفحص الآن في `docs/QUALITY/MODULES/GX-IDENTITY/MANUAL-CHECKLIST.md` الخطوات 8–9 (`ISS-070` · `ISS-076` · `RULE-N264`).
