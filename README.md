# AccountingLab — تعلّم المحاسبة بالبرمجة

مشروع تعليمي صغير لبناء **النواة المحاسبية** لأي نظام: شجرة الحسابات، القيد المزدوج،
القيود اليومية (مسودة → ترحيل → إلغاء بقيد عكسي)، وميزان المراجعة.

## المشاريع
| المشروع | الدور |
|---|---|
| `AccountingLab.Domain` | الكيانات (`Account` · `JournalEntry` · `JournalEntryLine`) + قواعد العمل |
| `AccountingLab.Data` | EF Core + SQL Server + Migration + بيانات أولية (دليل حسابات وقيود مثال) |
| `AccountingLab.Business` | `Result<T>` + DTOs + الخدمات (`AccountService` · `JournalEntryService` · `TrialBalanceService`) |
| `AccountingLab.Desktop` | WinForms: `frmMain` · `frmAccounts` · `frmJournalEntries` · `frmTrialBalance` |

## التشغيل
1. تأكد أن SQL Server المحلي يعمل (`Server=.`).
2. شغّل المشروع من `AccountingLab/AccountingLab.Desktop` — أول تشغيل ينشئ قاعدة `AccountingLearnDb` ويعبّئها تلقائياً.
3. ابدأ من «شجرة الحسابات» ثم «القيود اليومية» ثم «ميزان المراجعة».

## البناء
```powershell
dotnet build .\AccountingLab\AccountingLab.slnx
```

## الدروس
- `docs/LESSONS.md` — درس لكل مرحلة: الفكرة المحاسبية + أين تجدها في الكود + تمرين.
- سجل المهمة: `docs/TASKS/TASK-001-accounting-lab.md`
