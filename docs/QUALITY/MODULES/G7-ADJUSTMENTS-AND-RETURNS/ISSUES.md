# عيوب المجموعة G7-ADJUSTMENTS-AND-RETURNS

> التفاصيل الكاملة في `docs/QUALITY/ISSUES-REGISTER.md` — يُسجَّل هنا معرّف العيب وملخصه فقط.

| Issue ID | الشاشة | الخطورة | الحالة | اختبار الحماية |
|---|---|---|---|---|
| `ISS-078` | `frmProductMovementReport.cs/.Designer.cs` | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-079` | `frmListReturns.cs + frmListInventoryAdjustments.cs` | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-080` | `frmListReturns + frmListInventoryAdjustments` | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-081` | `Direct*Service` (3) + `Mock*` + BLL | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-082` | `SalesReturnService + PurchaseReturnService + InventoryAdjustmentService` | Blocker | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-083` | `frmAddUpdateInventoryAdjustment.cs` | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-084` | `SalesReturnService.cs` | Blocker | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-085` | `InventoryAdjustmentLine + InventoryAdjustmentService + MockInventoryAdjustmentDesktopService + frmAddUpdateInventoryAdjustment` | Major | `Fixed — بانتظار اختبار المالك` | `InventoryAdjustmentLineTests` · `InventoryAdjustmentQuantityTests` |
| `ISS-086` | `ReportRepository.GetReturnsReportAsync + MockReportDesktopService` | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-087` | `ReportDtos + ReportRepository + MockReportDesktopService + frmReturnsReport + frmDetailedStockLedgerReport + frmProductMovementReport` | Major | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-088` | `frmListInventoryAdjustments.cs` | Minor | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-089` | `frmListInventoryAdjustments.cs` | Minor | `Fixed — بانتظار اختبار المالك` | — |
| `ISS-090` | شبكات القوائم | Minor | `Deferred` | — |
| `ISS-091` | `SalesReturnService + PurchaseReturnService + PurchaseService + InventoryAdjustmentService + 4 Mock` | Minor | `Deferred` | — |
| `ISS-092` | 4 شاشات قوائم (`_OpenEditor`) | Minor | `Deferred` | — |
| `ISS-093` | `MockInventoryAdjustmentDesktopService` | Minor | `Deferred` | — |
| `ISS-094` | بذور `MockData` (الأصناف 6/7/8 · المرتجع 1002) | Minor | `Deferred` | — |

> **ملاحظة (2026-12-27):** `ISS-078`…`ISS-089` مُصلحة ومُتحقَّق منها بالبناء (`0 Errors`) — حالتها `Fixed` بانتظار اختبار المالك اليدوي (`MANUAL-CHECKLIST.md`) قبل `Closed`. `ISS-090` مؤجَّل بقرار المالك 3أ (2026-12-27) ولا يُغلق. **`ISS-091`…`ISS-094`** وُلدت من مراجعة `code-reviewer` التفاضلية (`PASS WITH NOTES` — 0 Blocker · 0 Major · 2 Minor) وهي `Deferred` (لا تُغلق): `ISS-091` تكرار حكم تاريخ الانتهاء (`RULE-N169`/`N172`) · `ISS-092` توحيد `_OpenEditor` · `ISS-093` نص رفض Mock يخالف BLL · `ISS-094` بذور بلا `ExpiryDate` بانتظار قرار المالك.
