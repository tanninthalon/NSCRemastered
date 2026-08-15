# NSC Remastered Knowledge Base

## Purpose

- Treat this file as the entry point for project discovery.
- Use the smallest relevant topic file before reading the full codebase.
- Treat code, scene YAML, prefab YAML, and ScriptableObject assets as runtime truth when documentation conflicts.
- Treat documentation as part of every behavior, setup, content, or workflow change.
- Baseline inspected on `2026-08-15` against commit `ea12808` plus the local working-tree changes present on that date.

## Fast Reading Map

- Read `Docs/Architecture/AGENTS.md` for ownership, lifecycle, dependencies, and non-negotiable invariants.
- Read `Docs/Systems/AGENTS.md` for the public behavior of every gameplay and UI system.
- Read `Docs/GameplayTutorial/AGENTS.md` for the player-facing loop, controls, and expected progression.
- Read `Docs/CaseContent/AGENTS.md` for the current case, quest tree, evidence, organs, and authored content.
- Read `Docs/Diagrams/AGENTS.md` for class, interaction, report, organ, and scene flow diagrams.
- Read `Docs/Outcomes/AGENTS.md` for sign-off gates, conclusions, score ranks, and failure or alternate outcomes.
- Read `Docs/ContentPipeline/AGENTS.md` before adding rooms, quests, clues, organs, tools, dialogue, or report content.
- Read `Docs/EditorSetup/AGENTS.md` for scene, Manager, prefab, UI, and Inspector wiring.
- Read `Docs/TestingDebugging/AGENTS.md` for test matrices, diagnostic logs, and known hazards.
- Read `Docs/ChangeLog/AGENTS.md` for documentation history and the required update format.

## Project Snapshot

- Engine: Unity `6000.4.4f1`.
- Genre: 2D forensic-investigation adventure game.
- Namespace root: `NSC`.
- Bootstrap gameplay scene: `Assets/Scenes/MainScene.unity`.
- Other scenes: `Assets/Scenes/MainMenu.unity` and `Assets/Scenes/EvaluationScene.unity`.
- Runtime rooms are prefabs loaded and reused by `RoomManager`; they are not Unity scenes.
- Persistent services live as singleton components on the `Manager` GameObject in `MainScene`.
- Runtime report, organ report, quest, inventory, score, and inspected-organ state is session data.
- ScriptableObject assets are templates or content definitions and must not be mutated during play.
- There is no automated test suite or CI; validation is Unity play-mode behavior plus Console logs.

## Source-Of-Truth Order

- Runtime behavior: C# under `Assets/Scripts/`.
- Live scene wiring: `Assets/Scenes/*.unity`.
- Live prefab wiring: `Assets/Rooms/`, `Assets/Organs/`, and `Assets/UIPrefab/`.
- Authored data: `.asset` files under `Assets/RoomData/`, `Assets/Quests/`, `Assets/CluesData/`, `Assets/ReportData/`, `Assets/Items/`, and `Assets/Interpretation/`.
- Intended behavior and setup: this `Docs/` tree.
- Recovery files: `Assets/_Recovery/` are not canonical.

## Documentation Contract

- Update the relevant topic `AGENTS.md` in the same change as any behavior, API, Inspector field, scene, prefab, or content change.
- Add a detailed entry to `Docs/ChangeLog/AGENTS.md` for every documentation-affecting change.
- Record exact class names, public APIs, enum members, asset paths, IDs, default values, and lifecycle effects.
- Mark incomplete or authored-but-unwired content as a gap; never describe it as live.
- Mark design intent separately from current implementation.
- Keep bullets direct and avoid repeating information already owned by another topic.
- Link to the owning topic instead of copying large sections.
- Update diagrams whenever ownership, event flow, or scene/room transitions change.
- Update test cases whenever a new branch or outcome is introduced.
- Never silently remove obsolete details; move them into a dated changelog entry and replace them with current behavior.

## Change Classification

- Architecture change: update `Architecture`, `Diagrams`, `TestingDebugging`, and `ChangeLog`.
- Gameplay-system change: update `Systems`, relevant diagrams, tests, and `ChangeLog`.
- Player-flow change: update `GameplayTutorial`, `Outcomes`, tests, and `ChangeLog`.
- Content-only change: update `CaseContent`, relevant setup/pipeline page, tests, and `ChangeLog`.
- Inspector or prefab change: update `EditorSetup`, `ContentPipeline`, tests, and `ChangeLog`.
- New outcome or rank: update `Outcomes`, `GameplayTutorial`, tests, and `ChangeLog`.

## Current High-Risk Drift

- `OrganInvestigationManager` uses hub ID `organs`, while the authored hub `RoomData` has previously appeared as `organ`; verify exact IDs before changing room flow.
- More `RoomData` assets exist than are registered in the current `MainScene` `RoomManager` list.
- The quest tree has many newly authored child assets, but clue-completion wiring must be checked asset by asset before assuming automatic completion.
- Organ hub visibility is manually mapped by organ ID; a valid organ prefab does not automatically make it appear in the hub.
- Popup prefab calls instantiate and destroy instances; generic UI panels are the subsystem that uses prefab-keyed reuse/tracking.
- The local working tree contained uncommitted scene, prefab, quest, and organ changes at this baseline.

