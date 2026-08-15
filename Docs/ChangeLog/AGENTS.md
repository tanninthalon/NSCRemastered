# Documentation Change Log

## Maintenance Rules

- Add the newest entry directly below this section.
- Use one entry per cohesive code/content change.
- Include date, scope, changed files/classes/assets, behavior before, behavior after, setup migration, test coverage, and remaining risks.
- Preserve historical entries even when behavior changes again.
- Update every owning topic before marking an entry complete.
- Use exact serialized field and enum names where relevant.
- Mark entries `Docs-only`, `Code`, `Prefab`, `Scene`, `Content`, or a combination.

## Entry Template

- Date: `YYYY-MM-DD`.
- Type: `Code | Prefab | Scene | Content | Docs-only`.
- Scope: short subsystem name.
- Changed: exact classes, APIs, assets, prefabs, or scenes.
- Before: prior observable behavior.
- After: new observable behavior.
- Setup migration: Inspector or content changes required; use `None` when not required.
- Validation: exact tests performed.
- Risks/gaps: unresolved or authored-but-unwired behavior.
- Docs updated: list topic paths.

## 2026-08-15 Documentation Baseline

- Type: `Docs-only`.
- Scope: repository-wide agent knowledge base.
- Changed: created master index plus architecture, systems, gameplay tutorial, case content, diagrams, outcomes, content pipeline, Editor setup, testing/debugging, and changelog topic guides.
- Before: project knowledge was spread across source code, serialized Unity assets, short root instructions, and conversation history.
- After: `Docs/` provides a topic-routed, bullet-first source for runtime ownership, setup, content, flows, outcomes, and maintenance.
- Setup migration: none.
- Validation: compared documentation against C# inventory, current scene wiring, asset inventory, recent source history, and local working-tree state.
- Risks/gaps: Unity play-mode validation was not run because this change modifies Markdown only; local uncommitted prefab/scene/content changes may continue evolving after the baseline.
- Docs updated: every file under `Docs/` and repository root `AGENTS.md` maintenance guidance.

## Baseline Behavior Inventory

- Architecture: one persistent Manager GameObject containing focused singleton manager components.
- Rooms: prefab-based loading/reuse with subroom history and active-room rebuild hotkey.
- Interaction: collider registry priority resolution with one winning interactable.
- Tools: exclusive tool/item equip and all-matching behavior execution.
- Report: runtime clone, unique clue IDs, main and organ updates, auto-fill, interpretation overlays, automatic update cue.
- Quest: runtime cloned trees, clue completion, parent propagation, collapsed dynamic rows, automatic completion cue.
- Organ investigation: body-to-specific-room-to-hub route with session visibility state.
- Dialogue: inline formatting language, typewriter modes/speed, one SFX, arbitrary sequence steps, direct/key click waits, temporary highlights.
- Popup: prefab instantiation or existing-object activation with anchor/custom/cursor placement.
- Evaluation: completeness-gated sign-off, fade scene transition, ordered typed fields, double-click skip, score-derived rank.

