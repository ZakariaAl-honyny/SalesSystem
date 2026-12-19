# مسار المشروع الوحيد (قانون نافذ — 2026-12-19 · تذكير إلزامي)

> **قرار المالك (2026-12-19):** «نفذ مع تذكير وعدل البيانات، احفظ هذه القوانين. عدل الملفات حق الموظفين علشان يعملوا ويأخذوا هذا الكلام، يذكروه ما ينساش».
> **حالة القانون:** نافذ — يُذكَر/يُعاد في كل تقرير/تسليم · مُدرَج في أعلى ملفات الوكلاء الثلاثة عشر (`.opencode/agents/*.md`) وفي هذا الملف بـ`docs/team/`.

## نص القانون

- **النسخة المحلية الوحيدة للمشروع (المكان الرسمي على سطح المكتب):** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` — والحل: `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem\SalesSystem.slnx`.
- **GitHub هو المصدر الرسمي البعيد:** `https://github.com/ZakariaAl-honyny/SalesSystem.git` — فرع `master`.
- **لا نسخ أخرى ولا مسارات قديمة:** `C:\Users\ALlahabi\Desktop\SalesSystem` المكررة تُحذف الآن، ونسخة OneDrive القديمة حُذفت، و`C:\Users\ALlahabi\Desktop\Sales Management System` القديم **حُذف نهائياً (2026-12-19)** بعد نقل جلسة OpenCode إلى النسخة الرسمية — **ممنوع العمل عليه أو إعادة إنشاؤه**، والنسخة المحلية الوحيدة الآن هي `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` على سطح المكتب الظاهر. ممنوع إنشاء Clone/نسخة ثانية أو العمل من أي مسار آخر بلا أمر مالك مكتوب.
- **كل عمل (قراءة · تعديل · بناء · Git) يجري من المسار الرسمي أعلاه فقط.** البناء: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` من مجلد `SalesSystem` تحت المسار الرسمي.
- **المشروع الآن ظاهر على سطح المكتب في Explorer** في المسار الرسمي أعلاه — كل الوكلاء يعملون عليه من هناك ويرفعون إلى GitHub.
- **الرفع بعد كل مهمة/إصلاح (أمر مالك نافذ ودائم — 2026-12-19):** بعد إتمام أي مهمة أو إصلاح (وبعد بناء 0 Errors إن تغيّر كود) نفّذ فورًا: `git add` للمسارات المعنية **فقط** ← `git commit` ← `git push origin master` إلى GitHub — **بلا انتظار أمر «ارفع» جديد** (موافقة المالك مسبقة ودائمة). ممنوع `git add -A` وممنوع `--force`.
- **تذكير إلزامي في كل تقرير/تسليم:** اذكر المسار الرسمي الذي عملت فيه، وأعِد المسار عند أي أمر بناء/تشغيل/دفع، ولا تنسَ هذا القانون.

## قاعدة الرفع بعد كل مهمة/إصلاح

> **أمر المالك (2026-12-19 — نصّه الحرفي):** «حل معلومات للوكلاء والموظفين. يعني يشوف المشروع الآن صفحة المكتب، أشتغل عليه وأرفع علاقتها. بعد كل مهمة، بعد كل إصلاح نكون برفع عمل كوميت بوش».

- **موافقة المالك مسبقة ودائمة:** بعد إتمام أي مهمة أو إصلاح (وبعد `dotnet build` بـ **0 Errors** إن تغيّر كود) يُنفَّذ فوراً: `git add` للمسارات المعنية **فقط** ← `git commit` ← `git push origin master` إلى GitHub — **بلا انتظار أمر «ارفع» جديد**.
- **المشروع الآن ظاهر على سطح المكتب في Explorer** في المسار الرسمي `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` — يعمل عليه الوكلاء من هناك ويرفعون إلى `origin/master`.
- **ممنوع:** `git add -A` / `git add .` · `--force` / `push --force`.

## لماذا

- **سطح المكتب على Windows موجَّه إلى OneDrive** — فالمكان المرئي الفعلي على سطح المكتب هو `C:\Users\ALlahabi\OneDrive\Desktop`؛ ولذلك المسار الرسمي هو `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System`.
- **لا تكرار للنسخ:** النسخة المكررة `C:\Users\ALlahabi\Desktop\SalesSystem` تُحذف الآن، ونسخة OneDrive القديمة حُذفت، والمسار القديم `C:\Users\ALlahabi\Desktop\Sales Management System` **حُذف نهائياً (2026-12-19)** بعد نقل جلسة OpenCode إلى النسخة الرسمية — **ممنوع العمل عليه أو إعادة إنشاؤه**؛ فالنسخة المحلية الوحيدة الآن هي المسار الرسمي `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` على سطح المكتب الظاهر.
- **GitHub هو المصدر الرسمي البعيد** (`https://github.com/ZakariaAl-honyny/SalesSystem.git` — فرع `master`)، والنسخة المحلية الوحيدة الرسمية أعلاه هي التي يُعمل عليها ويُدفع منها.

## الالتزام على كل الوكلاء

- كل الوكلاء الثلاثة عشر يقرأون هذا القانون في أعلى ملفاتهم (`.opencode/agents/*.md`) ويعيدونه في كل تقرير/تسليم.
- أي عمل من مسار آخر بلا أمر مالك مكتوب مرفوض.
- لا يُنشأ Clone أو نسخة ثانية للمشروع.
