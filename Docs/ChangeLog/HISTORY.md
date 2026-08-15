# Documentation History

This file records repository-wide documentation baselines and major reorganizations. Routine code or content changes do not require an entry here.

## 2026-08-16 Per-Topic Documentation Split

- Type: `Docs-only`.
- Scope: repository-wide documentation structure.
- Changed: split every single-file-per-folder document into multiple topic-named files, matching the `D:\Midnight-Rider` pattern; `Docs/INDEX.md` now routes one row per topic file; directory tree and namespaces moved from root `AGENTS.md` into `Docs/Architecture/PROJECT-STRUCTURE.md`; added a `Docs/ContentPipeline/INDEX.md` authoring router.
- Before: every topic folder contained exactly one file (`Architecture/ARCHITECTURE.md`, `Systems/SYSTEMS.md`, `Diagrams/SYSTEM-DIAGRAMS.md`, and so on), forcing agents to read the whole topic to find one subsystem.
- After: one file per sub-topic (per system, per flow, per authoring type, per outcome area). Example: `Docs/Systems/` now has 13 files including `QUESTS.md`, `REPORT-AND-CLUES.md`, `ORGAN-INVESTIGATION.md`.
- Setup migration: none; content bullets were moved verbatim, no runtime or Unity assets were changed.
- Validation: grepped for stale document paths, verified every Markdown link in `Docs/INDEX.md` and the ContentPipeline router resolves to an existing file.
- Risks/gaps: Markdown-only restructuring; Unity play-mode behavior was not revalidated; uncommitted working-tree changes from the previous baseline still apply.
- Docs updated: every file under `Docs/`, root `AGENTS.md`, and this history.

## 2026-08-15 Documentation Structure Correction

- Type: `Docs-only`.
- Scope: repository-wide documentation structure and agent discovery.
- Changed: moved knowledge out of topic `AGENTS.md` files into clearly named Markdown documents and made `Docs/INDEX.md` the only documentation router.
- Before: every knowledge page was named `AGENTS.md`, which mixed durable project knowledge with directory-scoped agent instructions and made progressive discovery ambiguous.
- After: root `AGENTS.md` routes directly to `Docs/INDEX.md`, which selects named architecture, system, gameplay, case, diagram, outcome, authoring, setup, and testing documents.
- Setup migration: none.
- Validation: compared the structure with `D:\Midnight-Rider`, checked obsolete routes, and verified every local Markdown link resolves.
- Risks/gaps: Markdown-only restructuring; runtime behavior and Unity serialization were not changed or revalidated.
- Docs updated: root `AGENTS.md`, `Docs/INDEX.md`, all renamed topic documents, and this history.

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

