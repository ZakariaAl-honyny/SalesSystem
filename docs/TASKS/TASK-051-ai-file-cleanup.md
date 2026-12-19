# TASK-051 — دفعة تنظيف ملفات AI غير المستخدمة

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-051` |
| `العنوان` | حذف `fast-agent` · `test-engineer` · 14 مهارة `speckit` · `chatgpt.md` وتحديث كل الإحالات |
| `الحجم` | **L** (17 ملفاً/مجلداً + 6 ملفات إحالات) |
| `المرحلة` | وثائق/تكوين وكلاء — صفر كود منتج |
| `الحالة` | **awaiting-owner** — ✅ الحذف والإحالات مطبَّقان · بانتظار مراجعتك |
| `أثر قاعدة البيانات` | **لا شيء** (`RULE-N216`) |
| `التاريخ` | 2026-12-13 |

## 1. الهدف

إزالة ملفات AI لم تعد لها وظيفة تشغيلية: وكيلان متقاعدان، وطقم مهارات `speckit` غير المستخدم (لا `.specify/`)، ولصق محادثة قديم — مع تحديث كل إحالة حتى لا يبقى توجيه ميت.

## 2. المحذوف (قائمة مغلقة)

| # | المسار | الحجم | السبب | البديل |
|---|---|---:|---|---|
| 1 | `.opencode/agents/fast-agent.md` | 7.25 KB | مُتقاعد · **صفر قاعدة فريدة** · واجباته في `implement-agent` «Fast path» | `implement-agent` |
| 2 | `.opencode/agents/test-engineer.md` | 6.41 KB | دور متقاعد · القالب في كل برومبت منفّذ + `P-004` | المنفّذ + `P-004` |
| 3–16 | `.agents/skills/speckit-analyze` · `-checklist` · `-clarify` · `-constitution` · `-git-commit` · `-git-feature` · `-git-initialize` · `-git-remote` · `-git-validate` · `-implement` · `-plan` · `-specify` · `-tasks` · `-taskstoissues` | 126.5 KB | لا `.specify/` · أوامرها حُذفت في `TASK-049` · صفر إحالة تشغيلية | لا شيء |
| 17 | `chatgpt.md` | 25.34 KB | لصق محادثة غير متعقَّب · لا وظيفة | لا شيء |

**لم يُحذف:** `skill-creator` (مهارة عامة مفيدة) · `printing` · `security-auditor` · `mock-qa` (بانتظار قرار الدمج).

## 3. الإحالات المحدَّثة

| # | الملف | التغيير |
|---|---|---|
| 1 | `docs/prompts/README.md` | `S-06` و`S-10` صارا «محذوف» + v1.5 |
| 2 | `docs/GOVERNANCE/ROLES.md` | صفّا `fast-agent`/`test-engineer` صارا «محذوف/متقاعد» |
| 3 | `docs/prompts/ROLE-PROMPTS.md` | §3.6 و§3.10: «محذوف/متقاعد» |
| 4 | `.opencode/agents/orchestrator.md` | «Manual test checklist» ⟶ المنفّذ + `P-004` (موضعان) |
| 5 | `docs/prompts/ORCHESTRATOR.md` | جدول المراجعين + سيناريو 10 ⟶ المنفّذ (`P-004`) |
| 6 | `docs/TASKS/TASK-049` · `TASK-050` | بنود الحذف ⟶ ✅ |

## 4. التحقق (منفَّذ)

| الفحص | النتيجة |
|---|---|
| `.opencode/agents/*.md` | **9** ملفات (المنسّق + 8 وكلاء) |
| `.agents/skills/speckit-*` | **0** — حُذفت 14 |
| `.agents/skills/skill-creator` | **باقٍ** (`Test-Path` = `True`) |
| `grep fast-agent` في `.opencode/agents` | **2** ملاحظتان تاريخيتان فقط (`implement-agent:69` · `orchestrator:93`) — لا توجيه فعّال |
| `grep test-engineer` في `.opencode/agents` | **0** |
| `git status` | **16** حذفاً متعقَّباً (14 مهارة + وكيلان) + تعديلات الإحالات · `chatgpt.md` غير متعقَّب فلا يظهر |
| `chatgpt.md` | **غير موجود** (`glob` = No files found) |

## 5. قائمة التحقق اليدوي

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | `Get-ChildItem .opencode\agents` | 9 ملفات |
| 2 | `Get-ChildItem .agents\skills -Directory -Filter "speckit-*"` | فارغ |
| 3 | `Test-Path .agents\skills\skill-creator` | `True` |
| 4 | `Select-String -Path .opencode/agents/*.md -Pattern "fast-agent\|test-engineer"` | لا نتيجة |
| 5 | `git status --porcelain -- .opencode .agents chatgpt.md` | الحذف + الإحالات فقط |

## 6. سجل التغييرات

| التاريخ | التغيير |
|---|---|
| 2026-12-13 | إنشاء السجل — حذف 17 مساراً + تحديث 6 ملفات إحالات |
| 2026-12-13 | تحقق: 9 وكلاء · صفر `speckit` · `skill-creator` باقٍ · صفر توجيه فعّال إلى `test-engineer` |

لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)
