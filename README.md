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
| General Ledger | `frmGeneralLedger` | Account statement for one leaf account: opening balance, period movements, running balance (posted entries only) |
| Main | `frmMain` | Shell that opens the four screens |

> **Two reports are available now:** **Trial Balance** and **General Ledger (Sprint 1)** — account
> statement for one active leaf account (opening / period movement / running balance / closing balance,
> posted entries only). Income Statement, Balance Sheet and closing entries are planned in later
> sprints — see the [roadmap](#learning-roadmap--sprints).

**Data:** 3 tables — `Accounts`, `JournalEntries`, `JournalEntryLines` — created by the migration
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
    BLL --> DAL["DataAccess — EF Core 10 · Configurations · Seeder"]
    DAL --> DB[("SQL Server — AccountingLearnDb")]
```

| Project | Responsibility |
|---|---|
| `AccountingLab.DataAccess` | Entities (`Entities/Account.cs`, `JournalEntry.cs`, `JournalEntryLine.cs`) + accounting rules + `DomainException` + `AccountingDbContext`, configurations, migration, seeder: 31 Arabic accounts + 7 entries |
| `AccountingLab.Business` | `Result<T>`, DTOs, requests, interfaces, services: `AccountService`, `JournalEntryService`, `TrialBalanceService`, `GeneralLedgerService` |
| `AccountingLab.Desktop` | WinForms screens, Arabic RTL, Tahoma, DI through `IServiceProvider` |

> **Note:** the entities inside `DataAccess/Entities/` keep the `AccountingLab.Domain` namespace (and `AccountingLab.Data` remains for the DbContext/migrations) for compatibility with the existing migration — no database change is involved.

## Project structure

```
AccountingLab/
├── AccountingLab.slnx
├── README.md
├── LICENSE
├── docs/
│   ├── LESSONS.md              # 7 short lessons
│   └── LEARNING-SPRINTS.md     # sprint table + deferred feature map
├── AccountingLab.DataAccess/
│   ├── AccountingDbContext.cs
│   ├── DesignTimeDbContextFactory.cs
│   ├── Entities/
│   │   ├── Account.cs
│   │   ├── JournalEntry.cs
│   │   ├── JournalEntryLine.cs
│   │   ├── DomainException.cs
│   │   └── Enums/
│   │       ├── AccountNature.cs
│   │       ├── JournalEntryStatus.cs
│   │       └── JournalEntryType.cs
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
│   │                           # JournalEntryListItemDto · TrialBalanceReportDto ·
│   │                           # AccountStatementReportDto
│   ├── Requests/               # CreateAccountRequest · UpdateAccountRequest ·
│   │                           # CreateJournalEntryRequest · UpdateJournalEntryRequest ·
│   │                           # JournalEntryLineRequest
│   ├── Interfaces/             # IAccountService · IJournalEntryService · ITrialBalanceService ·
│   │                           # IGeneralLedgerService
│   └── Services/
│       ├── AccountService.cs
│       ├── JournalEntryService.cs
│       ├── TrialBalanceService.cs
│       └── GeneralLedgerService.cs
└── AccountingLab.Desktop/
    ├── Program.cs              # startup + DI + database creation + seeding
    ├── Helpers/UiHelper.cs
    └── Screens/                # frmMain · frmAccounts · frmJournalEntries · frmTrialBalance · frmGeneralLedger
```

## File map — what each file does

**Data flow:** `Screen → Business service (IServiceProvider DI) → AccountingDbContext → SQL Server`
— no HTTP/API layer and no ViewModel; the WinForms screens call the services directly through DI.

### `AccountingLab.DataAccess` — entities, rules, EF Core mapping, seed

| File / folder | What it does |
|---|---|
| `Entities/Account.cs` | Chart-of-accounts entity: code, name, nature, parent, level, leaf / active — plus its rules, e.g. an account that already has transactions cannot become a parent. |
| `Entities/JournalEntry.cs` | Journal entry header: Draft → Posted → Cancelled · at least two lines and debit = credit is required at posting time only · posted entries cannot be edited · cancel links the reversal entry. |
| `Entities/JournalEntryLine.cs` | Journal line — debit **or** credit, never both · at most two decimal places (`decimal(18,2)`). |
| `Entities/Enums/` | `AccountNature.cs` · `JournalEntryStatus.cs` · `JournalEntryType.cs`. |
| `Entities/DomainException.cs` | Domain rule violation carrying an Arabic message; services catch it and return `Result.Failure`. |
| `AccountingDbContext.cs` | EF Core context exposing 3 `DbSet`s: `Accounts`, `JournalEntries`, `JournalEntryLines`. |
| `Configurations/*` | Table names, unique indexes on `AccountCode` and `EntryNumber`, `decimal(18,2)` columns, CHECK constraint on line amounts, and restrictive deletes. |
| `Migrations/20270101145243_InitialCreate.cs` | Creates the 3 tables on SQL Server. |
| `Seeders/DbSeeder.cs` | Seeds **31 Arabic accounts + 7 entries** inside a transaction, with an independent guard per table (accounts if empty, entries if empty). |
| `DesignTimeDbContextFactory.cs` | Lets `dotnet ef` build the context at design time without running the WinForms app. |

### `AccountingLab.Business` — operations, validation, Results

| File / folder | What it does |
|---|---|
| `Common/Result.cs` | `Result` / `Result<T>` — success or failure with an Arabic message; no exception reaches the screen. |
| `DTOs/*` | `AccountDto` · `JournalEntryDto` · `JournalEntryLineDto` · `JournalEntryListItemDto` · `TrialBalanceReportDto` · `AccountStatementReportDto`. |
| `Requests/*` | `CreateAccountRequest` · `UpdateAccountRequest` · `CreateJournalEntryRequest` · `UpdateJournalEntryRequest` · `JournalEntryLineRequest`. |
| `Interfaces/*` | `IAccountService` · `IJournalEntryService` · `ITrialBalanceService` · `IGeneralLedgerService`. |
| `Services/AccountService.cs` | Chart-of-accounts management: unique code, auto-parent (`MarkAsParent`), block deactivating an account with transactions or active children. |
| `Services/JournalEntryService.cs` | Create · update · post · reverse-cancel (reversal entry inside one transaction) · delete draft. |
| `Services/TrialBalanceService.cs` | Trial balance computed from **posted entries only**. |
| `Services/GeneralLedgerService.cs` | Account statement for one leaf account — opening balance before the period, period movements ordered by date/entry, running balance, closing balance; posted entries only. |

### `AccountingLab.Desktop` — WinForms UI (code-behind)

| File / folder | What it does |
|---|---|
| `Program.cs` | DI container (`IServiceProvider`) + `Migrate` + `Seed` + opens `frmMain`. |
| `Helpers/UiHelper.cs` | Shared formatting (including `FormatAmount`), colours, `Tahoma` font and RTL helpers used by every screen. |
| `Screens/frmMain.cs` | Shell that opens the four screens. |
| `Screens/frmAccounts.cs` | Chart-of-accounts tree: add/edit, parent/leaf, activate/deactivate. |
| `Screens/frmJournalEntries.cs` | Journal entries: Draft → Post → Cancel with the lines grid (debit / credit). |
| `Screens/frmTrialBalance.cs` | Trial balance: opening / period movement / closing columns by date range. |
| `Screens/frmGeneralLedger.cs` | General Ledger / account statement: pick an active leaf account + date range, view opening / period / running / closing balance. |

## Project data (seed)

**Schema:** 3 tables — `Accounts` · `JournalEntries` · `JournalEntryLines`. Money is `decimal(18,2)`
everywhere; a CHECK constraint guards line amounts (`debit > 0 XOR credit > 0`); unique indexes on
account code (`AccountCode`) and entry number (`EntryNumber`); restrictive deletes on referenced rows.

**Chart of accounts — 31 Arabic accounts**, hierarchical:

| Level | Count | Accounts |
|---|---|---|
| 1 — roots | 5 | `1` الأصول · `2` الالتزامات · `3` حقوق الملكية · `4` الإيرادات · `5` المصروفات |
| 2 | 14 | `11` الأصول المتداولة · `12` الأصول الثابتة · `21` الالتزامات المتداولة · `22` الالتزامات طويلة الأجل · `31` رأس المال · `32` الأرباح المحتجزة · `33` المسحوبات · `41` إيرادات المبيعات · `42` إيرادات أخرى · `51` تكلفة البضاعة المباعة · `52` الرواتب والأجور · `53` إيجار المقر · `54` الكهرباء والماء · `55` مصروفات عمومية وإدارية |
| 3 | 12 | `111` النقدية بالصندوق · `112` النقدية بالبنك · `113` العملاء (المدينون) · `114` المخزون · `115` مصروفات مدفوعة مقدماً · `121` الأثاث والتجهيزات · `122` السيارات · `123` مجمع إهلاك الأصول الثابتة · `211` الموردون (الدائنون) · `212` مصروفات مستحقة · `213` ضريبة القيمة المضافة المستحقة · `221` قروض بنكية |

**22 leaf (postable) accounts** = 12 level-3 accounts + 10 leaf accounts at level 2
(`31`, `32`, `33`, `41`, `42`, `51`, `52`, `53`, `54`, `55`). Examples: `111 النقدية بالصندوق` ·
`112 النقدية بالبنك` · `113 العملاء` · `114 المخزون` · `211 الموردون` · `31 رأس المال` ·
`32 الأرباح المحتجزة` · `41 إيرادات المبيعات` · `53 إيجار المقر`.

**The 7 seeded entries:**

| # | Date | Description | Lines (debit / credit) | Status |
|---|---|---|---|---|
| `JE-000001` | 2027-01-01 | Opening entry | Dr cash 50,000 + inventory 20,000 + furniture 15,000 / Cr capital 70,000 + loan 15,000 | Posted |
| `JE-000002` | 2027-01-03 | Goods purchased by bank transfer | Dr inventory 10,000 / Cr bank 10,000 | Posted |
| `JE-000003` | 2027-01-05 | Cash sale with cost of goods sold | Dr cash 18,000 / Cr sales revenue 18,000 · Dr cost of goods sold 11,000 / Cr inventory 11,000 | Posted |
| `JE-000004` | 2027-01-07 | Office rent | Dr rent 3,000 / Cr bank 3,000 | Posted |
| `JE-000005` | 2027-01-10 | Salaries | Dr salaries 8,000 / Cr cash 8,000 | Posted |
| `JE-000006` | 2027-01-12 | Accrued electricity | Dr electricity 600 / Cr accrued expenses 600 | Posted |
| `JE-000007` | 2027-01-15 | Draft for practice | Dr administrative expense 500 / Cr cash 500 | **Draft (not posted)** |

> **Trial balance uses the 6 posted entries only** — the draft `JE-000007` is excluded until it is
> posted, so it never leaves a trace in the report.

## How to run

**Requirement:** a local SQL Server instance (`Server=.`). Connection strings are not included in
this document.

Build (from the repository root):

```powershell
dotnet build .\AccountingLab\AccountingLab.slnx
```

Run from the repository root:

```powershell
dotnet run --project .\AccountingLab\AccountingLab.Desktop
```

Or open `AccountingLab.slnx` in Visual Studio, set `AccountingLab.Desktop` as the startup project
and press **F5**. After building, the executable is at:

```
AccountingLab\AccountingLab.Desktop\bin\Debug\net10.0-windows\AccountingLab.Desktop.exe
```

On first run the migration creates the `AccountingLearnDb` database and the seeder fills it with
**31 Arabic accounts** and **7 entries** (six posted + one draft).

## Learning roadmap — Sprints

The project is built **one sprint at a time**. Sprint 0 (MVP) and Sprint 1 (General Ledger) are done today; everything else is planned.
See the [full roadmap](docs/LEARNING-SPRINTS.md) for scope, what you learn and database impact.

| Sprint | Focus | You learn | Status |
|---|---|---|---|
| **0** | **MVP:** chart of accounts · journal entries · trial balance | Double entry, entry lifecycle & reversal, trial balance from posted entries | ✅ Done |
| 1 | General Ledger & account statement | Account statement, running balance, movement by account | ✅ Done |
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

## Portfolio / CV summary

**LedgerLab — Accounting Core & Learning Lab** · .NET 10 · EF Core 10 · SQL Server · WinForms

- Built a 3-layer WinForms accounting core from scratch: chart of accounts, double-entry journal entries (Draft → Posted → Reversed), trial balance, and a general-ledger account statement with running balance.
- Enforced accounting invariants in entity rules and database constraints (unique indexes, CHECK constraint on line amounts, restrictive deletes, immutable posted entries, reversal entries inside one transaction).
- Delivered an EF Core migration + transactional Arabic chart-of-accounts/entries seeder, Arabic RTL UI, and a 7-lesson guide; current release covers the Sprint 0 MVP + Sprint 1 General Ledger with a documented sprint roadmap.

## Repository metadata

<details>
<summary>Repository metadata</summary>

| Field | Value |
|---|---|
| Name | `ledgerlab` |
| Tagline | Learn accounting by building the core. |
| Description | Chart of accounts, double-entry journal entries and trial balance — a clean .NET 10 / EF Core 10 / SQL Server / WinForms accounting core built from scratch to learn accounting by coding. |
| Topics | `accounting` · `double-entry-accounting` · `ledger` · `trial-balance` · `chart-of-accounts` · `dotnet` · `dotnet10` · `ef-core` · `sql-server` · `winforms` · `csharp` · `learning-project` · `portfolio-project` · `arabic` |
| License | MIT (© 2027 Zakaria Al-Honyny) |

</details>

## License

MIT — see [`LICENSE`](LICENSE).

---

## بالعربية

**LedgerLab** تطبيق سطح مكتب صغير ونظيف للنواة المحاسبية، يُكتب من الصفر لتعلّم المحاسبة بالبرمجة:
**شجرة الحسابات ← القيود اليومية (قيد مزدوج) ← ميزان المراجعة ← دفتر الأستاذ (كشف الحساب)**.

- **المنجَز حالياً (Sprint 0 + Sprint 1):** أربع شاشات — شجرة الحسابات (`frmAccounts`) · القيود اليومية (`frmJournalEntries`) · ميزان المراجعة (`frmTrialBalance`) · دفتر الأستاذ/كشف الحساب (`frmGeneralLedger`) — تُفتح من الشاشة الرئيسية (`frmMain`).
- **التقارير المتاحة الآن:** **ميزان المراجعة** (أرصدة افتتاحية / حركة الفترة / أرصدة ختامية) + **دفتر الأستاذ/كشف الحساب** (لكل حساب فرعي نشط: رصيد افتتاحي · حركة الفترة · رصيد جارٍ مدين/دائن · رصيد ختامي — من القيود المرحّلة فقط).
- **قاعدة البيانات:** `AccountingLearnDb` على SQL Server المحلي — أول تشغيل ينشئها (Migration) ويزرع **31 حساباً عربياً** و**7 قيود** (ستة مرحّلة وواحد مسودة).
- **الباقي مؤجَّل ومجدول:** قائمة الدخل · الميزانية العمومية · قفل الفترة وقيود الإقفال · الأرصدة الافتتاحية · التجهيز للدمج، ثم لاحقاً حسب المشروع (عملاء وموردون · مراكز تكلفة · ضريبة · أصول ثابتة · مخزون). التفاصيل في [`docs/LEARNING-SPRINTS.md`](docs/LEARNING-SPRINTS.md).
- **الدروس:** سبعة دروس قصيرة في [`docs/LESSONS.md`](docs/LESSONS.md).
- **خريطة الملفات (3 طبقات):** `AccountingLab.DataAccess` (الكيانات `Entities/` · `AccountingDbContext` · Configurations · Migration · Seeders) ← `AccountingLab.Business` (Result · DTOs · Requests · Interfaces · Services) ← `AccountingLab.Desktop` (WinForms · `Program.cs` للـDI · `UiHelper` · الشاشات). مسار البيانات: `الشاشة → خدمة Business (عبر IServiceProvider) → AccountingDbContext → SQL Server` — بلا HTTP/API ولا ViewModel. التفاصيل في قسم [File map](#file-map--what-each-file-does).
- **البيانات (31 حساباً · 7 قيود):** 5 حسابات جذرية مستوى 1 · 14 مستوى 2 · 12 مستوى 3 · 22 حساباً فرعياً قابلاً للترحيل (مثل `111 النقدية بالصندوق` · `112 النقدية بالبنك` · `114 المخزون` · `211 الموردون` · `31 رأس المال` · `41 إيرادات المبيعات` · `53 إيجار المقر`). القيود: ستة مرحّلة (`JE-000001` – `JE-000006`) وواحد مسودة للتجربة (`JE-000007`) — والميزان يحسب المرحّلة فقط. التفاصيل في قسم [Project data (seed)](#project-data-seed).
- **كيف تشغّل:** متطلب — SQL Server محلي (`Server=.`) · بناء: `dotnet build .\AccountingLab\AccountingLab.slnx` · تشغيل من جذر المستودع: `dotnet run --project .\AccountingLab\AccountingLab.Desktop` (أو افتح `AccountingLab.slnx` في Visual Studio واضبط `AccountingLab.Desktop` مشروع بدء ثم F5) · الملف التنفيذي: `AccountingLab\AccountingLab.Desktop\bin\Debug\net10.0-windows\AccountingLab.Desktop.exe`. التفاصيل في قسم [How to run](#how-to-run).
- **الترخيص:** MIT.
