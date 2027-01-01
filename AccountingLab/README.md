# LedgerLab

**Learn accounting by building the core.**

LedgerLab is a small, clean desktop application for the accounting core, written from scratch to learn
accounting by programming: **chart of accounts → journal entries (double entry) → trial balance**.
Built with .NET 10 · EF Core 10 · SQL Server · WinForms (Arabic RTL).

## What's inside

| Screen | Form | Purpose |
|---|---|---|
| Chart of Accounts | `frmAccounts` | Tree of accounts (parent / leaf), natures, activation |
| Journal Entries | `frmJournalEntries` | Draft → post → cancel; lines with debit / credit |
| Trial Balance | `frmTrialBalance` | Opening / period movement / closing columns |
| Main | `frmMain` | Shell that opens the three screens |

## Accounting rules enforced in code

- A journal entry can only be posted when it has at least two lines and **total debit = total credit**.
- **Posted entries are immutable** — no edit, no delete.
- Cancelling a posted entry creates a **posted reversal entry** (debits ↔ credits) inside one database transaction.
- Postings are allowed only on **active leaf (detail) accounts**; accounts with transactions cannot be deactivated or turned into parent accounts.
- The **trial balance is computed from posted entries only** (opening / period movement / closing columns).
- Money is always `decimal(18,2)` with a database CHECK constraint on line amounts.

## Architecture

```
Desktop (WinForms)  →  Business (Services + Result<T>)  →  Data (EF Core)  →  SQL Server
```

| Project | Responsibility |
|---|---|
| `AccountingLab.Domain` | Entities + accounting rules + `DomainException` |
| `AccountingLab.Data` | DbContext, configurations, migration, seeder: 31 Arabic accounts + 7 entries |
| `AccountingLab.Business` | `Result<T>`, DTOs, services: `AccountService`, `JournalEntryService`, `TrialBalanceService` |
| `AccountingLab.Desktop` | WinForms screens, Arabic RTL, Tahoma, DI |

## Tech stack

- .NET 10
- EF Core 10
- SQL Server
- WinForms
- C#

## Getting started

**Requirement:** a local SQL Server instance (`Server=.`).

Build:

```powershell
dotnet build .\AccountingLab.slnx
```

Run: start the `AccountingLab.Desktop` project. On first run the migration creates the
`AccountingLearnDb` database and the seeder fills it with **31 Arabic accounts** and **7 entries**
(six posted + one draft).

## Lessons

Seven short lessons — double entry, chart of accounts, journal entry, lifecycle & reversal,
trial balance, architecture, seed data — live in `docs/LESSONS.md`.

## Roadmap

- General Ledger
- Income Statement
- Balance Sheet
- Closing entries

## License

MIT — see `LICENSE`.

---

## بالعربية

**LedgerLab** تطبيق سطح مكتب صغير ونظيف للنواة المحاسبية، يُكتب من الصفر لتعلّم المحاسبة بالبرمجة:
شجرة الحسابات ← القيود اليومية (قيد مزدوج) ← ميزان المراجعة.

- **الشاشات الثلاث:** شجرة الحسابات (`frmAccounts`) · القيود اليومية (`frmJournalEntries`) · ميزان المراجعة (`frmTrialBalance`).
- **قاعدة البيانات:** `AccountingLearnDb` على SQL Server المحلي — أول تشغيل ينشئها ويزرع **31 حساباً عربياً** و**7 قيود** (ستة مرحّلة وواحد مسودة).
- **الدروس:** سبعة دروس قصيرة في `docs/LESSONS.md`.
- **الترخيص:** MIT.
