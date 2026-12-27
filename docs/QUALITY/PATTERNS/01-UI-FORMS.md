# القسم 01 — أنماط الواجهة/النماذج (`UI`)

> **الاستخدام:** اقرأ هذا القسم فقط إذا كان وسم شريحتك يحتوي `UI` (`RULE-N266`).
> **المجال:** `SalesSystem/SalesSystem.Desktop/Screens/**` (المصمّمات والكود-behind). التنقل/الرسائل/الشبكات في أقسامها.
> **العدد:** 9 أنماط (`PAT-01-01` … `PAT-01-09`).

| PAT-ID | RULE | النمط (سطر واحد) | أمر الكشف (grep template) | الإصلاح (بيت واحد) | المصدر |
|---|---|---|---|---|---|
| `PAT-01-01` | `FU2` | حقل كمية/عدد لا يبدأ بصفر «فارغ» — القيمة الافتراضية للمستخدم «1» تمنع حقولاً فارغة تُرفض لاحقاً | `grep -n "Value = new decimal(new int\[\] { 0, 0, 0, 0 })" SalesSystem/SalesSystem.Desktop/Screens/**/*.Designer.cs` | قيمة افتراضية ≥ 1 في النموذج نفسه (كمية السطر) | `FU2` |
| `PAT-01-02` | `RULE-N60` · `L-22` | خيارات متعارضة (الكل/وارد/صادر) = `RadioButton` داخل `Panel` أب واحد + معالج واحد يتجاهل `Checked == false` — ممنوع `CheckBox`ان متضاربان | `grep -n "RadioButton" SalesSystem/SalesSystem.Desktop/Screens/**/*.Designer.cs` ثم `grep -n "Checked == false) return" <screen>.cs` | `pnlMovementFilter` + 3 `RadioButton` في المصمّم | `L-22` · `ISS-017` |
| `PAT-01-03` | `FU` | حقول القيم/الأرقام تُوسَّط أفقياً (`TextAlign = HorizontalAlignment.Center`) في المصمّم — اتساق القراءة | `grep -rn "TextAlign = HorizontalAlignment.Center" SalesSystem/SalesSystem.Desktop/Screens --include=*.Designer.cs` | خاصية `TextAlign` في `*.Designer.cs` للحقل | `FU` |
| `PAT-01-04` | `L-21` | حقل البحث/التصفية له `PlaceholderText` عربي وصفي يذكر الأعمدة الفعلية ومقتضب (≤ ≈48 حرفاً) — لا «اكتب قيمة التصفية...» | `grep -rn "PlaceholderText" SalesSystem/SalesSystem.Desktop/Screens --include=*.Designer.cs` | خاصية `PlaceholderText` في المصمّم | `L-21` · `ISS-016` · `ISS-024` |
| `PAT-01-05` | `L-05` · `RULE-N264` | حقل رقم المعرّف (`txtId`/`txt<Entity>Id`) للقراءة فقط: `Enabled=false` + `ReadOnly=true` + `BackColor = SystemColors.Control` + `TabStop=false` | `grep -n -e "txt.*Id.Enabled" -e "txt.*Id.ReadOnly" -e "SystemColors.Control" <screen>.Designer.cs` | المصمّم + `DefaultSelectionHelper` لعرض «الاسم (الرقم)» | `L-05` · `L-17` · `ISS-009` · `ISS-012` |
| `PAT-01-06` | `RULE-N134` · `RULE-N140` | المصمّم = التشغيل: ألوان العناصر الدائمة حرفية بقيم `GreenThemeHelper` — ممنوع لون افتراضي رمادي أو `UseVisualStyleBackColor = true` | `grep -n "SystemColors.Control" <screen>.Designer.cs` (المسموح: حقول المعرّف فقط) و`grep -n "UseVisualStyleBackColor = true" <screen>.Designer.cs` | قيم الثيم في المصمّم + `GreenThemeHelper` وقت التشغيل | `RULE-N134` · `RULE-N141` |
| `PAT-01-07` | `L-16` | الحقل التابع لخيار نعم/لا يُفعَّل/يُعطَّل حيّاً مع تغيير اللون وتصفير القيمة عند التعطيل | `grep -n "CheckedChanged" <screen>.cs` (لملف `cmbTrackExpiry`/المفتاح المماثل) | معالج واحد في الشاشة يضبط `Enabled` + اللون | `L-16` |
| `PAT-01-08` | `L-11` · `RULE-N154` | لا تلوين محلي لحالة `Enabled` (زر/حقل) — البيت الواحد `KeyboardHelper.WireButtonDisabledVisual` + `GreenThemeHelper` | `grep -n -e "WireButtonDisabledVisual" -e "DisabledBack" <screen>.cs` (غياب الأول = مخالفة) | `KeyboardHelper.WireButtonDisabledVisual` | `L-11` · `RULE-N154` |
| `PAT-01-09` | `L-06` · `L-17` | تسميات عربية واضحة للمستخدم العادي وأسماء الحقول تطابق أعمدة القاعدة (`txtId` لا `txtCode`) | `grep -rn "txtCode" SalesSystem/SalesSystem.Desktop/Screens --include=*.Designer.cs` | المصمّم (تسمية/اسم العنصر) | `L-06` · `L-17` |
