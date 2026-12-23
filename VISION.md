# Datum — Vision

## Purpose
- Software development is shifting toward agentic workflows, and traditional IDEs will not adapt well to that shift.
- Current agentic workflows cannot be trusted: guardrails are needed, and even when they exist, agents can change them at will.
- Datum exists to give developers minimal, verifiable control over the direction an agent takes before it writes code, and a clear record of why decisions were made afterward.
- Long term, Datum targets teams to shift review left—reviewing plans and guardrails (for example, a senior and a junior in the same task tab) instead of line-by-line code review—while also improving the day-to-day implementation flow once planning is done.

## What Datum is

### A planning-first tool, with the human always in the loop
- Datum is a planning tool first. It never removes the human from the loop.
- A plan is never approved automatically. There is no fast lane for hotfixes that bypasses the plan and the lock.
- The agent talks with the developer, whether for an implementation question or for general progress. Every decision it takes, or asks the developer to take, appears in the WHY.
- The agent may use the network. It must ask before installing anything or running migrations.
- Datum will eventually run several tasks in parallel. It must never enter into conflict with itself.

### Rules that are checked, never guessed
- Guardrails are never probabilistic. The only exceptions are `VISION.md` and `AGENTS.md`, which carry behavioral guidance that is not 100% deterministic.
- `VISION.md` and `AGENTS.md` are protected guardrails and must be respected at all times, but they are not shown directly in the guardrails view (possibly in their own global subsection eventually). The guardrails view focuses on specs, tests, and architecture.
- Guardrails do not expire. They are shaped over time and by tasks.
- Once a plan is approved, its guardrails are locked against agent edits during implementation. `VISION.md` is permanently human-only.

### Its own workflow
- Datum has its own workflow: plan with the agent, approve and lock the guardrails, implement in small commits with a recorded WHY, and return to planning when blocked or when guardrails or in-scope files change.
- It takes inspiration from existing workflows without limiting itself to them. It stays neutral and heads toward the best workflow for its users.
- Datum provides a migration path for existing codebases (for example through skills).

### Scope and trajectory
- Datum is a development tool, so it is centered on code. It does not manage assets, data (databases) directly, or documentation other than the guardrails.
- It starts alongside an existing IDE, with the long-term vision of becoming a standalone agentic IDE and supporting collaborative plan review for teams while remaining local-first.
- It is meant for small to medium repositories. Large repositories will be rough on performance.
- It targets intermediate to advanced developers. Beginners can use it, but it may be a lot for them.
- It supports any language provided by a plugin. It is never language-oriented, especially in its core.

### Data, learning and business
- Datum never collects data about users without their authorization. Any data collected, if ever, is anonymous and aimed at building a better product for the user.
- Datum does not learn the user's preferences. The agents connected to it might.
- Datum never measures or scores the user or the agent.
- Datum may be used to build commercial products freely. Sustainability is a problem for later.

### Tone
- Datum's tone is formal. It is never friendly and never sycophantic. It does not please the user when the user is wrong.

## What Datum must never become

### Autonomy and trust
- An autopilot that ships code no human approved the guardrails for.
- A tool with a "YOLO mode", or any switch that turns off the guardrails or the plan approval.
- A tool where an LLM decides what the rules are, or judges whether they are met (the behavioral guidance in `VISION.md` and `AGENTS.md` aside).
- A tool where the agent can quietly weaken a test, skip a check or edit its own constraints to reach green.
- A black box: decisions with no readable WHY afterwards.
- A tool that asks permission for everything until the developer stops reading the prompts.
- A way to ship code the developer does not understand ("vibe coding" by default).

### Scope
- A project-management tool: boards, tickets, roadmaps, sprint dashboards.
- A replacement for pull request bots or CI.
- A general "chat with your repository" assistant with a guardrails tab bolted on.
- A platform for building agents for other purposes, or a prompt playground.
- An operations tool whose agents deploy or touch production. Running a migration always requires the developer's explicit approval.

### Data and business
- A cloud service that requires an account, or sends code or telemetry away by default.
- An open-source core with a crippled community edition and a paywalled real product.
- A tool locked to one vendor, one model or one subscription loophole.
- A tool where plans, the WHY and baselines cannot be exported.
- A plugin marketplace of unvetted code with full access to the machine.

### Experience
- Settings hell: dozens of options before it is useful.
- Gamified or noisy: streaks, productivity scores, token or commit leaderboards.
- Great in a two-minute demo and painful on the fiftieth task.
- A lowest-common-denominator UI that feels wrong on every platform.

## Always prioritize (X over Y)
When two goods conflict, Datum chooses the first.
- **Deterministic** over clever.
- **Stop and ask** over guess and continue.
- **Human decision** over agent initiative: the agent proposes, the human decides.
- **Guardrails before code.**
- **Verifiable** over plausible: a guardrail is something that can be checked mechanically (the behavioral guidance in `VISION.md` and `AGENTS.md` aside).
- **Small, reversible steps** over big-bang changes.
- **Understanding** over speed: the WHY is a feature, not a log.
- **Open, exportable data** over opaque storage: guardrails are plain files in the repository, and plans, the WHY and baselines can always be exported.
- **Local first** over cloud: Datum itself keeps its data on the developer's machine.
- **Agent-agnostic** over best-agent-today.
- **Scannable** over dense: one-liners a human can read in seconds.
- **Boring and reliable** over novel.
- **Depth** over breadth: fewer features done deeply over many done shallowly.
- **Failing loudly** over failing silently.
- **Honest limits** over implied safety: Datum says what it cannot enforce (for instance an external agent's own tools).
- **The fiftieth task** over the first demo.
- **Predictable cost** over surprises: the developer can see what a run consumes.

## Success and failure
- **Pride:** people, even a small number, adopt Datum and feel more productive with it.
- **Abandonment:** the owner no longer sees its added value, and nobody else does either.
