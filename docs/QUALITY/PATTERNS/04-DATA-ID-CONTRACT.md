# القسم 04 — المعرّفات والعقود والـDTO والمحاكاة (`ID` · `CONTRACT`)

> **الاستخدام:** اقرأ هذا القسم فقط إذا كان وسم شريحتك يحتوي `ID` أو `CONTRACT` (`RULE-N266`).
> **المجال:** `SalesSystem.DTO/**` · `Business/Services` (الإسقاطات) · `SalesSystem.Desktop/Services/**` · `Helpers/DefaultSelectionHelper.cs`.
> **العدد:** 8 أنماط (`PAT-04-01` … `PAT-04-08`).

| PAT-ID | RULE | النمط (سطر واحد) | أمر الكشف (grep template) | الإصلاح (بيت واحد) | المصدر |
|---|---|---|---|---|---|
| `PAT-04-01` | `RULE-N254` | عمود «الرقم» = المفتاح الأساسي الحقيقي من قاعدة البيانات أولاً (لا مشتق من الترتيب) | `grep -rn -e "RowIndex + 1" -e "LineNo = " -e "RowNum = " -e "LayerNo" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | خاصية `Id`/`ProductId`/`ReferenceId` من الـDTO + عمود المصمّم | `RULE-N254` · `ROUND-FU` §3 |
| `PAT-04-02` | `RULE-N264` | الافتراضي النقدي يُقرأ ويُرسل بمعرّفه الحقيقي (لا `0`) ويُعرض «الاسم (الرقم)» — ويُمسح عند «آجل/مختلط» ويُعاد للنقدي | `grep -n -e "DefaultSelectionHelper" -e "= 0" <screen>.cs` و`grep -rn "ReadDefaultCashCustomerIdAsync" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `DefaultSelectionHelper` | `RULE-N264` · `L-32` · `L-33` |
| `PAT-04-03` | `FU6` · `ISS-087` | `InventoryAdjustmentLineDto` يحمل `ProductId` (والمفاتيح المطلوبة في DTO التقارير: `ProductId`/`ReferenceId`/`ReturnId`/`PartyId`) — المفتاح لا يُسقَط من الاستعلام | `grep -n "ProductId" SalesSystem/SalesSystem.DTO/Responses/InventoryAdjustmentDto.cs` | صف الـDTO + إسقاط الاستعلام/البذرة | `FU6` · `ISS-087` |
| `PAT-04-04` | `FU8` | تقارير المراجع/الأعمار تُسقط `ReferenceId` و`PartyId` وتُظهر عمودَي «رقم المرجع»/«رقم الطرف» | `grep -n -e "ReferenceId" -e "PartyId" SalesSystem/SalesSystem.DTO/ReportDtos.cs` | `ReportDtos` + `ReportRepository` + `ShowKeyColumn` | `FU8` · `ROUND-FU` §3 |
| `PAT-04-05` | `L-33` · `RULE-N264` | هوية المحاكاة = `DbSeeder`: عميل نقدي `1` · مورد افتراضي `1` · مخزن رئيسي `1` · صندوق رئيسي `1` — «المحاكاة = الحقيقة في الهوية» | `grep -n -e "DefaultCashCustomerId" -e "DefaultCashSupplierId" SalesSystem/SalesSystem.Desktop/Services/Mock/MockSettingsDesktopService.cs` | `MockSettingsDesktopService` + `MockData` (قيم `DbSeeder`) | `RULE-N264` · `L-33` |
| `PAT-04-06` | `ISS-087` · `ISS-026` | الإسقاط (`.Select(...)`) لا يُسقط الحقول المفتاحية/الوصفية المعلنة في الـDTO (مثل `ReturnReason`/`Notes`/`InvoiceNo`) | `grep -n -e "InvoiceNo => Id" -e "ReturnReason" SalesSystem/SalesSystem.DataAccess/Repositories/ReportRepository.cs` | استعلام التقرير + `MockReportDesktopService` | `ISS-026` · `ISS-086` · `ISS-087` |
| `PAT-04-07` | `L-17` | أسماء عناصر الواجهة تطابق أعمدة القاعدة/الـDTO (`txtId` · `txtName`) — لا أسماء قديمة (`txtCode`) | `grep -rn "txtCode" SalesSystem/SalesSystem.Desktop/Screens --include=*.Designer.cs` | المصمّم + الكود-behind | `L-17` |
| `PAT-04-08` | `RULE-N254` | رقم المستند الحقيقي (`InvoiceNo`) يُسقط من الاستعلام ولا يُشتق من `Id` | `grep -n "InvoiceNo" SalesSystem/SalesSystem.DTO/ReportDtos.cs` | `ReportDtos` + `ReportRepository` | `ISS-026` · `L-26` |
