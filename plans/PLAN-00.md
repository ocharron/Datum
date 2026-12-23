# PLAN-00: Repository Scaffold, Conventions, Core Docs, and Bootstrap Skills

**Status:** Completed

## Goal
Establish the baseline repository structure, .NET 10 / Avalonia 12 build and test conventions, GitHub Actions CI pipeline, permanent root guardrails (`AGENTS.md` and `ARCHITECTURE.md`), and bootstrap `.agent/skills/` so all subsequent plans execute on a deterministic, verified foundation.

## Scope
- Root solution and build configuration:
  - `Datum.slnx`
  - `global.json`
  - `Directory.Build.props`
  - `Directory.Packages.props`
  - `.editorconfig`
- Repository metadata and CI:
  - `.github/CODEOWNERS` (renamed from `.github/CODEOWNERS.md`)
  - `.github/workflows/ci.yml`
- Permanent documentation:
  - `AGENTS.md`
  - `ARCHITECTURE.md`
- Active source projects:
  - `src/Datum.Core/**`
  - `src/Datum.App/**` (renamed from `src/Datum.UI/**`)
- Active test projects:
  - `tests/Datum.Core.Tests/**`
  - `tests/Datum.App.Tests/**`
- Bootstrap agent skills:
  - `.agent/skills/write-plan/**`
  - `.agent/skills/write-specs/**`

## Guardrails to add, modify, or delete

### Added
- `CFG-001` — `global.json` pins the .NET 10 LTS SDK (`10.0.x` with `rollForward: latestFeature`) and enables `Microsoft.Testing.Platform` as the `dotnet test` runner; `Directory.Build.props` enforces `net10.0`, nullable reference types, `TreatWarningsAsErrors=true`, `ImplicitUsings=enable`, and latest C# analysis defaults across all projects.
- `CFG-002` — `Directory.Packages.props` enables Central Package Management (`ManagePackageVersionsCentrally=true`) with all package versions managed centrally.
- `CFG-003` — `.editorconfig` enforces file-scoped namespaces and baseline C# formatting and code-style rules.
- `CFG-004` — `.github/workflows/ci.yml` builds the solution and runs all tests on `ubuntu-latest` for pushes and pull requests.
- `CFG-005` — `.github/CODEOWNERS` replaces `.github/CODEOWNERS.md` so GitHub recognizes and enforces code ownership.
- `DOC-001` — `AGENTS.md` defines mandatory agent rules, tone, approval boundaries (`VISION.md` human-only, guardrails locked during implementation, ask before installing packages or running migrations), bootstrap workflow, and .NET/testing conventions.
- `DOC-002` — `ARCHITECTURE.md` records the decided architectural boundaries, project layout, protocol choices, storage/git rules, and invariants transposed from `doc/BRIEF.md`.
- `SKL-001` — `.agent/skills/write-plan/SKILL.md` (with plan template) defines the required structure and rules for authoring `plans/PLAN-XX.md`.
- `SKL-002` — `.agent/skills/write-specs/SKILL.md` (with draft spec template) defines the draft atomic-bullet structure for `SPECS.md` ahead of the formal executable spec and linter in `PLAN-01`.
- `TST-001` — `Datum.Core.Tests`: `DatumCore_Assembly_Does_Not_Reference_Avalonia` verifies `Datum.Core` contains zero references to any `Avalonia` assembly.
- `TST-002` — `Datum.Core.Tests`: `DatumApplicationInfo_Name_Is_Datum` verifies core baseline metadata (`DatumApplicationInfo.Name == "Datum"`).
- `TST-003` — `Datum.App.Tests` (`Avalonia.Headless.XUnit`): `MainWindow_Opens_With_Datum_Title_And_ViewModel` verifies `MainWindow` initializes headlessly with `MainViewModel` and title `"Datum"`.
- `TST-004` — `Datum.App.Tests`: `MainViewModel_Provides_NonEmpty_Initial_Greeting` verifies `MainViewModel` initializes cleanly without UI runtime errors.

### Modified
- None.

### Deleted
- `.github/CODEOWNERS.md` (replaced by `.github/CODEOWNERS`).
- `src/Datum.Core/Class1.cs` (replaced by `DatumApplicationInfo.cs`).

## NuGet packages to add (requires approval)
Existing packages in `Datum.App` (moved to `Directory.Packages.props`):
- `Avalonia` `12.2.2`
- `Avalonia.Desktop` `12.2.2`
- `Avalonia.Themes.Fluent` `12.2.2`
- `Avalonia.Fonts.Inter` `12.2.2`
- `AvaloniaUI.DiagnosticsSupport` `2.2.3`
- `CommunityToolkit.Mvvm` `8.4.2`

New test packages to add in `Directory.Packages.props` (using Microsoft.Testing.Platform — no VSTest bridge packages needed; `Avalonia.Skia` is pulled transitively by `Avalonia.Desktop`):
- `Avalonia.Headless.XUnit` `12.2.2`
- `xunit.v3` (latest `3.x` compatible with `Avalonia.Headless.XUnit` `12.2.2`)

## Implementation steps
1. Rename `.github/CODEOWNERS.md` to `.github/CODEOWNERS`.
2. Rename `src/Datum.UI` to `src/Datum.App` (folder, `.csproj`, `RootNamespace`, all `Datum.UI` namespaces and XAML `x:Class` / `using:` references, and `Datum.slnx`), and add a `ProjectReference` from `Datum.App` to `Datum.Core`.
3. Add `global.json`, `Directory.Build.props`, `Directory.Packages.props`, and `.editorconfig` at the repository root, removing inline versions and duplicated properties from project files.
4. Replace `src/Datum.Core/Class1.cs` with `src/Datum.Core/DatumApplicationInfo.cs`.
5. Create `tests/Datum.Core.Tests` and `tests/Datum.App.Tests` (configured as `<OutputType>Exe</OutputType>` with `<UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>`, and `TestAppBuilder` for `Avalonia.Headless.XUnit`), add both to `Datum.slnx`, and implement guardrails `TST-001` through `TST-004` with descriptive test names.
6. Add `.github/workflows/ci.yml` running `dotnet restore`, `dotnet build --no-restore --configuration Release`, and `dotnet test --no-build --configuration Release` on `ubuntu-latest` with .NET `10.0.x`.
7. Author `AGENTS.md` and the `ARCHITECTURE.md` skeleton at the repository root, transposing all decided rules and architecture boundaries from `doc/BRIEF.md`.
8. Create `.agent/skills/write-plan/` (`SKILL.md` + `resources/plan-template.md`) and `.agent/skills/write-specs/` (`SKILL.md` + `resources/specs-template.md`).
9. Run `dotnet build` and `dotnet test` locally, verifying zero warnings and all tests passing, committing in small logical commits with WHY bodies.

## Out of scope
- Scaffolding inactive future projects (`Datum.Guardrails`, `Datum.Git`, `Datum.Storage`, `Datum.Agents`, `Datum.PluginHost`, `Datum.Sdk`, `Datum.Plugin.CSharp`, `Datum.Plugin.Java`) — each will be created in the PLAN that introduces it.
- Reserving `Datum` / `Datum.*` NuGet package IDs on nuget.org (manual portal action for the owner; checked via web search and neither `Datum` nor `Datum.Sdk` appears published).
- Any guardrail discovery, parsing, or UI shell work beyond the existing placeholder `MainWindow` (`PLAN-01` through `PLAN-03`).
- Multi-OS CI runners (`windows-latest`, `macos-latest`) — deferred until later.
- Modifying `VISION.md` (permanently human-only) or `.gitignore` (already fixed by the owner).

## Definition of done
- Every guardrail listed above (`CFG-001`–`CFG-005`, `DOC-001`–`DOC-002`, `SKL-001`–`SKL-002`, `TST-001`–`TST-004`) is in place and verified.
- `dotnet build` succeeds with zero warnings (`TreatWarningsAsErrors=true`).
- `dotnet test` discovers and passes all tests in `Datum.Core.Tests` and `Datum.App.Tests` (including Avalonia headless UI tests).
- No Avalonia references exist in `Datum.Core`.
- No references to `Datum.UI` remain in the solution or source code.

## Open questions (resolved)
1. **xUnit v3 version alignment:** Resolved — standardize both `Datum.Core.Tests` and `Datum.App.Tests` on `xunit.v3` (`3.x` compatible with `Avalonia.Headless.XUnit 12.2.2`).
2. **Local SDK vs. CI SDK:** Resolved — stay strictly on .NET 10 LTS both locally (installing .NET 10 SDK + pinning `global.json` to `10.0.x` with `rollForward: latestFeature`) and in GitHub Actions (`10.0.x`).
3. **Test runner & package additions:** Resolved — approved Option B (`Microsoft.Testing.Platform` in `global.json`), adding only `xunit.v3` (`3.x`) and `Avalonia.Headless.XUnit` (`12.2.2`).
