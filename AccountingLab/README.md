<div align="center">

# LedgerLab

**Learn accounting by building the core.**

A small, clean WinForms desktop application that teaches the **accounting core** by programming:
**chart of accounts → double-entry journal entries → trial balance**.
Built with .NET 10 · EF Core 10 · SQL Server · WinForms (Arabic RTL · Tahoma).

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/EF%20Core-10-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="EF Core 10" />
  <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/WinForms-Desktop-0B5FFF?style=flat-square&logo=windows&logoColor=white" alt="WinForms" />
  <img src="https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/Status-MVP-success?style=flat-square" alt="Status MVP" />
  <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="License MIT" />
</p>

</div>

---

## What's inside (MVP)

The current release is a deliberately small **MVP** that covers the accounting core end to end.

| Screen | Form | Purpose |
|---|---|---|
| Chart of Accounts | `frmAccounts` | Tree of accounts (parent / leaf), natures, activation |
| Journal Entries | `frmJournalEntries` | Draft → post → cancel; lines with debit / credit |
| Trial Balance | `frmTrialBalance` | Opening / period movement / closing columns |
| Main | `frmMain` | Shell that opens the three screens |

> **Trial Balance is the only report in the MVP.** General Ledger, Income Statement, Balance Sheet and
> closing entries are planned in later sprints — see the [roadmap](#learning-roadmap--sprints).

**Data:** 3 tables — `Account`, `JournalEntry`, `JournalEntryLine` — created by the migration
`20270101145243_InitialCreate`, with a CHECK constraint on line amounts and unique indexes on
account code and entry number. The seeder fills **31 Arabic accounts** and **7 entries**
(six posted + one draft).

## Accounting rules enforced in code

- A journal entry can only be posted when it has **at least two lines** and **total debit = total credit**.
- A draft may be unbalanced; **balance is required at posting time only**.
- **Posted entries are immutable** — no edit, no delete.
- Cancelling a posted entry creates a **posted reversal entry** (debits ↔ credits) inside **one database transaction**.
- Postings are allowed only on **active leaf (detail) accounts**.
- An account that already has transactions **cannot be deactivated** and **cannot become a parent**.
- The **trial balance is computed from posted entries only** (opening / period movement / closing columns).
- Money is always `decimal(18,2)`, with a database CHECK constraint on line amounts.

## Architecture

```mermaid
flowchart LR
    UI["Desktop — WinForms · RTL · Tahoma"] --> BLL["Business — Services · Result&lt;T&gt; · DTOs"]
    BLL --> DAL["Data — EF Core 10 · Configurations · Seeder"]
    DAL --> DB[("SQL Server — AccountingLearnDb")]
```

| Project | Responsibility |
|---|---|
| `AccountingLab.Domain` | Entities (`Account`, `JournalEntry`, `JournalEntryLine`) + accounting rules + `DomainException` |
| `AccountingLab.Data` | `AccountingDbContext`, configurations, migration, seeder: 31 Arabic accounts + 7 entries |
| `AccountingLab.Business` | `Result<T>`, DTOs, requests, interfaces, services: `AccountService`, `JournalEntryService`, `TrialBalanceService` |
| `AccountingLab.Desktop` | WinForms screens, Arabic RTL, Tahoma, DI through `IServiceProvider` |

## Project structure

```
AccountingLab/
├── AccountingLab.slnx
├── README.md
├── LICENSE
├── docs/
│   ├── LESSONS.md              # 7 short lessons
│   └── LEARNING-SPRINTS.md     # sprint table + deferred feature map
├── AccountingLab.Domain/
│   ├── Account.cs
│   ├── JournalEntry.cs
│   ├── JournalEntryLine.cs
│   ├── DomainException.cs
│   └── Enums/
│       ├── AccountNature.cs
│       ├── JournalEntryStatus.cs
│       └── JournalEntryType.cs
├── AccountingLab.Data/
│   ├── AccountingDbContext.cs
│   ├── DesignTimeDbContextFactory.cs
│   ├── Configurations/
│   │   ├── AccountConfiguration.cs
│   │   ├── JournalEntryConfiguration.cs
│   │   └── JournalEntryLineConfiguration.cs
│   ├── Migrations/
│   │   └── 20270101145243_InitialCreate.cs
│   └── Seeders/
│       └── DbSeeder.cs
├── AccountingLab.Business/
│   ├── Common/Result.cs
│   ├── DTOs/                   # AccountDto · JournalEntryDto · JournalEntryLineDto ·
│   │                           # JournalEntryListItemDto · TrialBalanceReportDto
│   ├── Requests/               # CreateAccountRequest · UpdateAccountRequest ·
│   │                           # CreateJournalEntryRequest · UpdateJournalEntryRequest ·
│   │                           # JournalEntryLineRequest
│   ├── Interfaces/             # IAccountService · IJournalEntryService · ITrialBalanceService
│   └── Services/
│       ├── AccountService.cs
│       ├── JournalEntryService.cs
│       └── TrialBalanceService.cs
└── AccountingLab.Desktop/
    ├── Program.cs              # startup + DI + database creation + seeding
    ├── Helpers/UiHelper.cs
    └── Screens/                # frmMain · frmAccounts · frmJournalEntries · frmTrialBalance
```

## Getting started

**Requirement:** a local SQL Server instance (`Server=.`).

Build (from the repository root):

```powershell
dotnet build .\AccountingLab\AccountingLab.slnx
```

Run: start the `AccountingLab.Desktop` project. On first run the migration creates the
`AccountingLearnDb` database and the seeder fills it with **31 Arabic accounts** and **7 entries**
(six posted + one draft).

## Learning roadmap — Sprints

The project is built **one sprint at a time**. Only Sprint 0 is done today; everything else is planned.
See the [full roadmap](docs/LEARNING-SPRINTS.md) for scope, what you learn and database impact.

| Sprint | Focus | You learn | Status |
|---|---|---|---|
| **0** | **MVP:** chart of accounts · journal entries · trial balance | Double entry, entry lifecycle & reversal, trial balance from posted entries | ✅ Done |
| 1 | General Ledger & account statement | Account statement, running balance, movement by account | 🔜 Planned |
| 2 | Income Statement | Revenue − Expenses = Net profit, from posted entries | 🔜 Planned |
| 3 | Balance Sheet | Assets = Liabilities + Equity + Profit | 🔜 Planned |
| 4 | Fiscal period · closing entries · period lock | Closing revenue/expense into retained earnings, locking a period | 🔜 Planned |
| 5 | Opening balances | Carrying balances into a new period as a balanced opening entry | 🔜 Planned |
| 6 | Integration readiness | `AddAccountingCore` · safe numbering (`sp_getapplock`) · document link · Idempotency · account map | 🔜 Planned |
| 7 | Later, per project | Customers & suppliers · cost centers · tax · fixed assets · inventory | 🔜 Planned |

## Engineering highlights

- **Rules live in the entities** — `Account`, `JournalEntry`, `JournalEntryLine` throw `DomainException`
  with an Arabic message; the service catches it and returns `Result.Failure`.
- **Database-level guards** — unique indexes (account code, entry number), a CHECK constraint on line
  amounts, and restrictive delete behaviour.
- **`Result<T>` everywhere** — no exception reaches the screen; every failure carries an Arabic message.
- **`decimal(18,2)` for money** — no `float`/`double` anywhere.
- **Dependency injection through `IServiceProvider`** — screens are resolved, never `new frmXxx()`.
- **Migration + Seeder** — a fresh database is created and seeded with a full small business cycle.
- **Arabic lesson guide** — seven lessons that map each accounting idea to the exact file and method.

## Lessons

Seven short lessons — double entry, chart of accounts, journal entry, lifecycle & reversal,
trial balance, architecture, seed data — live in [`docs/LESSONS.md`](docs/LESSONS.md).

## License

MIT — see [`LICENSE`](LICENSE).

---

## بالعربية

**LedgerLab** تطبيق سطح مكتب صغير ونظيف للنواة المحاسبية، يُكتب من الصفر لتعلّم المحاسبة بالبرمجة:
**شجرة الحسابات ← القيود اليومية (قيد مزدوج) ← ميزان المراجعة**.

- **MVP الحالي:** ثلاث شاشات — شجرة الحسابات (`frmAccounts`) · القيود اليومية (`frmJournalEntries`) · ميزان المراجعة (`frmTrialBalance`) — تُفتح من الشاشة الرئيسية (`frmMain`).
- **التقرير الوحيد في MVP:** **ميزان المراجعة** (أرصدة افتتاحية / حركة الفترة / أرصدة ختامية — من القيود المرحّلة فقط).
- **قاعدة البيانات:** `AccountingLearnDb` على SQL Server المحلي — أول تشغيل ينشئها (Migration) ويزرع **31 حساباً عربياً** و**7 قيود** (ستة مرحّلة وواحد مسودة).
- **الباقي مؤجَّل ومجدول:** دفتر الأستاذ · قائمة الدخل · الميزانية العمومية · قفل الفترة وقيود الإقفال · الأرصدة الافتتاحية · التجهيز للدمج، ثم لاحقاً حسب المشروع (عملاء وموردون · مراكز تكلفة · ضريبة · أصول ثابتة · مخزون). التفاصيل في [`docs/LEARNING-SPRINTS.md`](docs/LEARNING-SPRINTS.md).
- **الدروس:** سبعة دروس قصيرة في [`docs/LESSONS.md`](docs/LESSONS.md).
- **الترخيص:** MIT.
