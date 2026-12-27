# القسم 05 — شبكات البيانات والعرض (`GRID`)

> **الاستخدام:** اقرأ هذا القسم فقط إذا كان وسم شريحتك يحتوي `GRID` (`RULE-N266`).
> **المجال:** `SalesSystem/SalesSystem.Desktop/Screens/**` (مصمّمات وكود-behind الشبكات) + `Helpers/GridRowHelper.cs` + `Helpers/ReportUiStandardizer.cs`.
> **العدد:** 9 أنماط (`PAT-05-01` … `PAT-05-09`).

| PAT-ID | RULE | النمط (سطر واحد) | أمر الكشف (grep template) | الإصلاح (بيت واحد) | المصدر |
|---|---|---|---|---|---|
| `PAT-05-01` | `RULE-N179` | ممنوع `Cells["<اسم حقل منطقي>"]` — القراءة بالاسم المنطقي عبر `GridRowHelper` فقط (النصي يطابق `Name` لا `DataPropertyName`) | `grep -rn 'Cells\["' SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `GridRowHelper.Cell/GetBool/TryGetInt/GetDecimal` | `RULE-N179` · `L-01` |
| `PAT-05-02` | `RULE-N254` | لا ترقيم وهمي (`RowIndex + 1` · `LineNo = i + 1` · `RowNum = ++rowNumber` · `LayerNo` تسلسلي) — الرقم = `Id`/`ProductId` من القاعدة | `grep -rn -e "RowIndex + 1" -e "RowNumber()" -e "colRowNum" -e "colLineNo" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `Id` من الـDTO + عمود «الرقم» في المصمّم | `RULE-N254` · `ROUND-FU` §3 |
| `PAT-05-03` | `L-20` · `RULE-N254` | رؤوس الأعمدة عربية دائماً + مفاتيح التقارير تُعرض عبر `ShowKeyColumn` (البيت الواحد) | `grep -rn 'HeaderText = "[A-Za-z]' SalesSystem/SalesSystem.Desktop/Screens --include=*.Designer.cs` و`grep -rn "ShowKeyColumn" SalesSystem/SalesSystem.Desktop/Screens/Reports --include=*.cs` | `ReportUiStandardizer.ShowKeyColumn` + `HeaderText` في المصمّم | `L-20` · `G7` · `ROUND-FU` §3 |
| `PAT-05-04` | `G7 M1` | `AutoGenerateColumns = false` يستلزم أن لكل عمود `DataPropertyName` مطابقاً لحقل موجود في الـDTO — العمود الميت (بلا حقل/بلا تعبئة) يُعزل أو يُصحَّح | `grep -n "DataPropertyName" <screen>.Designer.cs` | مصمّم الشبكة + الـDTO/الإسقاط | `G7 M1` |
| `PAT-05-05` | `§10.1` | امسح الشبكة (`Rows.Clear()`/`Items.Clear()`) قبل فحص `IsSuccess` عند فشل التحميل (لا تُبقي بيانات قديمة) | `grep -n -e "Rows.Clear()" -e "DataSource = null" <screen>.cs` | معالج التحميل في الشاشة | `ROUND-FU` · `§10.1` |
| `PAT-05-06` | `FU5` | بعد إعادة الربط (تحديث/تصفية) حافظ على السطر المحدد بالمعرّف (`SelectedRows`/`ClearSelection` بوعي) | `grep -n "ClearSelection" <screen>.cs` | معالج التحديد في الشاشة | `FU5` |
| `PAT-05-07` | `RULE-N179` | لا ألوان أسطر/حالات محلية — ترميم السطر واللون غير النشط عبر `GridRowHelper.ApplyInactiveRowStyle` | `grep -rn -e "MistyRose" -e "DarkRed" -e "LemonChiffon" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `GridRowHelper.ApplyInactiveRowStyle` | `RULE-N179` · `RULE-N154` |
| `PAT-05-08` | `RULE-N22` · `RULE-N22a` | الشبكات `ReadOnly=true` + `AllowUserToAddRows=false` + `SelectionMode=FullRowSelect` — الاستثناءان الموثّقان فقط `dgvItems` (فاتورة البيع) و`dgvCart` (`frmPOS`) | `grep -rn "AllowUserToAddRows = true" SalesSystem/SalesSystem.Desktop/Screens --include=*.Designer.cs` | مصمّم الشبكة | `RULE-N22` · `RULE-N22a` |
| `PAT-05-09` | `RULE-N254` | عمود «الرقم» هو الأول من اليمين في `Columns.AddRange` (أو «رقم الصنف»/«رقم السطر» في شبكات السطور) مع عرض ~55–70 وتوسيط | `grep -n "Columns.AddRange" <screen>.Designer.cs` | مصمّم الشبكة | `RULE-N254` · `FU` | 
