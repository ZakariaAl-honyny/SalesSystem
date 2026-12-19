# TASK-050 — تقليل القراءة الإلزامية للوكلاء + إصلاح حوكمة الترحيل

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-050` |
| `العنوان` | إزالة «حزمة المعايير» الإلزامية من برومبتات الوكلاء واستبدالها بقراءة عند الحاجة + مطابقة `RULE-N216` |
| `الحجم` | **L** (11 ملف وكيل + 5 ملفات مرجعية + سجل) |
| `المرحلة` | وثائق/تكوين وكلاء — صفر كود منتج |
| `الحالة` | **✅ مغلقة** — مطبَّق · وحُلّ تعارض `AGENTS.md` §2.41 في `TASK-052` |
| `أثر قاعدة البيانات` | **لا شيء** — صفر ترحيل (`RULE-N216`) |
| `التاريخ` | 2026-12-13 |

## 1. الهدف

إزالة إجبار كل وكيل على قراءة حزمة حوكمة كاملة قبل أي مهمة، واستبدالها بمسار: **`AGENTS.md` المحمَّل → سجل المهمة → ملفات الهدف → مرجع واحد للمجال عند الحاجة**. ومطابقة `RULE-N216` في كل مرجع فعّال.

## 2. ما تغيّر (قبل/بعد)

### 2.1 الوثائق الإلزامية لكل وكيل

| الوكيل | قبل (ملفات ملزمة) | بعد |
|---|---|---|
| `ui-agent` · `backend-architect` · `implement-agent` | ACTIVE + AGENTS + 8 ملفات حوكمة + `ROLE-PROMPTS` §3 + `TASKS/INDEX` + `ARCHIVE/INDEX` + `FEATURES/INDEX` ≈ **13** | سجل المهمة + ملفات الهدف + **مرجع مجال واحد** عند الحاجة |
| `database-engineer` | نفسه ≈13 | سجل المهمة + ملفات الهدف + **`SCHEMA-FREEZE.md` دائماً** |
| `code-reviewer` | نفسه ≈13 | سجل المهمة + الفرق/الملفات + مرجع مجال واحد |
| `security-auditor` · `test-engineer` | نفسه ≈13 | سجل المهمة + الشريحة + مرجع مجال واحد |
| `printing` | نفسه ≈13 | سجل المهمة + ملفات الطباعة + مرجع مجال واحد |
| `mock-qa` | نفسه ≈13 | سجل المهمة + **`MOCK-COVERAGE.md` دائماً** + مرجع مجال واحد |
| `orchestrator` | AGENTS + 8 حوكمة + 11 نص دور + 3 فهارس + playbook كامل (46 KB) ≈ **14** | سجل المهمة + ملفات الموجة + **قسم واحد** من `ORCHESTRATOR.md` + مرجع مجال واحد |
| `fast-agent` | نفسه ≈13 | **مُتقاعد — لم يُعدَّل** (مرشح حذف) |

### 2.2 الملفات المعدّلة

| # | الملف | التغيير |
|---|---|---|
| 1 | `.opencode/agents/ui-agent.md` | قسم `Standards pack` ⟶ `Reading policy` |
| 2 | `.opencode/agents/backend-architect.md` | نفسه |
| 3 | `.opencode/agents/database-engineer.md` | نفسه + `SCHEMA-FREEZE` دائماً |
| 4 | `.opencode/agents/implement-agent.md` | نفسه |
| 5 | `.opencode/agents/code-reviewer.md` | نفسه |
| 6 | `.opencode/agents/security-auditor.md` | نفسه |
| 7 | `.opencode/agents/test-engineer.md` | نفسه |
| 8 | `.opencode/agents/printing.md` | نفسه |
| 9 | `.opencode/agents/mock-qa.md` | نفسه + `MOCK-COVERAGE` دائماً |
| 10 | `.opencode/agents/orchestrator.md` | قسم 0 + سطر الـplaybook + بيان ملكية الملفات |
| 11 | `docs/prompts/ORCHESTRATOR.md` | «Read first» ⟶ «already loaded؛ راجع عند الحاجة» |
| 12 | `docs/prompts/ROLE-PROMPTS.md` | ملاحظة «مرجع عند الحاجة» بعد §5 |
| 13 | `docs/prompts/P-001-schema-change-refusal.md` | إزالة تفويض الوكيل بكتابة ترحيل |
| 14 | `docs/GOVERNANCE/PROJECT-STANDARDS.md` | `P-15`: الترحيل يولّده ويشغّله المالك وحده |
| 15 | `docs/prompts/README.md` | سجل v1.4 |
| 16 | هذا السجل + `docs/TASKS/INDEX.md` | توثيق |

## 3. القياس

| القياس | القيمة | الأداة |
|---|---|---|
| كتلة `Standards pack` المكررة | **سطران × 10 برومبتات = 20 سطراً** أُزيلت | الفحص النصي |
| مدخلات القراءة الملزمة لكل وكيل | **≈13 ⟶ 2–3** | جدول §2.1 |
| حجم `ORCHESTRATOR.md` الملزم لكل مهمة | كان **46.07 KB كاملاً** ⟶ **قسم واحد فقط** | `list_directory_with_sizes` + نص الـplaybook |
| بايتات الكتلة المزالة | **لم تُقس بالبايت** — `shell` مقيّد و`Code Mode` مغلق في هذه الجلسة؛ المقياس المتاح هو عدد الأسطر والنسخ. لا أدّعي رقماً غير مقيس (`RULE-N196`) | — |

**ملاحظة صادقة:** البديل النصي أطول قليلاً من الكتلة القديمة؛ مكسب هذه الشريحة هو **عدد الوثائق الملزمة وقراءة الـplaybook الكامل**، لا حجم البرومبت الخام.

## 4. تدقيق `RULE-N216` (بعد الإصلاح)

| الملف | الحكم |
|---|---|
| `AGENTS.md` §2.42 + §4 | ✅ متوافق (لم يُمسّ — خارج النطاق) |
| `.opencode/agents/database-engineer.md` | ✅ «Never writes or runs migrations» + صلاحية `Migrations` = `deny` |
| `.opencode/agents/orchestrator.md` | ✅ «the migration is never an agent file» (9 مواضع) |
| `docs/prompts/ORCHESTRATOR.md` | ✅ «owner alone generates and runs it» |
| `docs/GOVERNANCE/SCHEMA-FREEZE.md` | ✅ «الترحيل ملك المالك وحده» |
| `docs/GOVERNANCE/ROLES.md` | ✅ «Migrations ممنوعة عليه تماماً» |
| `docs/GOVERNANCE/PROJECT-STANDARDS.md` | ✅ **أُصلح** `P-15` |
| `docs/prompts/README.md` | ✅ **أُصلح** `S-04` |
| `docs/prompts/ROLE-PROMPTS.md` | ✅ **أُصلح** §2/§3.4 |
| `docs/prompts/P-001-schema-change-refusal.md` | ✅ **أُصلح** بندا 5/6 |
| `docs/TASKS/ACTIVE.md` | ⚪ لا يذكر القاعدة (غياب لا تعارض) |

**لا يوجد الآن أي ملف فعّال يفوّض وكيلاً بإنشاء/تعديل/تشغيل ترحيل.**

## 5. الحوكمة المحفوظة (لم تُضعف)

الاختبار اليدوي فقط · المجلس التحليلي عند الحاجة · استقلالية المنسّق بموافقات · Stage A → B بموافقة مكتوبة · موافقة التغييرات المعمارية/المالية/المخزنية · الترحيل للمالك وحده · موافقة تغييرات الأمن/الصلاحيات · موافقة Git commit/push · موافقة النشر النهائي. **لم تُعدَّل** النماذج/الأوضاع/الصلاحيات/`opencode.json`.

## 6. التعارض — ✅ حُلّ في `TASK-052`

`AGENTS.md` **§2.41** كان يفرض قسم `Standards pack` في كل برومبت (وقد أُزيل هنا)، و`AGENTS.md` كان خارج نطاق `TASK-050`. **في `TASK-052` (2026-12-14)** استُبدلت الفقرة بسياسة `Reading policy` الموحّدة، وصار «11 وكيلاً» ⟶ **7**، وصُحّح صف `§10` (1c) الذي كان يفرض قراءة فهرس الحوكمة قبل كل كتابة. صفر `Standards pack` فعّال في `AGENTS.md` اليوم.

## 7. ما لم يُنفَّذ

| البند | السبب |
|---|---|
| تعديل `AGENTS.md` §2.41 | ممنوع صراحةً في TASK-050 §5 |
| حذف `fast-agent.md` / `test-engineer.md` / مهارات `speckit` / `chatgpt.md` | ✅ **نُفِّذ في `TASK-051`** — خارج TASK-050 بموجب §5 |
| دمج الأدوار | يحتاج شرائح مستقلة بموافقة |
| بناء/اختبارات/Git | غير مطلوب — صفر كود منتج |

## 8. قائمة التحقق اليدوي

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | `Select-String -Path .opencode/agents/*.md -Pattern "اقرأ الستة"` | لا نتيجة في الوكلاء النشطين (يبقى `fast-agent.md` المتقاعد) |
| 2 | افتح `ui-agent.md` قسم `Reading policy` | «already loaded» + «Default path» + «One domain reference» |
| 3 | افتح `database-engineer.md` | `SCHEMA-FREEZE` دائماً + «never create/edit/run a migration» |
| 4 | افتح `orchestrator.md` §0 | «read only the section you need» بدل الـplaybook الكامل |
| 5 | افتح `P-001` بند 5 | «الترحيل يولّده ويشغّله المالك وحده» |
| 6 | افتح `prompts/README.md` `S-04` | «بلا ترحيلات — المالك وحده» |
| 7 | `git diff --check` | نظيف |
| 8 | `git status --porcelain -- SalesSystem` | لا تغيير مني (تعديلاتك السابقة كما هي) |

## 9. سجل التغييرات

| التاريخ | التغيير |
|---|---|
| 2026-12-13 | إنشاء السجل — إزالة الحزمة الإلزامية من 9 وكلاء + المنسّق، وإصلاح `RULE-N216` في 4 ملفات، وتحديث الـplaybook/الدليل |

لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)
