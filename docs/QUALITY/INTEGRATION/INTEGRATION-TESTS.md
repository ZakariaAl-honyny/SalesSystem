# اختبارات التكامل بين الوحدات (`INTEGRATION-TESTS`)

> **المرجع:** `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` · كود الاختبارات الآلية يعيش في `SalesSystem/SalesSystem.Tests/`.

| Test ID | السيناريو المتكامل | المجموعات | النوع | آخر نتيجة |
|---|---|---|---|---|
| `TC-INT-001` | شراء ← زيادة مخزون ودفعة (`ExpiryDate`) ← تقرير رصيد المخزون | G4 ↔ G5 | Integration | Not Run |
| `TC-INT-002` | بيع ← خصم FIFO/FEFO وتكلفة وربح ← تقرير المبيعات والربحية | G4 ↔ G6 | Integration | Not Run |
| `TC-INT-003` | مرتجع بيع/شراء ← عكس مخزون ودفعة ورصيد | G4 ↔ G5 ↔ G6 ↔ G7 | Integration | Not Run |
| `TC-INT-004` | تسوية مخزون (`Actual - Expected`) ← تطابق `WarehouseStocks == SUM(Batches)` | G4 ↔ G7 | Integration | Not Run |
| `TC-INT-005` | سند قبض/صرف ← أثر رصيد العميل/المورد والصندوق والإقفال اليومي | G3 ↔ G5 ↔ G6 ↔ G8 | Integration | Not Run |
