# القسم 02 — لوحة المفاتيح و`Enter`/`Esc` (`ENTER` · `KEYBOARD`)

> **الاستخدام:** اقرأ هذا القسم فقط إذا كان وسم شريحتك يحتوي `ENTER` أو `KEYBOARD` (`RULE-N266`).
> **المجال:** `SalesSystem/SalesSystem.Desktop/Screens/**` + البيت الواحد `Helpers/KeyboardHelper.cs` و`Helpers/ProductEntryHelper.cs`.
> **العدد:** 10 أنماط (`PAT-02-01` … `PAT-02-10`).

| PAT-ID | RULE | النمط (سطر واحد) | أمر الكشف (grep template) | الإصلاح (بيت واحد) | المصدر |
|---|---|---|---|---|---|
| `PAT-02-01` | `L-29` · `RULE-N153` | شاشة قائمة/مستند تضبط `AcceptButton` ⇒ تستدعي النسخة الثنائية `KeyboardHelper.WireEnterAsTab(scope, primaryButton)` — `WireEnterAsTab(this)` الأحادية مع `AcceptButton` يبتلع `Enter` فينفّذ الزر الأساسي | `grep -rn "WireEnterAsTab(this)" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `KeyboardHelper.WireEnterAsTab(scope, primaryButton)` | `L-29` · `ROUND-FU` |
| `PAT-02-02` | `RULE-N193` | `Enter` يُعلَن مفتاح إدخال في `PreviewKeyDown` على الحقل **وعلى أبنائه الداخلية** (لـ`NumericUpDown`/`ComboBox`) وإلا ابتلعه `AcceptButton` | `grep -n "PreviewKeyDown" SalesSystem/SalesSystem.Desktop/Helpers/KeyboardHelper.cs` | `KeyboardHelper.DeclareEnterAsInputKey` | `RULE-N193` |
| `PAT-02-03` | `RULE-N147` | `Enter` = الزر الأساسي للوضع الحالي: `KeyboardHelper.WireModeEnter(this, _PrimaryActionButton)` + `AcceptButton` متزامن مع الوضع | `grep -n "WireModeEnter" <screen>.cs` | `KeyboardHelper.WireModeEnter` | `RULE-N147` |
| `PAT-02-04` | `FU2`/`FU9` | زر يمثّل **محطة** في سلسلة `Enter` (مثل «اختيار صنف») يُعلَن عبر `KeyboardHelper.WireEnterStop(btn)` فيدخل موضعه بترتيب العرض وينفّذ نفسه بـ`Enter` | `grep -rn "WireEnterStop" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `KeyboardHelper.WireEnterStop` | `FU2`/`FU9` · `KeyboardHelper` |
| `PAT-02-05` | `RULE-N194` | الحقل المطلوب الفارغ يحجب `Enter` — الحكم من `RequiredFieldHelper.BlocksEnterNavigation` داخل `KeyboardHelper` فقط؛ الشاشة **لا** تستدعيه ولا تحكم «فارغ» بنفسها | `grep -rn "BlocksEnterNavigation" SalesSystem/SalesSystem.Desktop/Screens --include=*.cs` | `RequiredFieldHelper.BlocksEnterNavigation` | `RULE-N194` · `PILOT-14` |
| `PAT-02-06` | `RULE-N153` | `Enter` داخل شبكة السطور لا يُرحّل/يحفظ المستند — `_PrimaryActionButton()` تُعيد `null` عند `ContainsFocus`/`IsCurrentCellInEditMode` للشبكة | `grep -n -e "ContainsFocus" -e "IsCurrentCellInEditMode" <screen>.cs` | `_PrimaryActionButton` في الشاشة (نطاق الأسطر) | `RULE-N153` |
| `PAT-02-07` | `FU` | `Enter` على `RadioButton` يثبّته (`Checked = true` فيُطلق `CheckedChanged`) ثم ينتقل للحقل التالي — بلا تنقّل بين أزرار المجموعة | `grep -n "ctrl is RadioButton" SalesSystem/SalesSystem.Desktop/Helpers/KeyboardHelper.cs` | `KeyboardHelper` (البيت الواحد) | `FU` · `L-22` |
| `PAT-02-08` | `FU3` · `RULE-N42` | `Esc` في حقل الباركود: الحقل فيه نص ⇒ تفريغ فقط · الحقل فارغ ⇒ إغلاق الشاشة | `grep -n "TryClearOnEscape" <screen>.cs` | `ProductEntryHelper.TryClearOnEscape` | `FU3` · `ROUND-FU` §2 |
| `PAT-02-09` | `FU` | `Shift+Enter` / `Ctrl+Enter` لا يُشغّلان بحث الباركود (تعديل/سطر جديد) | `grep -n "ModifierKeys" SalesSystem/SalesSystem.Desktop/Helpers/ProductEntryHelper.cs` | `ProductEntryHelper` (البيت الواحد) | `FU` · `ROUND-FU` §2 |
| `PAT-02-10` | `ISS-088` (`G7`) | `Esc` في شاشة قائمة يميّز: داخل نطاق التصفية ⇒ مسح التصفية · خارجها ⇒ إغلاق | `grep -n "_GlobalEscape" <screen>.cs` | `_GlobalEscape` في الشاشة (نمط `frmListInventoryAdjustments`) | `ISS-088` |
