---
name: write-specs
description: >-
  Use this skill when authoring or updating a SPECS.md guardrail document for a
  Datum module or feature so it remains deterministic, atomic, and ready for the
  Markdig guardrail parser and linter.
---

# Write Specs (Bootstrap Draft)

Author deterministic, scannable specification guardrails in `SPECS.md` files.

> Note: This is the bootstrap draft skill. In `PLAN-01`, the exact ID syntax and
> structural rules become an executable specification with a linter, and this
> skill will be updated and moved into Datum's built-in skills (Decision K1).

## Rules
1. Start from [specs-template.md](./resources/specs-template.md).
2. Use Markdown headings (`#`, `##`, `###`) exclusively for hierarchy: headings become nested guardrail cards in Datum.
3. Express every requirement as a single atomic bullet item (one verifiable rule per bullet). Do not combine unrelated requirements in one bullet.
4. Keep every bullet scannable as a one-liner, using normative keywords (`MUST`, `MUST NOT`, `SHOULD`, `MAY`) where helpful.
5. Write requirements so each can be checked deterministically by automated tests, static checks, or clear mechanical inspection—never subjective LLM judgement.
6. Assign a stable explicit ID prefix to each requirement once `PLAN-01` finalizes the ID syntax; until then, use a consistent module-prefixed ID (for example `[MOD-001]`) and never reuse or silently renumber IDs.
7. Never duplicate content from `VISION.md` or `ARCHITECTURE.md`; reference them if needed and keep module specs focused on verifiable behavior and contracts.

## Verification
- Every heading nests cleanly with no skipped heading levels (`#` -> `##` -> `###`).
- Every leaf rule is a single bullet item stating one testable requirement.
- No duplicate IDs exist within the document.
- No requirement relies on probabilistic or subjective evaluation.
