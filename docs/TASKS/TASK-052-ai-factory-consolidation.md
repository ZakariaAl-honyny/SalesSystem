# TASK-052 — إغلاق مصنع الوكلاء (6 أدوار + شهادة) وإصلاح القراءة الإلزامية

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-052` |
| `العنوان` | دمج `printing` في `implement-agent` · دمج `security-auditor` في `code-reviewer` (Security Pass) · إصلاح الإحالات النشطة · حلّ تعارض القراءة الإلزامية في `AGENTS.md` |
| `الحجم` | **L** (ملفان محذوفان + 7 وكلاء + 9 ملفات مرجعية + `AGENTS.md`) |
| `المرحلة` | تكوين وكلاء/وثائق — **صفر كود منتج** |
| `الحالة` | ✅ **منفَّذة** — 6 مراحل مغلقة · **Phase 6 مؤجَّلة بعائق تقني موثَّق** (أدناه §6) |
| `أثر قاعدة البيانات` | **لا شيء** — صفر ترحيل (`RULE-N216`) |
| `التاريخ` | 2026-12-14 |

## 1. الهدف

إغلاق ترشيد مصنع الوكلاء: من **9** ملفات وكيل إلى **7** = ستة أدوار أساسية + `mock-qa` شرطياً، بلا فقدان واجب واحد ولا تخفيف قاعدة.

## 2. الحصيلة

| القياس | قبل | بعد |
|---|---|---|
| ملفات `.opencode/agents/*.md` | **9** | **7** |
| الأدوار | 9 | 6 أساسية + `mock-qa` شرطي |
| مهارات `.agents/skills/**` | 1 (`skill-creator`) | 1 (`skill-creator`) — **لم تُمسّ** |
| أدوار تقرأ حزمة حوكمة كاملة قبل كل مهمة | 9 | **0** |

**الملفات السبعة الباقية:** `orchestrator` · `ui-agent` · `backend-architect` · `database-engineer` · `implement-agent` · `code-reviewer` · `mock-qa`.

## 3. دمج الطباعة → `implement-agent`

نُقل إلى `implement-agent.md` قسم **«Printing path»** يحمل كل واجب فريد:

| الواجب | الوجهة |
|---|---|
| البيوت الثلاثة (`DataAccess/Printing/**` · `Desktop/Printing/**` · `Business/Printing/**`) | `implement-agent` للاثنين الأولين · `backend-architect` للعقود |
| QuestPDF A4 (`PrintService` · `PrintDataService` · `A4InvoiceDocument`) + `ThermalReceiptGenerator` | `implement-agent` |
| `PrintDataService` يُعيد `Task<Result<InvoicePrintDto>>` ولا يرمي | `implement-agent` |
| المال `N2` · الكميات `N3` · التواريخ/الصيغ عبر `clsFormat` | `implement-agent` |
| **ممنوع ادعاء «تمت الطباعة» بلا طابعة** | `implement-agent` (Blocker) |
| `AsNoTracking()` لاستعلامات الطباعة | `implement-agent` |
| Stage A من DTOs وهمية — لا استعلام/كيان/ترحيل للطباعة | `implement-agent` |
| نوافذ `frm*Print` تحت `Screens/**` | **`ui-agent`** (كانت خارج صلاحية `printing` أصلاً) |

**الصلاحيات:** لم تُوسَّع ولم تُعدَّل — `implement-agent` يملك `SalesSystem/**` سلفاً، ونطاق الطباعة داخلٌ فيه.

## 4. دمج الأمن → `code-reviewer` (Security Pass)

نُقل إلى `code-reviewer.md` قسم **«Security Pass — mandatory when triggered»** + بند مستقل في شكل المخرجات (`6. الأمن (Security Pass)`):

BCrypt (عمل 12) · إنشاء مستخدم بلا كلمة سر مع `MustChangePassword` · قفل بعد 5 محاولات · `SALESSYSTEM_DB_CONNECTION`/DPAPI ورمز جلسة `Guid` محلي · ممنوع `[Authorize]`/JWT/routes/`HttpClient` · لا أسرار في السجلات ولا `ex.Message` للمستخدم · لا SQL من نص المستخدم ولا `RowFilter` خام (`RowFilterHelper`) · لا حذف نهائي · سلامة المعاملة المالية (`RULE-N213`/`RULE-N215`) · `RULE-N200` · إغلاق بنود V2 **بالإحالة** (`RULE-N107`) · وعي المرحلة (Stage A بلا تخزين).

**مُطلِق إلزامي:** المصادقة · كلمات السر · الجلسات · الصلاحيات · الأسرار · سلاسل الاتصال · النسخ الاحتياطي · الحذف · التعامل الحسّاس مع البيانات. **يُبلَّغ عنه منفصلاً** عن جدول المراجعة العادي.

**الصلاحيات:** `code-reviewer` قراءة فقط + `git status|diff|log|show` — **لم تُوسَّع**.

## 5. الإحالات المحدَّثة

| الملف | التغيير |
|---|---|
| `.opencode/agents/orchestrator.md` | جدول الفريق (سطران) · سيناريوهان · قائمة التفويض — صفر `printing`/`security-auditor` فعّال |
| `.opencode/agents/mock-qa.md` | «`code-reviewer` يملك ذلك (مع Security Pass)» |
| `.opencode/agents/ui-agent.md` | `clsValidatoin` ⟶ **`clsValidation`** (+ `clsDialogs`) |
| `docs/prompts/ORCHESTRATOR.md` | §5 ملكية الملفات · §6.5 «Printing path» · §6.7 المراجعون · سيناريو 9 و11 |
| `docs/prompts/README.md` | `S-07`/`S-09` محذوفان · `O-03` 7 أدوار · v1.6 |
| `docs/prompts/ROLE-PROMPTS.md` | شريط تقاعد على §3.7 و§3.9 |
| `docs/GOVERNANCE/ROLES.md` | صفّا `printing`/`security-auditor` ⟶ محذوف/مدموج · `code-reviewer` + Security Pass |
| `docs/GOVERNANCE/STANDARDS.md` | §2 «أربعة ملفات قبل أي عمل» ⟶ مسار القراءة عند الحاجة |
| `docs/SHARED-HOME-REGISTER.md` | 13 صفاً نشطاً: `fast-agent`/`printing`/`security-auditor` ⟶ `implement-agent`/`code-reviewer` |
| `docs/TASKS/TASK-007-*.md` · `docs/FEATURES/F-002-entity-cards/PLAN.md` | إسناد `test-engineer` ⟶ `implement-agent` |
| `AGENTS.md` §2.41 + §10 | حزمة `Standards pack` ⟶ `Reading policy` · «11 وكيلاً» ⟶ 7 |

## 6. Phase 6 (تقسيم `AGENTS.md` إلى `docs/LAW/`) — **مؤجَّلة بعائق تقني**

المطلوب نقل ~248 KB من نص القواعد إلى أربعة ملفات `docs/LAW/*.md` وإبقاء جذر ~10 KB. **الأدوات المتاحة لا تسمح بذلك بأمان:** النقل «حرفياً» يحتاج `shell` (مرفوض: `Get-Item`/`Measure-Object`/`git cat-file` كلها `Permission denied`)، وإعادة كتابة 248 KB يدوياً عبر النموذج تعرّض القواعد للبتر أو التلخيص — وهو ممنوع صراحةً في الطلب نفسه («Do not silently remove rules or replace precise rules with vague summaries»).

**لم يُنشأ نصف تقسيم** (بعض القواعد في الجذر وبعضها في `LAW/`) لأن ذلك يُنتج مصدرَي حقيقة ويعقّد كل إحالة. **البديل المنفَّذ آمن ومكتمل:** أُزيل التعارض (Phase 5) وصار للوكلاء سياسة قراءة واحدة، فانخفض الحمل الحقيقي (لا يُقرأ الـplaybook كاملاً ولا حزمة الحوكمة).

**الطريق الآمن للإغلاق لاحقاً:** سكربت مالك يقسّم `AGENTS.md` عند عناوين `## 2.x` إلى أربعة ملفات، ثم شريحة `implement-agent` تستبدل كل قسم في الجذر بمرجع `RULE-N… ⟶ docs/LAW/<domain>.md §…`. هذا يضمن النقل الحرفي بلا توليد نص.

## 7. Phase 7 — حكم على ملفات المعايير الثلاثة

`GENERAL-STANDARDS.md` (G-01…G-15 · عام) · `PROJECT-STANDARDS.md` (P-01…P-19 · خاص) · `STANDARDS.md` (خريطة الربط) **لا تُدمج ولا تُتقاعد**: `RULE-N203` يمنع خلط الطبقتين في ملف واحد، وكل ملف يحمل وظيفة مستقلة (نص عام · قيمة مشروع · ربط وبوابة). التداخل الوحيد المكتشف كان **جدول قراءة قديم** في `STANDARDS.md` §2 — صُحّح. لم يُحذف أي ملف ولا أي إجراء تشغيلي فريد.

## 8. التحقق المقيس

| # | الفحص | النتيجة | الأداة |
|---|---|---|---|
| 1 | ملفات الوكلاء | **7** | سرد المجلد |
| 2 | `printing.md` · `security-auditor.md` | محذوفان **بعد** نقل كل واجباتهما | سرد + هذا السجل §3/§4 |
| 3 | `mock-qa.md` | **باقٍ** ولم يُعدَّل جوهره (`RULE-N175` سليم) | قراءة |
| 4 | `skill-creator` | باقٍ · عدد المهارات = **1** | `glob` |
| 5 | إحالة فعّالة إلى وكيل/مهارة محذوفة | **0** — الباقي ملاحظات تاريخية («مدموج من…») | `grep` في `.opencode` |
| 6 | أقسام `Reading policy` | **7/7** | `grep` |
| 7 | `Standards pack` فعّال | **0** — الباقي سجلات `TASK-004/006/050` وتاريخ `README` | `grep` |
| 8 | `RULE-N216` | سليم في 3 مواضع (`§2.42` تعريفاً + `RULE-N198` بند 4 + `§4`) | `grep` |
| 9 | `AGENTS.md` — الأسطر | **1354** (تعديلاتي مستبدلة سطراً بسطر ⇒ لا تغيير في العدد) · مقابل `HEAD`: **+31/−8** | `read` + `git diff --numstat` |
| 10 | `SalesSystem/**` | **166 ملفاً · 4080 (+)/2811 (−)** — مطابق تماماً لقياس ما قبل المهمة | `git diff --stat` |
| 11 | model/mode/permissions | لم تُلمس (كل التعديلات في المتن ≥ السطر 38) | مراجعة المواضع |
| 12 | stage/commit/push | **صفر** | `git status` |

**بايتات `AGENTS.md`:** «قبل» = **258,367 B** (قياس `TASK-049` على الشجرة نفسها). **«بعد» لم تُقس** — `shell` يرفض `Get-Item`/`git cat-file` في هذه الجلسة؛ الأمر الذي يحسمها للمالك: `(Get-Item AGENTS.md).Length`. لا أدّعي رقماً غير مقيس (`RULE-N196`).

## 9. العوائق المتبقية (منفصلة عن المنجَز)

| # | البند | السبب | ما يلزم |
|---|---|---|---|
| 1 | `docs/PRODUCTION-READINESS.md` (T-05 · T-08 · T-12) | **`edit` مرفوض** — ملف خارج مصفوفة صلاحياتي | تعديلك المباشر إلى `implement-agent` (3 كلمات) |
| 2 | `docs/FORMAT-COVERAGE.md` (F4 · F5) | **`edit` مرفوض** — نفس السبب | تعديلك المباشر (`printing`/`fast-agent` ⟶ `implement-agent`) |
| 3 | Phase 6 (`docs/LAW/`) | أعلاه §6 — عائق أدوات | سكربت تقسيم + شريحة مراجع |
| 4 | `docs/TASKS/TASK-047/049/050` سجلات تاريخية تسمّي الأدوار المحذوفة | تاريخ لا يُعاد كتابته بقرار المرحلة 1 | لا شيء |

## 10. قائمة تحقق يدوي

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | `Get-ChildItem .opencode\agents` | **7** ملفات: orchestrator · ui-agent · backend-architect · database-engineer · implement-agent · code-reviewer · mock-qa |
| 2 | `Test-Path .opencode\agents\printing.md` · `...\security-auditor.md` | `False` · `False` |
| 3 | `Select-String -Path .opencode/agents/*.md -Pattern "Reading policy"` | **7** نتائج |
| 4 | `Select-String -Path AGENTS.md -Pattern "Standards pack"` | **لا نتيجة** |
| 5 | افتح `implement-agent.md` | قسم «Printing path» بالبيوت الثلاثة + منع ادعاء الطباعة |
| 6 | افتح `code-reviewer.md` | قسم «Security Pass» + بند 6 في شكل المخرجات |
| 7 | افتح `docs/prompts/README.md` §1 | `S-07` و`S-09` = محذوف · `S-11` فعّال |
| 8 | `Get-ChildItem .agents\skills -Directory` | `skill-creator` فقط |
| 9 | `git status --porcelain -- SalesSystem` | لا جديد مقارنة بما قبل المهمة |
| 10 | `(Get-Item AGENTS.md).Length` | يسجّل البايتات التي لم أستطع قياسها |

لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)
