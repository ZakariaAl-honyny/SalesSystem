# مصفوفة التكامل والانحدار بين المجموعات (`REGRESSION-MATRIX`)

> **القاعدة:** عند تعديل مكوّن أو خدمة مشتركة، تُختبر **جميع** المجموعات المتأثرة به في الجدول أدناه — وليس الشاشة التي عُدّلت فقط.

| المكوّن المشترك / العملية | المجموعات المتأثرة (يجب اختبار انحدارها) | مستوى المخاطر |
|---|---|---|
| `UnitOfWork.ExecuteTransactionAsync` (`RULE-N213`) | G4, G5, G6, G7, G8 | **R4 — حرج** |
| `InventoryService` / `FifoAllocationService` (`RULE-N206`..`N217`) | G4, G5, G6, G7, G9 | **R4 — حرج** |
| `InventoryAdjustmentQuantity.SignedDelta` (`RULE-N225`) | G4, G7 | **R4 — حرج** |
| `ProductUnits.Factor` (التحويل والتفكيك الهرمي) | G2, G4, G5, G6, G7 | **R3–R4** |
| `CashBoxService` / أرصدة العملاء والموردين | G3, G5, G6, G8, G9 | **R4 — حرج** |
| `clsDialogs.cs` / `clsInputFeedback.cs` (`USER-MESSAGING-POLICY.md`) | G1–G9 (كل الشاشات) | **R3 — مرتفع** |
| `clsFormat.cs` / `clsValidation.cs` | G1–G9 (كل الشاشات) | **R3 — مرتفع** |
| `Program.cs` (DI / `UseMockData`) | G1–G9 (كل العقود والخدمات) | **R3 — مرتفع** |
| `SalesSystem.Tests` (إضافة/تعديل Helper مشترك) | الاختبارات المرتبطة بجميع المستهلكين | **R3 — مرتفع** |
