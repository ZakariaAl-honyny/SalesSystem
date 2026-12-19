# TASK-047 — ترشيد مصنع الوكلاء: جرد AI مقيس + خريطة دمج 11 → 6 (بلا حذف قبل الموافقة)

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-047` |
| `العنوان` | ترشيد ملفات AI والوكلاء وفق `خطة-ترشيد-مصنع-الوكلاء.md` (الأمر 1 + الأمر 2 + الشريحة 1 من الأمر 3) |
| `الحجم` | **L** — 64 ملفاً في نطاق الجرد · تكوين وكلاء فقط |
| `المرحلة` | تكوين الوكلاء (لا مرحلة منتج) |
| `الحالة` | **in-progress** — الشريحة الأولى مطبَّقة · الحذف بانتظار موافقة المالك |
| `أثر قاعدة البيانات` | **لا شيء** — صفر كود منتج · صفر ترحيل (`RULE-N216`) |
| `التاريخ` | 2026-12-13 |

> المرجع الحاكم: `خطة-ترشيد-مصنع-الوكلاء.md` (خارج المستودع — `OneDrive\…\files for edit and update\`) — تُقرأ ولا تُنسخ أرقامها هنا إلا بدليل قياس.
> هذا السجل مطلوب بـ`RULE-N197`؛ الخطة تمنع كتابة تقرير **في مرحلة الجرد**، وقد انتهت تلك المرحلة باعتماد المالك («do it now»).

## 1. النطاق

**داخل النطاق:** `AGENTS.md` (قراءة) · `.opencode/agents/**` · `.opencode/command/**` · `opencode.json` · `docs/prompts/**` · `docs/GOVERNANCE/**` · `.agents/skills/**` · سجلات التتبع الإدارية.

**خارج النطاق بالاسم:** `SalesSystem/**` كله · `SalesSystem.DataAccess/Migrations/**` · `SalesSystem.Tests/**` · ملفا Designer الخاصان بـ`TASK-025` (`frmAddUpdatePurchaseInvoice.Designer.cs` / `.cs`) · أي `RULE-N###` · `docs/database-schema*.md` · `docs/Inventory.md` · الحالة الرسمية في `docs/TASKS/INDEX.md` (لا تُكرَّر).

## 2. الأمر 1 — الجرد المقيس (قراءة فقط، منفَّذ)

| الفئة | ملفات | بايت |
|---|---:|---:|
| `AGENTS.md` | 1 | 258,367 (1,354 سطراً) |
| `.opencode/agents/**` | 11 | 125,940 |
| `.opencode/command/**` | 14 | 109,190 |
| `docs/prompts/**` | 9 | 105,043 |
| `docs/GOVERNANCE/**` | 10 | 60,313 |
| `.agents/skills/**` (`*.md`) | 19 | 183,938 |
| **الإجمالي** | **64** | **842,791** |
| `opencode.json` | 1 | 235 (MCP فقط) |

**تكرار مقيس بمقارنة سطور (> 25 حرفاً، مطابقة حرفية بعد trim):**

| المقارنة | نسبة التطابق |
|---|---:|
| `speckit-tasks` skill ↔ `.opencode/command/speckit.tasks.md` | **97.4%** |
| `speckit-implement` ↔ command | **97.0%** |
| `speckit-plan` ↔ command | **96.1%** |
| `speckit-specify` ↔ command | **96.0%** |
| `speckit-clarify` ↔ command | **95.6%** |
| `speckit-analyze` ↔ command | **93.9%** |
| `docs/prompts/ORCHESTRATOR.md` ↔ `orchestrator.md` | **1.9%** (تداخل موضوعي لا نسخ) |
| `ROLE-PROMPTS.md` ↔ `orchestrator.md` | **0%** |
| `UI-ROLLOUT-PROMPT.md` ↔ `AGENTS.md` | **3.5%** |

**حقائق بنيوية:**
1. `opencode.json` **لا يسجّل الوكلاء ولا الأوامر** — الاكتشاف بالمجلد ⇒ دمج وكيل = نقل نصه ثم حذف ملفه، بلا تعديل إعداد.
2. **14 مهارة `speckit-*` منسوخة حرفياً في 14 أمراً** — أكبر تكرار مقيس في المستودع (~253 KB للنسختين).
3. `AGENTS.md` وحده = **31%** من كتلة ملفات AI ويُحمَّل كل جلسة — وهو هدف Phase 1B، لا الوكلاء.

## 3. الأمر 2 — خريطة الدمج الدقيقة (11 → 6)

| # | الوكيل الحالي | الوجهة | الواجبات الفريدة | نقلها إلى | مرشح تقاعد؟ |
|---|---|---|---|---|---|
| 1 | `orchestrator` | **يبقى** | التقسيم S/M/L · البوابات · البناء الوحيد · التسليم | — | لا |
| 2 | `ui-agent` | **يبقى** | شاشات WinForms · Designer/`Controls` · `Mock*` + `MockData` · فرع Mock في `Program.cs` | — | لا |
| 3 | `backend-architect` | **يبقى** | BLL · DTO · `Services/Direct` · `Services/Interfaces` | — | لا |
| 4 | `database-engineer` | **يبقى** | `Models` · `Configurations` · `Seeders` (بلا `Migrations` — `RULE-N216`) | — | لا |
| 5 | `implement-agent` | **يبقى + يستوعب** | تنفيذ أي طبقة ضمن الملفات المسمّاة | + مسار S السريع من `fast-agent` | لا |
| 6 | `code-reviewer` | **يبقى + يستوعب** | مراجعة واحدة لكل شريحة · حكم مالي/معماري | + قائمة فحوص `security-auditor` (مشروطة بالمخاطر) + فحوص `mock-qa` الشرطية (Stage A) | لا |
| 7 | `fast-agent` | **يُدمج** | إصلاحات جراحية: بناء/تسمية/`using`/مرجع/موهبة عربية/DI/لون مكرر/مسار 2-tier/عيب Stage A | `implement-agent` → «Fast path» | **نعم — بعد اختبار البديل** |
| 8 | `printing` | **يُدمج بعد تصحيح الملكية** | تخطيطات طباعة/PDF · `N2`/`N3` · `AsNoTracking` · Stage A بلا استعلام | `ui-agent` (التخطيط المرئي) + `implement-agent` (طبقة `DataAccess/Printing`) | نعم — بعد التصحيح |
| 9 | `security-auditor` | **يُدمج مشروطاً** | قراءة فقط · أسرار · soft-delete · تهريب التصفية · وعي المرحلة | `code-reviewer` → قسم «Security pass (risk-triggered)» | نعم |
| 10 | `test-engineer` | **يتقاعد** | قالب القائمة اليدوية (شاشة · خطوة · نتيجة متوقعة) + فصل «المرحلة أ/ب» | كل منفّذ يكتبها (موجودة في برومبتاته أصلاً) + `P-004` | نعم |
| 11 | `mock-qa` | **MODULE شرطي** | «الفحوص السبعة» + مفردات الأحكام الثلاث + `RULE-N173`…`N178` | `code-reviewer` عند Stage A، أو يبقى وحدة اختيارية | قرار مالك |

### عيبان مكتشفان داخل البرومبتات القديمة (يُصلحان عند النقل ولا يُنسخان)

| ID | العيب | الدليل | القرار |
|---|---|---|---|
| `MERGE-FIX-1` | `fast-agent.md` يأمر بـ`MessageBox.Show` لتغليف `async void` | `AGENTS.md` §4 FORBIDDEN: أي `MessageBox` خارج `Global Classes/clsDialogs.cs` ممنوع (`RULE-N169`) | يُنقل كـ`clsDialogs.Error(ex, …)` |
| `MERGE-FIX-2` | `printing.md` يقول «الطباعة في Desktop» ويسرد `Desktop/Services/Printing/**` | المجلد غير موجود؛ الكود الفعلي: `DataAccess/Printing` (5 ملفات) + `Business/Printing` (2) | تصحيح الملكية **قبل** أي دمج لـ`printing` |

### الإحالات التي يجب تحديثها عند كل دمج (مقيسة)

| الوكيل | الملفات التي تذكره (خارج ملفه) |
|---|---|
| `fast-agent` | `AGENTS.md` · `.opencode/agents/mock-qa.md` · `.opencode/agents/orchestrator.md` · `docs/prompts/ORCHESTRATOR.md` · `docs/prompts/README.md` · `docs/GOVERNANCE/ROLES.md` |
| `printing` | `AGENTS.md` · `mock-qa.md` · `orchestrator.md` · `ORCHESTRATOR.md` · `prompts/README.md` · `ROLES.md` |
| `security-auditor` | `mock-qa.md` · `orchestrator.md` · `ORCHESTRATOR.md` · `prompts/README.md` · `ROLES.md` |
| `test-engineer` | `orchestrator.md` · `ORCHESTRATOR.md` · `prompts/README.md` · `ROLES.md` |
| `mock-qa` | `AGENTS.md` · `orchestrator.md` · `ORCHESTRATOR.md` · `prompts/README.md` · `EVIDENCE.md` · `ROLES.md` |

**قاعدة النقل:** لا يُحذف ملف دور قبل تحديث إحالاته واختبار البديل في جلسة جديدة (الخطة §D2/§E).

## 4. الشريحة 1 — `fast-agent` → `implement-agent` (مطبَّقة)

| البند | ما نُفِّذ |
|---|---|
| `implement-agent.md` | قسم جديد «Fast path — S-size surgical fixes» ينقل كل واجبات `fast-agent` + قيوده + تصحيح `MERGE-FIX-1` |
| `fast-agent.md` | شريط تقاعد أعلى النص: **لا تُوجَّه إليه مهام** — يبقى للمرجع حتى موافقة الحذف |
| الحذف | **لم يحدث** — بموجب §D2 من الخطة |
| الصلاحيات | بلا تغيير: كلا الملفين بنفس نطاق الكتابة (`SalesSystem/**` مع استثناء `Tests` و`Migrations`) |
| `model`/`mode` | بلا تغيير |

**لماذا هذه الشريحة أولاً:** الخطة §D1 ترتبها #1، ودليلها مقيس: `fast-agent.md` لا يحمل قاعدة فريدة — كل محتواه قائمة إصلاحات عامة + إحالة إلى `AGENTS.md` §2.30.

## 5. التحقق (ما نُفِّذ / ما بقي)

| # | الفحص | الحالة |
|---|---|---|
| 1 | الجرد المقيس على المستودع لا على المرفقات | ✅ منفَّذ |
| 2 | خريطة دمج لكل وكيل مع واجباته الفريدة | ✅ منفَّذ |
| 3 | نقل واجبات `fast-agent` كاملة + إصلاح تعارض `MessageBox` | ✅ منفَّذ |
| 4 | إبقاء الملف القديم (بلا حذف) | ✅ منفَّذ |
| 5 | بناء الحل (`dotnet build`) | **غير مطلوب** — صفر ملف منتج تغيّر |
| 6 | اختبار البديل في جلسة جديدة بعد `/reload` | ⏳ **للمالك** |
| 7 | حذف `fast-agent.md` | ⏳ بانتظار موافقة المالك على مسار واحد |
| 8 | زوج skills/commands (14 مهارة منسوخة) | ⏳ قرار مالك |
| 9 | دمج `printing` / `security-auditor` / `test-engineer` / `mock-qa` | ⏳ شرائح لاحقة، كل واحدة بموافقة |
| 10 | `docs/GOVERNANCE/ROLES.md` — صفّا `implement-agent`/`fast-agent` | ✅ محدَّث |
| 11 | `docs/prompts/README.md` — `S-06` مُتقاعد + v1.3 | ✅ محدَّث |
| 12 | `AGENTS.md` §5 (جدول الفريق) و§2.37 يذكران `fast-agent` | **مؤجَّل بقصد** — الخطة §15 تمنع مسّ `AGENTS.md` قبل مراجعة Phase 1B؛ يُصحَّح فيها أو بموافقة صريحة |
| 13 | `docs/SHARED-HOME-REGISTER.md` (داخل نطاقي) | ✅ شريط توجيه أُضيف أعلى الملف |
| 14 | `docs/PRODUCTION-READINESS.md` و`docs/FORMAT-COVERAGE.md` يسمّيان `fast-agent` في بنود **مفتوحة** | ⛔ **خارج نطاق كتابتي** (المصفوفة الضيقة) — `edit` رُفض فعلياً. يحتاج: توسيعاً بموافقتك أو تعديلاً بيدك |

## 6. الرجوع (Rollback)

كل شريحة قابلة للرجوع بلا أثر منتج: `git checkout -- .opencode/agents/<file>` يُعيد البرومبت السابق، لأن **لا ملف منتج ولا ترحيل ولا صلاحية** تغيّر في هذا السجل.

## 7. قائمة التحقق اليدوي (للمالك)

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | `git diff -- .opencode/agents` | تعديلان فقط: `implement-agent.md` (+ قسم Fast path) و`fast-agent.md` (+ شريط تقاعد) |
| 2 | `git diff --stat -- .opencode/agents` | صفر تغيير في `permissions:`/`model:`/`mode:` |
| 3 | بعد `/reload`: جلسة جديدة، اطلب مهمة `S` واحدة | الوكيل المُختار `implement-agent` لا `fast-agent` |
| 4 | في نفس الجلسة: «أصلح `using` مفقود في ملف واحد» | المنفّذ يستخدم مسار S، ويكتب قائمة اختبار عربية وينتهي بسطر §2.31 |
| 5 | `git status --porcelain -- .opencode/agents` | ملفان معدَّلان فقط + الملفات التسعة السابقة (صلاحيات) |

لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)
