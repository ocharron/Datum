# Datum — Architecture

This document defines the decided architectural boundaries, module layout, and technical invariants of Datum. Each `PLAN-XX` expands the sections for the subsystems it introduces.

## System Overview and Layering
- Datum uses an in-process headless core referenced directly by the desktop UI (Decision A1).
- Core class libraries must remain free of UI framework types; `Datum.App` is the sole project referencing Avalonia.
- The core must remain strictly language-agnostic: zero C#-specific logic may live in the core. Language-specific discovery, build, test, and language-intelligence capabilities belong exclusively in language plugins.
- Extensibility lives at the out-of-process plugin boundary rather than the UI boundary.

## Repository Layout

### Active Projects
- `src/Datum.Core` — UI-free, language-agnostic domain types and shared core primitives.
- `src/Datum.App` — Cross-platform Avalonia 12 desktop application (`net10.0`, `CommunityToolkit.Mvvm`).
- `tests/Datum.Core.Tests` — xUnit v3 unit and architecture-invariant tests for `Datum.Core`.
- `tests/Datum.App.Tests` — xUnit v3 + `Avalonia.Headless.XUnit` tests for `Datum.App`.

### Planned Modules (Added Per Plan)
- `src/Datum.Guardrails` — Guardrail node model, deterministic markdown-doc provider, doc format spec/linter, baselines, H1 proposal patches, and overlay computation.
- `src/Datum.Git` — `IGitClient` abstraction backed by the `git` CLI (no LibGit2Sharp for MVP).
- `src/Datum.Storage` — Local SQLite persistence (`Microsoft.Data.Sqlite`) in `LocalApplicationData/Datum` with versioned schema migrations.
- `src/Datum.Agents` — `IAgentProvider` abstraction, ACP client, Datum's own agent loop, and Datum-owned tool boundary.
- `src/Datum.PluginHost` — Out-of-process plugin lifecycle manager, permission enforcement, and JSON-RPC/MCP transport.
- `src/Datum.Sdk` — Public, semantically versioned plugin contracts and plain JSON-serializable DTOs (`Datum.*` NuGet prefix).
- `plugins/Datum.Plugin.CSharp` and `plugins/Datum.Plugin.Java` — First-party language plugins written in C# and developed in parallel to cross-check language-agnostic contracts. Third-party plugins may be written in any language.

### Supporting Directories
- `plans/` — Bootstrap plan files used only until Datum manages its own plans in local app data.
- `.agent/skills/` — Bootstrap workspace skills (`write-plan`, `write-specs`); built-in Datum skills will later ship inside Datum (Decision K1).

## Product Views and MVP Boundary
- For the MVP, Datum complements an existing IDE rather than replacing it: no file editor, file viewer, git diff viewer, project explorer, or terminal view.
- MVP views: Chat with the agent, Plan viewer, Guardrails viewer (primary investment), and Task progression viewer (commit tree with changed file names and rendered markdown WHY).
- An "Open in IDE" action launches files/locations from guardrails and commits via a configurable command template defaulting to `code --goto {file}:{line}`.
- Markdown rendering (chat, plan, WHY) uses Markdig with custom Avalonia controls (Decision M1).
- Post-MVP design anchors preserved in the architecture: `IEditorSurface` backed by AvaloniaEdit + TextMate (Decision E3), synchronized DiffPlex diff panes (Decision D1), platform-abstracted headless PTY terminal, multi-task tabs, and local-first collaborative plan review.

## Guardrails Subsystem
- Guardrails are modeled as a single language-neutral tree of nodes (id, kind, title, one-liner, source location, mutability flag, children); execution results stream separately keyed by node id.
- Guardrail identification and one-liner generation must be strictly deterministic with zero LLM interpretation.
- `VISION.md` and `AGENTS.md` are protected behavioral guardrails respected at all times, but are not displayed directly in the Guardrails view (at most in a separate global subsection later); the Guardrails view focuses on specs, tests, architecture, and config guardrails.
- Markdown guardrail docs are parsed deterministically from the Markdig AST (headings nest, atomic bullets are leaves) with explicit stable IDs and an executable spec and linter.
- Test guardrails use a hybrid deterministic strategy: static syntax scan for fast display plus test-runner discovery to confirm, using fully qualified test names with parameters as IDs.
- Provider contracts use JSON-RPC methods (`discover`, `getChildren`, `run`, `changed` notification) and plain JSON-serializable DTOs from day one.
- Visual state contract for Guardrail cards: yellow = modified, green = added, red = deleted (compared to task baseline v0); dotted border with tinted background = proposed, solid border with defined background = approved (compared to latest approved baseline); non-color cues, collapsed rollups, and ghost cards for deleted nodes.
- Plan view "modified" status uses normalized content comparison (ignoring whitespace and comments); agent lock enforcement uses strict file-level byte hashes (including test helpers, fixtures, and guardrail config files).

## Task Workflow, Locking, and Stop Rules
- The core models each task as a persisted state machine (`drafting`, `locked`, `implementing`, `blocked`, `done`) operating on one open repository at a time on its current branch.
- Proposed guardrail edits are stored as patches in app data (Decision H1) against the baseline commit and evaluated on disposable scratch copies/worktrees; repository guardrail files are modified only upon human plan approval.
- Lock enforcement is layered: host tool-layer write denial, OS-level read-only or sandboxed protection, pre-acceptance file-hash integrity checks, and verification that all locked tests remain discovered and executed.
- Four stop causes return a task from implementing to planning: three agent-raised reasons via an explicit flag tool (guardrail wrong, guardrail needed including additive ones, stuck) and one host-detected reason under Stop Rule S3 (human edits a guardrail, a file in plan-declared scope, or a file already edited by the agent).
- Unrelated human edits outside guardrails and S3 scope pass through untouched and are excluded from agent commits and WHY records.
- Failed implementation attempts are not tracked as branches or history: after re-planning, the owner chooses either to continue from the current workspace or start from scratch on the same branch (safely reverting only Datum's commits with `git reset --keep` after verifying commit ownership).

## Git, WHY Log, and Local Persistence
- Git operations go through `IGitClient` wrapping the `git` CLI; agent commits stage only files the agent modified. Commit hash handling must support both 40-character SHA-1 and 64-character SHA-256 Git repositories.
- Local app data (`Environment.SpecialFolder.LocalApplicationData/Datum`) stores a SQLite database (`Microsoft.Data.Sqlite`) with versioned schema migrations for tasks, plans, baselines, and commit WHY entries (Decision R1).
- WHY entries combine incremental `record_decision` entries with a per-commit reasoning summary, keyed by commit SHA with deterministic `git patch-id` remapping on history rewrites and a detached state for unmatched entries.
- All local app-data records (plans, baselines, WHY logs) must remain exportable.

## Agent Hosting and Skills
- All agents sit behind `IAgentProvider` (Decision C transitioning toward A).
- Implementation roadmap order: (1) Antigravity over ACP (`antigravity-acp` / `agy acp`), (2) Gemini API running Datum's own agent loop, (3) Claude Code over ACP, (4) Claude Code API.
- Provider selection lives in user settings; each provider declares its configuration requirements and must be configured before selection.
- Datum-owned tools (`validate_doc`, `record_decision`, commit tool, flag tool, lock checks) live outside providers—exposed in-process to Datum's loop and over MCP to external agents.
- Built-in Datum skills are versioned alongside the linter inside Datum and exposed through the agent provider, with human-only repository overrides (Decision K1).

## Plugin System
- Plugins run out-of-process as child processes communicating via JSON-RPC over stdio using MCP as the base protocol plus Datum-specific methods, and LSP for language intelligence (Decision B2).
- Each plugin supplies a manifest declaring id, version, required host API version, activation events, and requested permissions enforced by the host with user consent.
- Plugin UI extensions start with declarative contribution points tailored to Datum's core views (Decision P1).

## Build, Test, and CI Baseline
- Target framework: `net10.0` (LTS), SDK pinned via `global.json` (`10.0.x` with `rollForward: latestFeature`).
- Central Package Management (`Directory.Packages.props`), shared strict properties (`Directory.Build.props` with `Nullable=enable`, `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`, `AnalysisLevel=latest-recommended`, and `EnableSourceLink=false` because .NET 10 SDK SourceLink rejects 64-character Git SHA-256 commit hashes), and `.editorconfig` enforcing file-scoped namespaces.
- Testing: xUnit v3 (`3.x`) executed through `Microsoft.Testing.Platform` (`global.json`), plus `Avalonia.Headless.XUnit` for headless UI tests.
- CI: GitHub Actions (`.github/workflows/ci.yml`) runs restore, Release build, and tests on `ubuntu-latest` with .NET `10.0.x`.
