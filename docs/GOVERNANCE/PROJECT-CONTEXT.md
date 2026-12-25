# Project Context — Sales Management System (on-demand reference)

> **Short index, not a law.** Read only when needed; do not copy rules here. The authoritative text lives in the linked files, especially `AGENTS.md` (large, already loaded in the main session) and `docs/GOVERNANCE/**`.

## Project purpose and stack

Local Arabic RTL desktop sales-management system for a small retail shop.

- **Platform:** .NET 8 (`net8.0` / `net8.0-windows`) · classic WinForms · simple N-Layer 2-Tier · SQL Server · EF Core.
- **Data path:** `Desktop (WinForms) → Business (BLL) → DataAccess (EF Core) → SQL Server` — **no API/HTTP layer ever**.
- **Users:** single admin account with full access; roles/permissions deferred to V2 (`AGENTS.md` §2.13/§2.29).
- **Modes:** `AppSettings.UseMockData` — mock in-memory mode for UI & UX QA, real mode for SQL Server.

## Main solution and layer structure

Seven projects in `SalesSystem/SalesSystem.slnx`:

| Project | Role |
|---|---|
| `SalesSystem.Common` | Base entities, enums, exceptions, layer-neutral helpers |
| `SalesSystem.Models` | Domain entities |
| `SalesSystem.DTO` | DTOs, requests/responses, `Result<T>` |
| `SalesSystem.DataAccess` | `SalesDbContext`, EF configurations, repositories, `IUnitOfWork`, seeders (**migrations are owner-only — `RULE-N216`**) |
| `SalesSystem.Business` | BLL services: business rules, validation, transactions |
| `SalesSystem.Desktop` | WinForms screens (`frm*`), helpers, DI, `Direct*`/`Mock*` desktop services |
| `SalesSystem.Tests` | Owner-owned — agents never edit or run tests |

## Key architectural boundaries

- Screens call BLL in-process only through `I<Entity>DesktopService` → `Direct<Entity>Service` (real) or `Mock<Entity>DesktopService` (mock); every method returns `Result`/`Result<T>`.
- Desktop never touches `DbContext`, EF, SQL, `HttpClient`, controllers, or JSON on the data path.
- No MVVM / ViewModels / `ICommand` / binding frameworks; no Clean Architecture folds (`Domain`/`Application`/`Infrastructure`/`UseCases`), no MediatR/CQRS/AutoMapper.
- Shared behaviour lives once in `Desktop/Helpers/` · `Desktop/Global Classes/` · `Common/Helpers/` · `Business/Helpers/` and is consumed, never copied (`RULE-N169`…`RULE-N172`).
- Two-stage delivery for new data paths: **Stage A (Mock, UI & UX QA)** → owner's written approval → **Stage B (real backend)** (`RULE-N165`…`RULE-N168`).
- Backend freeze: a module's backend stays locked until its `docs/MOCK-COVERAGE.md` coverage is certified and the owner approved in writing (`RULE-N177`/`RULE-N178`).

## Important implementation conventions

- Classic WinForms code-behind; `frm*` naming; `RightToLeft = Yes`, `RightToLeftLayout = true`, `Tahoma`.
- All screens finish with `GreenThemeHelper.Apply(this)`; grids use `GreenThemeHelper.ApplyGrid`; no colour literals in screens; theme source is `ThemePalette` (`AGENTS.md` §2.19/§2.40).
- Keyboard/focus behaviour comes from `KeyboardHelper`; messages from `clsDialogs`; number/date formatting from `clsFormat`; validation from `clsValidation`; required-field feedback from `RequiredFieldHelper`.
- Money is `decimal` `(18,2)` displayed `N2`; quantities `decimal` `(18,3)` displayed `N3`; all user messages Arabic; never show `ex.Message` to users.
- Errors are logged with Serilog; `MessageBox` is allowed only inside `Global Classes/clsDialogs.cs`.
- Adaptive execution policy (`AGENTS.md` §2.43 · `docs/prompts/ORCHESTRATOR.md` §3.0): classify **S0–S3 + risk override** before acting; no mandatory task file for S0/S1.

## Critical constraints

- **`RULE-N216`:** no agent creates/edits/deletes `Migrations/**` or runs `dotnet ef`; the owner alone generates and runs migrations. Every structural delivery states the feature does not work until the owner applies it.
- **`RULE-N198` / §2.42:** database schema freeze — additive-only with its own written owner approval; no drop/rename/type narrowing/cascade.
- **Testing policy (`RULE-N115`…`RULE-N119` · `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`):** `backend-architect` and `implement-agent` may write/run scoped unit/integration tests via `dotnet test --no-build` after `orchestrator`'s `dotnet build`. Never launch WinForms, never touch production DB, never run Migrations (`RULE-N216`); every delivery affecting visible behavior includes an Arabic manual-test checklist.
- **Owner gates:** explicit written approval for Stage B, sensitive decisions, production release, and `git add`/commit/push; destructive Git commands are forbidden for agents.
- **MVP V1 has no accounting module and no tax surface** — accounting is deferred to V2; `NetTotal = SubTotal − DiscountAmount + OtherCharges`.
- **Single-writer rule:** one owner per file per wave (`RULE-N158`); `AGENTS.md`/`docs/**` are written by the Orchestrator only; agents return document deltas.
- **Preserve owner modifications** in the working tree; never overwrite or reformat unrelated files.

## Authoritative documents — read by need

| Subject | File |
|---|---|
| Full law, code doctrine, rules, enums, forbidden list | `AGENTS.md` |
| Orchestrator playbook (sizing · briefs · gates · scenarios) | `docs/prompts/ORCHESTRATOR.md` |
| Adaptive execution policy detail | `AGENTS.md` §2.43 · `docs/prompts/ORCHESTRATOR.md` §3.0 |
| Financial formulas & transaction protocol | `docs/CONSTITUTION.md` |
| Domain rules | `docs/BUSINESS-RULES.md` |
| Database schema (V1 = 33 tables) | `docs/database-schema.md` |
| Inventory law | `docs/Inventory.md` |
| Mock coverage registry | `docs/MOCK-COVERAGE.md` |
| Governance protocols & standards | `docs/GOVERNANCE/README.md` · `PROJECT-STANDARDS.md` · `SCHEMA-FREEZE.md` · `EVIDENCE.md` · `SYSTEM-SWEEP.md` · `BIG-TASK-TRACKING.md` · `ROLES.md` |
| Task/feature status & memory | `docs/TASKS/INDEX.md` · `docs/TASKS/ARCHIVE/INDEX.md` |
| Prompt registry | `docs/prompts/README.md` |

## Known recurring issues and decisions affecting future tasks

- **Verify premises by measurement** before editing: "0 bytes / no code-behind / missing" is a claim, not a fact (`AGENTS.md` §10.1 · `RULE-N195`/`RULE-N196`).
- **Measure the blast radius of a defect class** before closing it: one proven instance is a pattern until counted across the codebase (`§4` step 9b).
- **Known WinForms traps:** read grid cells through `GridRowHelper` (column `Name` vs `DataPropertyName`), beware `(int)SelectedValue` with `short` ids, `Convert.ToDecimal` on `DBNull`, inclusive date ranges compared by `.Date`, `_cache.Clear()` must be inside the `IsSuccess` branch, `Form.ActiveControl` returns the container (use `KeyboardHelper.IsTextInputFocused`), and the line-entry grid owns `Enter` (`RULE-N153`). Full register: `AGENTS.md` §10.1 and §2.33.
- **TASK-053 is an open inventory blocker** (`ActualQuantity` vs difference in the real backend — sensitive, needs written owner approval); the adaptive policy task is `TASK-054` (do not confuse ids).
- **AGENTS.md restructuring is postponed** (`TASK-048`/`TASK-052` Phase 6) due to missing plan/tool limits; do not attempt it as part of an unrelated task.
- **Stage A mock certification is the gate for owner handover** (`mock-qa` verdict `مؤهل للمراجعة`, `RULE-N175`); never hand a screen over without it.
- **No automatic commit/push:** owner approval is required for every Git operation.
