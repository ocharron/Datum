---
name: write-plan
description: >-
  Use this skill when drafting or updating a Datum implementation plan under
  plans/PLAN-XX.md before writing any code or modifying repository configuration.
---

# Write Plan

Draft a concise, verifiable implementation plan for Datum before making code or configuration changes.

## Rules
1. Create one plan at a time at `plans/PLAN-XX.md` using [plan-template.md](./resources/plan-template.md).
2. Always check `VISION.md`, `AGENTS.md`, and `ARCHITECTURE.md` first. Never propose edits to `VISION.md` inside a plan; flag conflicts to the owner instead.
3. Define **Scope** deterministically using concrete paths, globs, or modules.
4. Define **Guardrails to add, modify, or delete** BEFORE implementation steps, listing every test, spec, doc, or config guardrail as a scannable one-liner with an ID.
5. Explicitly list any NuGet packages, SDKs, external tools, or database migrations that require owner approval before installation or execution.
6. Surface unresolved technical or product ambiguities under **Open questions** rather than guessing.
7. After creating or updating `plans/PLAN-XX.md` (including after open questions are answered or feedback is applied), keep status as `Draft — awaiting approval` and stop. Wait for the owner to review, edit, and explicitly approve the final plan before starting any implementation or modifying guardrails.

## Verification
- Every section in [plan-template.md](./resources/plan-template.md) is present and concrete.
- Every guardrail listed can be verified mechanically (except behavioral updates to `AGENTS.md`).
- Scope covers every file the implementation steps will touch.
- No approved guardrails from prior plans are silently weakened or removed.
