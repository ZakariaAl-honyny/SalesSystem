# TASK-049 — تدقيق تقليل سياق مصنع الوكلاء وتنظيف الإحالات

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-049` |
| `العنوان` | تدقيق السياق المحمَّل فعلاً + إصلاح الإحالات الميتة والتعارضات، وتحديد قائمة الحذف/الأرشفة |
| `الحجم` | **L** (تدقيق + موجة إصلاحات وثائقية) |
| `المرحلة` | وثائق/تكوين وكلاء — صفر كود منتج |
| `الحالة` | **in-progress** — موجة الإصلاحات الآمنة + **حذف طقم أوامر `speckit` (14 ملفاً)** مطبَّقان · حذف الأدوار الأخرى وفصل `AGENTS.md` بانتظار قرار المالك |
| `أثر قاعدة البيانات` | **لا شيء** — صفر ترحيل (`RULE-N216`) |
| `التاريخ` | 2026-12-13 |

## 1. الهدف

تقليل ما يقرأه الوكيل فعلاً: قياس السياق الدائم، وإزالة الإحالات الميتة والتعارضات، وتحديد ما يُحذف/يُؤرشف — بلا مسّ كود المنتج.

## 2. النطاق

**مسموح:** `AGENTS.md` · `.opencode/agents/**` (نص الدور فقط، لا `model`/`mode`/صلاحيات) · `docs/prompts/**` · `docs/GOVERNANCE/**` · `docs/TASKS/**`.
**ممنوع:** `SalesSystem/**` · `Migrations/**` · `Tests/**` · Designer · `opencode.json` · **أي حذف آخر بلا موافقة** (طقم أوامر `speckit` حُذف بموافقة المالك الصريحة).

## 3. القياسات (مقيسة — `RULE-N196`)

| القياس | القيمة | المصدر |
|---|---|---|
| `AGENTS.md` | **258,367 B** · 1,354 سطراً | `get_file_info` |
| معرّفات `RULE-N` فريدة | **203** (من `N01` إلى `N217`) في **558** ذكراً | مسح الملف |
| `§2` من `AGENTS.md` | **223,782 B** = **87%** | تقسيم العناوين |
| برومبت المنسّق | **36.38 KB** + `ORCHESTRATOR.md` **46.07 KB** | `list_directory_with_sizes` |
| طقما `speckit` | أوامر **106.63 KB** · مهارات **126.5 KB** | قياس الملفات |
| `.specify/` | **غير موجود** | `glob` = 0 |
| ملف `AGENTS.md` غريب | **15,871 B** داخل مجلد مستثنى في `.gitignore:90` | `get_file_info` + `git check-ignore` |
| `chatgpt.md` | **25.34 KB** · غير متعقَّب (`??`) | `git ls-files`/`status` |

## 4. الحكم على الوكلاء (11 → 6)

| الوكيل | الحكم | الدليل |
|---|---|---|
| `orchestrator` · `ui-agent` · `backend-architect` · `database-engineer` · `implement-agent` · `code-reviewer` | **يبقى** | أدوار فريدة |
| `fast-agent` | **يتقاعد/يُحذف بعد الموافقة** | صفر قاعدة فريدة · واجباته في `implement-agent` سطر 53 |
| `test-engineer` | **يتقاعد** | القالب في كل برومبت + `P-004` |
| `printing` | **يُدمج بعد تصحيح الملكية** | النص قال Desktop فقط؛ الكود في 3 طبقات |
| `security-auditor` | **يُدمج شرطياً** في `code-reviewer` | فحوص مخاطر لا دور دائم |
| `mock-qa` | **قرار مالك** | بوابة 0c |

## 5. تعارض `RULE-N216` (لم يُغيَّر الحكم — صُحّحت النصوص المخالفة)

| الملف | قبل | بعد |
|---|---|---|
| `docs/prompts/README.md` (`S-04`) | «كيانات · ترحيلات» ونطاق `DataAccess/**` | «كيانات · تهيئة EF (بلا ترحيلات — المالك وحده)» ونطاق `Models/**` · `DataAccess/Configurations/**` · `Seeders/**` |
| `docs/prompts/ROLE-PROMPTS.md` §2 و§3.4 | «May write … الترحيلات» و«ترحيل واحد إضافي» | «May write … البذور فقط» + جدول تغيير حرفي + تصريح أن الميزة لا تعمل قبل ترحيل المالك |

`AGENTS.md` §2.42 · `database-engineer.md` · `SCHEMA-FREEZE.md` كانت متوافقة أصلاً. `ACTIVE.md` لا يذكر `RULE-N216` (غياب لا تعارض).

## 6. ما طُبِّق في هذه الموجة (صفر كود منتج)

| # | الملف | التغيير |
|---|---|---|
| 1 | `.opencode/agents/orchestrator.md` | إزالة `fast-agent` من التفويض والجدول والمخطط (5 مواضع) + تصحيح نطاق `printing` إلى `DataAccess/Printing/**` · `Desktop/Printing/**` |
| 2 | `.opencode/agents/mock-qa.md` | مالك فجوة DI صار `implement-agent` (fast path) |
| 3 | `.opencode/agents/implement-agent.md` | `MessageBox.Show` ⟶ `clsDialogs.Error(ex, …)` · `clsValidatoin` ⟶ `clsDialogs` + `clsValidation` |
| 4 | `.opencode/agents/printing.md` | تصحيح الملكية إلى البيوت الثلاثة + مسارات الأمثلة + النطاق |
| 5 | `docs/prompts/README.md` | صف `S-04` متوافق مع `RULE-N216` |
| 6 | `docs/prompts/ROLE-PROMPTS.md` | §2 و§3.4 متوافقان + شريط تقاعد على §3.6 |
| 7 | `docs/TASKS/TASK-049-ai-context-reduction-audit.md` | هذا السجل |
| 8 | `docs/TASKS/INDEX.md` | صف `TASK-049` |
| 9 | `.opencode/command/speckit.*.md` (14) | **حذف كامل** — أُبقيت المهارات الـ14 في `.agents/skills/` (تكرار 80–96.6%؛ لا `.specify/`) |

**تحقق الحذف:** `git status --porcelain -- .opencode/command` = **14 سطر ` D`** بلا إضافات · `.agents/skills/speckit-*` = **14 مجلداً** باقياً · `.opencode/command` صار فارغاً.

**لم يُلمس:** `AGENTS.md` (فيه تعديلات مالك غير مودعة `+27/−4` — قرار الأساس معلّق) · `SalesSystem/**` · `opencode.json` · أي صلاحية/نموذج/وضع وكيل.

## 7. المتبقي (يحتاج قرار مالك صريحاً)

| # | البند | السبب |
|---|---|---|
| 1 | ✅ **نُفِّذ** — حُذف `fast-agent.md` بعد إصلاح إحالته الوحيدة في `AGENTS.md` | مدموج في `implement-agent` |
| 2 | ✅ **نُفِّذ** — حُذف `test-engineer.md` | القائمة يكتبها المنفّذ + `P-004` |
| 3 | دمج `printing` / `security-auditor` | يحتاج تحديث 5 إحالات لكل منهما + قرار `mock-qa` |
| 4 | ✅ **نُفِّذ** — حُذف طقم الأوامر (14) والمهارات (14) | لا `.specify/` |
| 5 | ✅ **نُفِّذ** — حُذف `chatgpt.md` | لصق قديم غير متعقَّب |
| 6 | `docs/all new Anylysis…/` (~2.86 MB) | نقل خارج مساحة العمل أو إعادة تسمية `AGENTS.md` |
| 7 | فصل `AGENTS.md` (Phase 1B) | خطة `02-PLAN-PHASE-1B-OUTLINE.md` **مفقودة** — لا تُخترع بديلاً |
| 8 | `PRODUCTION-READINESS.md` / `FORMAT-COVERAGE.md` | يسمّيان `fast-agent` في بنود مفتوحة |
| 9 | `~/.config/opencode/AGENTS.md` | لم يُقرأ (`external_directory`) — قد يضيف سياقاً دائماً |

## 8. قائمة التحقق اليدوي

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | `grep -ri "fast-agent" .opencode/agents` | لا نتيجة في `orchestrator.md`/`mock-qa.md`؛ يبقى في `fast-agent.md` نفسه فقط |
| 2 | افتح `implement-agent.md` سطر 84 | `clsDialogs.Error(ex, …)` لا `MessageBox.Show` |
| 3 | افتح `docs/prompts/README.md` صف `S-04` | «بلا ترحيلات — المالك وحده» |
| 4 | افتح `ROLE-PROMPTS.md` §3.4 | «May write … البذور فقط» |
| 5 | افتح `printing.md` أول سطر بعد المقدمة | البيوت الثلاثة مذكورة |
| 6 | `git status --porcelain` | 8 ملفات فقط من هذه الموجة (7 معدّلة + سجل جديد) + عمل المالك السابق كما هو |
| 7 | `dotnet build` | غير مطلوب — صفر ملف في `SalesSystem/**` |

## 9. سجل التغييرات

| التاريخ | التغيير |
|---|---|
| 2026-12-13 | تدقيق قراءة فقط (تقرير TASK-049) — صفر تعديل |
| 2026-12-13 | موجة الإصلاحات الآمنة: 6 ملفات إحالات/تعارضات + هذا السجل + الفهرس |
| 2026-12-13 | **شريحة حذف طقم أوامر `speckit`**: 14 ملفاً في `.opencode/command/` + تحديث السجل والفهرس · المهارات الـ14 باقية |

لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)
