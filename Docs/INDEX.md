# Documentation Router

## Purpose

- Treat this file as the single entry point for project knowledge.
- Select the smallest document set needed for the task. Do not preload all documentation.
- Treat code, scene YAML, prefab YAML, and ScriptableObject assets as runtime truth when documentation conflicts.
- Baseline inspected on `2026-08-15` against commit `ea12808` plus the local working-tree changes present on that date; topic files reorganized on `2026-08-16` without content changes.

## Task Routes

| Task | Read |
| --- | --- |
| Architecture rules, style, invariants | [Architecture/ARCHITECTURE-SPINE.md](Architecture/ARCHITECTURE-SPINE.md) |
| Who owns which runtime state | [Architecture/OWNERSHIP.md](Architecture/OWNERSHIP.md) |
| Scene and runtime data lifecycles | [Architecture/LIFECYCLES.md](Architecture/LIFECYCLES.md) |
| Where to add new code versus content | [Architecture/EXTENSION-BOUNDARIES.md](Architecture/EXTENSION-BOUNDARIES.md) |
| Folder layout and namespaces | [Architecture/PROJECT-STRUCTURE.md](Architecture/PROJECT-STRUCTURE.md) |
| Navigation and interaction state | [Systems/CORE-STATE.md](Systems/CORE-STATE.md) |
| Room loading, subrooms, history | [Systems/ROOMS.md](Systems/ROOMS.md) |
| Click resolution, inspection, camera | [Systems/INPUT-AND-CAMERA.md](Systems/INPUT-AND-CAMERA.md) |
| Tools, items, behavior entries | [Systems/TOOLS-AND-INVENTORY.md](Systems/TOOLS-AND-INVENTORY.md) |
| Hidden investigation score | [Systems/INVESTIGATION-SCORE.md](Systems/INVESTIGATION-SCORE.md) |
| Quest trees and completion | [Systems/QUESTS.md](Systems/QUESTS.md) |
| Report fields, clues, auto-fill | [Systems/REPORT-AND-CLUES.md](Systems/REPORT-AND-CLUES.md) |
| Cause-of-death overlay | [Systems/INTERPRETATION.md](Systems/INTERPRETATION.md) |
| Body-to-hub organ routing | [Systems/ORGAN-INVESTIGATION.md](Systems/ORGAN-INVESTIGATION.md) |
| Popup placement and lifetime | [Systems/POPUPS.md](Systems/POPUPS.md) |
| Dialogue markup and sequences | [Systems/DIALOGUE-AND-SEQUENCING.md](Systems/DIALOGUE-AND-SEQUENCING.md) |
| Generic panels and UI triggers | [Systems/GENERIC-UI.md](Systems/GENERIC-UI.md) |
| Sign-off and evaluation | [Systems/SIGN-OFF-AND-EVALUATION.md](Systems/SIGN-OFF-AND-EVALUATION.md) |
| Class diagram, script inventory | [Diagrams/CLASS-DIAGRAM.md](Diagrams/CLASS-DIAGRAM.md) |
| Bootstrap and room-reset flows | [Diagrams/SCENE-AND-RESET-FLOW.md](Diagrams/SCENE-AND-RESET-FLOW.md) |
| Click decision flow | [Diagrams/CLICK-RESOLUTION-FLOW.md](Diagrams/CLICK-RESOLUTION-FLOW.md) |
| Clue to report to quest flow | [Diagrams/REPORT-QUEST-FLOW.md](Diagrams/REPORT-QUEST-FLOW.md) |
| Organ investigation flow | [Diagrams/ORGAN-FLOW.md](Diagrams/ORGAN-FLOW.md) |
| Interpretation and sign-off flow | [Diagrams/SIGN-OFF-FLOW.md](Diagrams/SIGN-OFF-FLOW.md) |
| Dialogue sequence flow | [Diagrams/DIALOGUE-FLOW.md](Diagrams/DIALOGUE-FLOW.md) |
| Case identity and correct answers | [CaseContent/CASE-OVERVIEW.md](CaseContent/CASE-OVERVIEW.md) |
| Authored room data inventory | [CaseContent/ROOM-CONTENT.md](CaseContent/ROOM-CONTENT.md) |
| Quest tree for the current case | [CaseContent/QUEST-TREE.md](CaseContent/QUEST-TREE.md) |
| Thai guide to the current case quests | [CaseContent/QUEST-GUIDE-TH.md](CaseContent/QUEST-GUIDE-TH.md) |
| Organ definitions and clue pattern | [CaseContent/ORGANS.md](CaseContent/ORGANS.md) |
| Specimens, items, lab results | [CaseContent/SPECIMENS-AND-LAB.md](CaseContent/SPECIMENS-AND-LAB.md) |
| Case content integrity rules | [CaseContent/CONTENT-INTEGRITY.md](CaseContent/CONTENT-INTEGRITY.md) |
| Current forensic tool interaction catalog | [CaseContent/TOOL-INTERACTION-CATALOG.md](CaseContent/TOOL-INTERACTION-CATALOG.md) |
| Add any content type (router) | [ContentPipeline/INDEX.md](ContentPipeline/INDEX.md) |
| Author rooms | [ContentPipeline/ROOMS.md](ContentPipeline/ROOMS.md) |
| Author interactables and tool behaviors | [ContentPipeline/INTERACTABLES.md](ContentPipeline/INTERACTABLES.md) |
| Author items and clues | [ContentPipeline/ITEMS-AND-CLUES.md](ContentPipeline/ITEMS-AND-CLUES.md) |
| Author organs | [ContentPipeline/ORGANS.md](ContentPipeline/ORGANS.md) |
| Author report auto-fill | [ContentPipeline/REPORT.md](ContentPipeline/REPORT.md) |
| Author quests | [ContentPipeline/QUESTS.md](ContentPipeline/QUESTS.md) |
| Author interpretations | [ContentPipeline/INTERPRETATIONS.md](ContentPipeline/INTERPRETATIONS.md) |
| Author dialogue and sequences | [ContentPipeline/DIALOGUE.md](ContentPipeline/DIALOGUE.md) |
| Author popups | [ContentPipeline/POPUPS.md](ContentPipeline/POPUPS.md) |
| Author evaluation outcomes | [ContentPipeline/EVALUATION.md](ContentPipeline/EVALUATION.md) |
| Scene setup and Manager checklist | [EditorSetup/SCENE-SETUP.md](EditorSetup/SCENE-SETUP.md) |
| Current MainScene wiring snapshot | [EditorSetup/WIRING-SNAPSHOT.md](EditorSetup/WIRING-SNAPSHOT.md) |
| Interactable and tool-button prefabs | [EditorSetup/INTERACTABLE-PREFABS.md](EditorSetup/INTERACTABLE-PREFABS.md) |
| Quest/report/sign-off/evaluation UI prefabs | [EditorSetup/UI-PREFABS.md](EditorSetup/UI-PREFABS.md) |
| Organ body and hub setup | [EditorSetup/ORGAN-BODY-AND-HUB.md](EditorSetup/ORGAN-BODY-AND-HUB.md) |
| Unity serialization safety | [EditorSetup/SERIALIZATION-SAFETY.md](EditorSetup/SERIALIZATION-SAFETY.md) |
| Controls and click decision order | [GameplayTutorial/CONTROLS.md](GameplayTutorial/CONTROLS.md) |
| Core loop and full autopsy procedure | [GameplayTutorial/CASE-LOOP.md](GameplayTutorial/CASE-LOOP.md) |
| Report and quest feedback | [GameplayTutorial/FEEDBACK.md](GameplayTutorial/FEEDBACK.md) |
| Dialogue markup reference | [GameplayTutorial/DIALOGUE-MARKUP.md](GameplayTutorial/DIALOGUE-MARKUP.md) |
| Organ and laboratory routes | [GameplayTutorial/ROUTES.md](GameplayTutorial/ROUTES.md) |
| Completion and evaluation flow | [GameplayTutorial/COMPLETION-AND-EVALUATION.md](GameplayTutorial/COMPLETION-AND-EVALUATION.md) |
| Sign-off gate and manner values | [Outcomes/SIGN-OFF-OUTCOMES.md](Outcomes/SIGN-OFF-OUTCOMES.md) |
| Correct and incorrect conclusions | [Outcomes/CASE-CONCLUSIONS.md](Outcomes/CASE-CONCLUSIONS.md) |
| Per-system outcome behavior | [Outcomes/SYSTEM-OUTCOMES.md](Outcomes/SYSTEM-OUTCOMES.md) |
| Rank thresholds and evaluation text | [Outcomes/EVALUATION-OUTCOMES.md](Outcomes/EVALUATION-OUTCOMES.md) |
| Reset and persistence outcomes | [Outcomes/RESET-AND-PERSISTENCE.md](Outcomes/RESET-AND-PERSISTENCE.md) |
| Validation policy and smoke test | [TestingDebugging/VALIDATION-POLICY.md](TestingDebugging/VALIDATION-POLICY.md) |
| Test matrices by subsystem | [TestingDebugging/TEST-MATRICES.md](TestingDebugging/TEST-MATRICES.md) |
| Logs, failure diagnosis, hazards | [TestingDebugging/LOGS-AND-DIAGNOSIS.md](TestingDebugging/LOGS-AND-DIAGNOSIS.md) |
| Documentation baseline and reorganizations | [ChangeLog/HISTORY.md](ChangeLog/HISTORY.md) |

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

## Documentation Notes

- Detailed knowledge belongs in the document that owns the topic, not in `AGENTS.md`.
- Add another clearly named Markdown file when a document becomes too broad, then add its route to this table.
- Keep each folder as a topic group with one file per sub-topic, not one file per folder.
- Update an owning document when implementation or authored setup makes its existing description incorrect.
- Keep intended behavior, implemented behavior, authored-but-unwired content, and known gaps distinct.
- History entries are optional except for repository-wide baselines and major documentation reorganizations.

## Current High-Risk Drift

- `OrganInvestigationManager` uses hub ID `organs`, while the authored hub `RoomData` has previously appeared as `organ`; verify exact IDs before changing room flow.
- More `RoomData` assets exist than are registered in the current `MainScene` `RoomManager` list.
- The quest tree has many newly authored child assets, but clue-completion wiring must be checked asset by asset before assuming automatic completion.
- Organ hub visibility is manually mapped by organ ID; a valid organ prefab does not automatically make it appear in the hub.
- Popup prefab calls instantiate and destroy instances; generic UI panels are the subsystem that uses prefab-keyed reuse/tracking.
- The local working tree contained uncommitted scene, prefab, quest, and organ changes at this baseline.
