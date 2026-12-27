# عيوب المجموعة G7-ADJUSTMENTS-AND-RETURNS

> التفاصيل الكاملة في `docs/QUALITY/ISSUES-REGISTER.md` — يُسجَّل هنا معرّف العيب وملخصه فقط.

| Issue ID | الشاشة | الخطورة | الحالة | اختبار الحماية |
|---|---|---|---|---|
| `ISS-078` | `frmProductMovementReport.cs/.Designer.cs` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-079` | `frmListReturns.cs + frmListInventoryAdjustments.cs` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-080` | `frmListReturns + frmListInventoryAdjustments` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-081` | `Direct*Service` (3) + `Mock*` + BLL | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-082` | `SalesReturnService + PurchaseReturnService + InventoryAdjustmentService` | Blocker | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-083` | `frmAddUpdateInventoryAdjustment.cs` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-084` | `SalesReturnService.cs` | Blocker | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-085` | `InventoryAdjustmentLine + InventoryAdjustmentService + MockInventoryAdjustmentDesktopService + frmAddUpdateInventoryAdjustment` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | `InventoryAdjustmentLineTests` · `InventoryAdjustmentQuantityTests` |
| `ISS-086` | `ReportRepository.GetReturnsReportAsync + MockReportDesktopService` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-087` | `ReportDtos + ReportRepository + MockReportDesktopService + frmReturnsReport + frmDetailedStockLedgerReport + frmProductMovementReport` | Major | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-088` | `frmListInventoryAdjustments.cs` | Minor | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-089` | `frmListInventoryAdjustments.cs` | Minor | `Closed` — ✅ معتمد من المالك (2026-12-27) | — |
| `ISS-090` | شبكات القوائم | Minor | `Deferred` | — |
| `ISS-091` | `SalesReturnService + PurchaseReturnService + PurchaseService + InventoryAdjustmentService + 4 Mock` | Minor | `Deferred` | — |
| `ISS-092` | 4 شاشات قوائم (`_OpenEditor`) | Minor | `Deferred` | — |
| `ISS-093` | `MockInventoryAdjustmentDesktopService` | Minor | `Deferred` | — |
| `ISS-094` | بذور `MockData` (الأصناف 6/7/8 · المرتجع 1002) | Minor | `Deferred` | — |

> **ملاحظة إغلاق (2026-12-27 — بعد اعتماد المالك):** `ISS-078`…`ISS-089` (12 عيباً) حالتها **`Closed`** — ✅ معتمد من المالك (2026-12-27) بعد اختبار `MANUAL-CHECKLIST.md` (10 خطوات) · العيوب المفتوحة في G7 = **`0`** · `ISS-090`…`ISS-094` تبقى `Deferred` كما هي (لا تُغلق).

> **ملاحظة (2026-12-27):** `ISS-078`…`ISS-089` مُصلحة ومُتحقَّق منها بالبناء (`0 Errors`) — حالتها `Fixed` بانتظار اختبار المالك اليدوي (`MANUAL-CHECKLIST.md`) قبل `Closed`. `ISS-090` مؤجَّل بقرار المالك 3أ (2026-12-27) ولا يُغلق. **`ISS-091`…`ISS-094`** وُلدت من مراجعة `code-reviewer` التفاضلية (`PASS WITH NOTES` — 0 Blocker · 0 Major · 2 Minor) وهي `Deferred` (لا تُغلق): `ISS-091` تكرار حكم تاريخ الانتهاء (`RULE-N169`/`N172`) · `ISS-092` توحيد `_OpenEditor` · `ISS-093` نص رفض Mock يخالف BLL · `ISS-094` بذور بلا `ExpiryDate` بانتظار قرار المالك.
