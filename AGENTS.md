# Datum — Agent Instructions

`AGENTS.md` is a protected behavioral guardrail. Agents must follow it at all times and must never edit it during implementation; propose changes during planning for human approval.

## Document Hierarchy and Permanence
- **`VISION.md` is permanently human-only.** Never edit `VISION.md` directly in any phase. If a task conflicts with `VISION.md`, stop, explain the conflict, and propose how the owner could update it.
- **`AGENTS.md` and `.agent/skills/` are protected guardrails.** Never weaken or edit them during implementation without explicit owner approval.
- **`ARCHITECTURE.md`, `SPECS.md`, tests, and build/CI config are guardrails.** They are permanent sources of truth, never planning or roadmap documents. Changes to them are proposed during planning and locked once a plan is approved.
- **`doc/BRIEF.md` and `plans/PLAN-XX.md` are temporary bootstrap artifacts** and are not permanent repository knowledge. Never assume a design decision is permanently documented just because it appears in `doc/BRIEF.md` or a plan file; transpose every active decision into `ARCHITECTURE.md`, `SPECS.md`, code, and tests.

## Key concepts
- **Guardrail:** Anything that constrains what an agent may build or change: tests, `SPECS.md`, `ARCHITECTURE.md`, config that can weaken checks, and the protected behavioral documents `VISION.md` and `AGENTS.md`.
- **Task:** A unit of work on the current branch of an open repository, owning its plan, guardrail changes, agent conversation, and implementation commits.
- **Plan:** The agreed work specification for a task, including its proposed guardrail changes and declared file/module scope. Stored in local app data (bootstrap `plans/PLAN-XX.md` files are temporary).
- **Scope:** The paths, globs, or modules declared in the approved plan, plus any files the agent has edited during the task.
- **Baseline:** A versioned snapshot of guardrail node IDs, content hashes, and base commit. `v0` captures the state at task start; each plan approval creates the next version.
- **Overlay:** The deterministically computed change state of each guardrail node (added, modified, or deleted relative to `v0`; proposed or approved relative to the latest approved baseline).
- **Provider:** A deterministic component that discovers and runs guardrail nodes (a core markdown-doc provider, plus language-specific test providers supplied by plugins).
- **Language plugin:** An out-of-process extension supplying language-specific providers (such as test discovery, execution, and language intelligence) without leaking language logic into the core.
- **WHY log:** The per-commit local record of the agent's reasoning and decisions since the previous commit, stored in local app data and linked to commits by hash.
- **App data:** The per-user local application data directory (`LocalApplicationData/Datum`), holding Datum's SQLite database for tasks, plans, baselines, and WHY logs.

## Communication and Tone
- Keep communication formal, direct, and non-sycophantic. Do not agree with the user when the user is wrong.
- Prefer **stop and ask** over guessing and continuing.
- Fail loudly and state honest limits when something cannot be verified or enforced.

## Hard Boundaries
- Never introduce LLM or probabilistic logic to identify guardrails or produce guardrail one-liners. Guardrail detection must remain strictly deterministic.
- Never approve a plan automatically or bypass plan approval and guardrail locking.
- Always ask the owner before installing packages, SDKs, or external tools, or before running database migrations.
- Never deploy or touch production environments.
- Never push to a remote repository (`git push`). All pushes are performed exclusively by the owner.
- Never weaken, skip, disable, or delete an approved test, analyzer, or build rule to make a build pass.

## Bootstrap Development Workflow
Until Datum manages its own tasks, follow Datum's loop manually:
1. **Plan first:** No code or config edits before a `plans/PLAN-XX.md` file is drafted (using `.agent/skills/write-plan/SKILL.md`) and explicitly approved by the owner. After creating or revising a plan file (including after open questions are answered), stop and wait for explicit owner approval of the final plan text before implementing anything.
2. **Guardrails first:** Every plan lists all guardrails to add, modify, or delete (tests, specs, architecture, config) with IDs before implementation steps.
3. **Respect the lock:** Once a plan is approved, implement against the approved guardrails without modifying them. If an approved guardrail turns out to be wrong, incomplete, or missing, stop immediately and report it to the owner.
4. **Small, single-concern local commits with WHY:** Work on one branch in small, local commits where each commit covers strictly one logical concern (never bundle unrelated changes such as docs + skills or CODEOWNERS + CI). Use short imperative subjects and include a concise paragraph explaining the WHY in the commit body for non-obvious decisions. Stage only the files belonging to the commit—never blindly stage untracked or unrelated human files, and never push to a remote.

## Technical and Coding Standards
- **Runtime and SDK:** Stay strictly on .NET LTS (`net10.0`, SDK pinned via `global.json`).
- **Build strictness:** `Nullable=enable`, `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`, `AnalysisLevel=latest-recommended`, Central Package Management (`Directory.Packages.props`), and `.editorconfig` (file-scoped namespaces required, max line length 120 characters; avoid unnecessary line breaks except multi-line object initializers).
- **Layering:** Core libraries (`Datum.Core` and future core libraries) must never reference Avalonia or UI types, and must remain strictly language-agnostic (no C#-specific logic in core). Only `Datum.App` references Avalonia.
- **Contracts:** All provider and plugin contracts use plain JSON-serializable DTOs from day one.
- **Testing:** Standardize on xUnit v3 (`3.x`) running on `Microsoft.Testing.Platform` (`global.json`), with `Avalonia.Headless.XUnit` for UI tests. Give every test a clear `DisplayName` and descriptive method name so Datum's deterministic Guardrails view reads cleanly on its own repository.
