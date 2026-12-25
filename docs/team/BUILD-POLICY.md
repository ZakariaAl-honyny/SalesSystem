# سياسة البناء والاختبار (`docs/team/BUILD-POLICY.md`) — محدّثة 2026-12-25

> **مصدر الحقيقة الوحيد:** `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`  
> **هذه الوثيقة تحيل إلى السياسة الرسمية المعتمدة وتلغي المنع القديم لبناء `orchestrator` واختبارات المخوّلَين.**

## 1. توزيع صلاحيات البناء والاختبار المعتمد

| العملية | المسؤول | القاعدة |
|---|---|---|
| **`dotnet build` للحل مرة واحدة بعد الموجة** | **`orchestrator` (`EMP-001`)** | يتأكد من تكامل عمل الوكلاء بعد كل موجة تنفيذ |
| **كتابة وتشغيل Unit/Integration Tests** | **`backend-architect` · `implement-agent` فقط** | ضمن `Test Set` الخاص بالمهمة باستخدام `dotnet test SalesSystem/SalesSystem.Tests/SalesSystem.Tests.csproj --no-build` بعد بناء `orchestrator` |
| **مراجعة الاختبارات ونتائجها** | **`code-reviewer` (`EMP-006`)** | قراءة فقط — لا يكتب ولا يشغّل |
| **مراجعة تكافؤ Mock** | **`mock-qa` (`EMP-006`)** | قراءة فقط — لا يعدّل ولا يشغّل |
| **تشغيل واجهة Windows Forms والاختبار اليدوي** | **المالك وحده** | ممنوع مطلقًا على جميع الوكلاء |
| **Migrations (`dotnet ef`)** | **المالك وحده** | `RULE-N216` — ممنوع مطلقًا على جميع الوكلاء |
| **قاعدة بيانات الإنتاج** | **المالك وحده** | ممنوع اتصال أي اختبار آلي بها |

## 2. تسلسل التنفيذ المعتمد (`O-003`)

1. ينفّذ الوكيل المخوّل التعديل ويكتب الاختبارات الآلية في `SalesSystem/SalesSystem.Tests/**`.
2. يشغّل `orchestrator` أمر `dotnet build` مرة واحدة بعد اكتمال موجة التنفيذ.
3. بعد نجاح البناء، يشغّل الوكيل المخوّل `dotnet test SalesSystem/SalesSystem.Tests/SalesSystem.Tests.csproj --filter ... --no-build` (دون إعادة بناء الحل).
4. يراجع `code-reviewer` الكود والاختبارات والنتائج قراءة فقط.
5. يسلّم الفريق قائمة اختبار يدوي عربية للمالك لاختبار واجهة Windows Forms.
