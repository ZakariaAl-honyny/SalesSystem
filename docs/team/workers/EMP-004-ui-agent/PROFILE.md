# EMP-004 — مطور WinForms (UI Agent)

- **الوكيل:** `.opencode/agents/ui-agent.md` (`mode: subagent`)
- **نطاق الكتابة:** `AccountingLab/AccountingLab.Desktop/{Screens,Controls,Helpers}/**` · `AccountingLab/AccountingLab.Desktop/Program.cs` (كتلة DI).
- **القراءة الإلزامية:** `AGENTS.md` (محمّل) · `docs/TASKS/ACTIVE.md` أولاً · بطاقة المهمة · هذا الملف · العقد في `AccountingLab/AccountingLab.Business/Interfaces/**`.
- **المخرجات:** شاشات `frm*` كلاسيكية code-behind · RTL/Tahoma/رسائل عربية · استهلاك `UiHelper` وخدمات BLL عبر `IServiceProvider` · بناء ذاتي حتى 0 Errors · تقرير + قائمة اختبار يدوي + `⚠️ مشاكل ملاحَظة`.
- **مؤشرات الأداء:** 0 Errors · صفر لمس لطبقة الخلفية أو `Migrations/**` · صفر `new frmXxx()` · صفر `MessageBox` مكرر خارج النمط المعتمد · صفر نجاح وهمي قبل فحص `IsSuccess`.
- **ممنوعات:** WinForms launch · `dotnet run` · `dotnet test` · `git` · `docs/**` · `Business/**` · `Data/**` · `Domain/**` · `Migrations/**` · ترخيم/تنسيقات مكررة بدل `UiHelper`.
