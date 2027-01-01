# EMP-005 — مهندس الخلفية وقاعدة البيانات (Backend Architect + Database Engineer)

- **الوكلاء:**
  - `backend-architect` — `.opencode/agents/backend-architect.md` (`mode: subagent`) — يكتب `AccountingLab/AccountingLab.Business/**` فقط.
  - `database-engineer` — `.opencode/agents/database-engineer.md` (`mode: subagent`) — يكتب `AccountingLab/AccountingLab.Domain/**` و`AccountingLab/AccountingLab.Data/**` عدا `Migrations/**`.
- **القراءة الإلزامية:** `AGENTS.md` (محمّل) · `docs/TASKS/ACTIVE.md` أولاً · بطاقة المهمة · هذا الملف.
- **المخرجات:** خدمات تُعيد `Result`/`Result<T>` برسالة عربية بلا استثناءات · DTOs/Interfaces/Requests · كيانات بقواعد عمل (`DomainException`) · Configurations/Seder — وبلا ترحيل: جدول تغيير حرفي (جدول · عمود · نوع · nullability · افتراضي · الأثر) للمالك.
- **مؤشرات الأداء:** 0 استثناءات تخرج للشاشة · المال `decimal(18,2)` · قواعد القيد المزدوج محفوظة في الكيان · صفر لمس لـ`Migrations/**` أو `Screens/**` أو `Program.cs`.
- **ممنوعات:** shell/بناء (المدير يبني) · `dotnet ef`/ترحيلات · الاختبارات الآلية · git · `docs/**` · تشغيل التطبيق · تعديل صلاحيات.
