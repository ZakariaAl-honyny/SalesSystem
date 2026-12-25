# منظومة الجودة التراكمية (`docs/QUALITY/`)

> **المرجع الرسمي للسياسة:** `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`  
> **كود الاختبارات الآلية:** `SalesSystem/SalesSystem.Tests/` (`net8.0` · xUnit) فقط — لا توضع أكواد اختبارات داخل `docs/`.

## محتويات المجلد

| المسار | الغرض |
|---|---|
| `OVERVIEW/QUALITY-STATUS.md` | لوحة الحالة الحية للمجموعات `G1`–`G9` والإصدار الحالي |
| `ISSUES-REGISTER.md` | سجل العيوب الدائم التراكمي (لا يُحذف العيب المغلق) |
| `TEST-CASES-REGISTER.md` | سجل حالات الاختبار الدائم وربطها بكود `SalesSystem.Tests/` |
| `MODULES/G1-*` … `G9-*` | كل مجموعة تضم: `SLICE-CARD.md` + `ISSUES.md` + `TESTS.md` + `MANUAL-CHECKLIST.md` |
| `INTEGRATION/` | `REGRESSION-MATRIX.md` + `INTEGRATION-TESTS.md` + `CROSS-MODULE-ISSUES.md` |
| `TEMPLATES/` | قوالب جاهزة لبطاقة العيب، حالة الاختبار، قائمة الاختبار اليدوي للمالك، وجاهزية الإصدار |
| `RELEASES/` | `REL-001-MVP.md` + `RELEASE-APPROVAL.md` |

## قواعد تشغيلية ثابتة

1. **نطاق MVP فقط:** لا تُنشأ مجلدات أو ملفات فارغة لوحدات مستقبلية (محاسبة/بنوك) قبل دخولها نطاق التطوير المعتمد.
2. **منع التكرار:** لكل عيب `Issue ID` واحد في `ISSUES-REGISTER.md`؛ البطاقات وتقارير الإصدار تشير بالمعرّف فقط.
3. **الاحتفاظ بالتاريخ:** الاختبار الذي يُستبدل يُوسم `Deprecated` مع السبب والتاريخ ولا يُحذف بصمت.
4. **اختبار الواجهة:** المالك وحده يفتح WinForms وينفذ قائمة الاختبار اليدوي.
