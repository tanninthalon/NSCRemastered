# Architecture

## Architectural Style

- Use event-driven singleton managers for cross-system runtime state.
- Put persistent manager components on the one `Manager` GameObject in `MainScene`.
- Use `public static X Instance { get; private set; }` for singleton access.
- Guard duplicates in `Awake`; destroy only the duplicate component owner and return.
- Use `DontDestroyOnLoad` only for managers that must survive `EvaluationScene` or menu transitions.
- Communicate state changes through public verb-first APIs and C# events.
- Prefer `TryX` methods with `bool` results for expected failure.
- Avoid new service locators, scene-wide polling, and repeated `FindObjectsOfType` scans.
- Use Inspector references or ScriptableObject references for authored dependencies.
- Keep legacy string-ID fallbacks only for backward compatibility.

## Runtime Ownership

- `GameStateManager` owns navigation and interaction state.
- `RoomManager` owns room registration, prefab instantiation, room reuse, subroom history, transitions, and active dynamic content.
- `CameraController` owns focus, return, and room snap camera movement.
- `InspectionController` owns the currently inspected interactable and its inspection UI lifecycle.
- `ToolManager` owns exactly one equipped built-in tool or one equipped inventory item.
- `InventoryManager` owns the ordered runtime item list.
- `QuestManager` owns cloned runtime quest trees and completion propagation.
- `ReportManager` owns the cloned runtime case report, organ pages, collected clue IDs, auto-fill state, interpretation overlay, and signed state.
- `InvestigationPointsManager` owns the five hidden score categories.
- `OrganInvestigationManager` owns session-only inspected organ IDs and body/hub routing.
- `PopupManager` owns active popup placement and popup lifetime.
- `UIManager` owns generic panel instances and open/close tracking.
- `EvaluationController` reads surviving runtime state and owns the final typed evaluation sequence.

## Scene Lifecycle

- `MainMenu` starts the game through scene loading code.
- `MainScene` creates the gameplay `Manager`, UI, input, and initial room.
- `RoomManager` loads room prefabs inside `MainScene`; entering a room does not load another Unity scene.
- `ReportSignOffController` locks report interaction, fades to black, and loads `EvaluationScene`.
- Persistent report and score managers remain available to `EvaluationController` after the scene change.
- `EvaluationController` can load `MainMenu` after evaluation text finishes.
- Entering `MainScene` twice without destroying persistent managers must not create duplicate singleton state.

## Runtime Data Lifecycle

- `ReportManager.Awake` instantiates the `CaseReportSO` template.
- Prefilled organ pages are also runtime clones.
- New organ pages are runtime `OrganReportSO` instances keyed by exact organ ID.
- `QuestManager` recursively clones every top-level quest and subquest template.
- Quest runtime state must never write back to `.asset` templates.
- Inventory uses `ItemSO` references as definitions; possession is the runtime list membership.
- Collected clues are stored by unique `ClueID`; duplicate collection is intentionally ignored.
- Interpretation changes are overlays over report values, not permanent source-template edits.
- Organ inspected state and one-shot tool behavior state last for the play session.
- Pressing `0` resets the active room instance from its source prefab but does not reset all session managers.

## State Invariants

- Change navigation only through `GameStateManager.SetNavigationState`.
- Change interaction only through `GameStateManager.SetInteractionState`.
- `RoomController.RoomId` must exactly match the corresponding `RoomData.RoomId` and pooling key.
- Every `Interactable` requires a `Collider2D`.
- Click priority is sorting layer, sorting order, depth, hierarchy depth, then subclass depth.
- While inspecting, clicks outside the current inspection target hierarchy are rejected.
- A built-in tool and custom inventory item can never be equipped at the same time.
- Never assign `ToolType.CustomItem` directly; call `EquipItem` or `ToggleItem`.
- A clue must enter the report through `ReportManager.CollectClue`.
- A `ClueID` must be globally unique.
- Runtime report fields controlled by an interpretation overlay must not be edited behind `ReportManager`; changing interpretation can restore the saved pre-overlay value.
- A case signs only when cause, probable time, and a non-default manner are present.

## Dependency Rules

- Room prefabs may contain interactables, organ entries, dialogue click targets, and UI triggers.
- Interactables self-register through `InteractableRegistry` on enable and unregister on disable.
- `ClickInputHandler` asks the registry for the highest-priority hit and invokes that one object.
- `ToolInteractable` owns behavior definitions but delegates action execution to `ToolBehaviorExecutor`.
- Tool behavior may call report, quest, inventory, popup, score, and object-toggle public APIs.
- `ReportManager.OnReportUpdated` drives report UI, sign-off readiness, quest clue checks, and the automatic report-update popup.
- `QuestManager.OnQuestCompleted` drives quest UI and the automatic quest-completion popup.
- `OrganInvestigationManager` may use `SubroomInteractable` metadata but must remain the owner of organ-specific route decisions.
- `PopupManager` can instantiate any `PopupBase` prefab or activate an existing popup instance.
- `DialogueSequencePlayer` sequences dialogue, text popup, object toggles, waits, arbitrary prefabs, and click gates.

## Extension Boundaries

- Add content with ScriptableObjects and prefab wiring before adding hardcoded branches.
- Add a new persistent manager only if no existing manager owns that state.
- Add a focused component when behavior belongs to one prefab or one feature, rather than expanding a manager into a god object.
- Modify an existing owner when the behavior is a global policy of that owner, such as global tool auto-unequip in `ToolManager`.
- Do not add organ-specific logic to `SubroomInteractable`; keep it in the organ-investigation subsystem.
- Do not make popup-specific animation logic part of `PopupManager`; each `PopupBase` subclass owns its animation.
- Do not make report displays own report data; they render `ReportManager.CurrentReport`.

## Error Strategy

- Log a warning and return `false` or `null` for missing runtime prerequisites.
- Log an error for invalid authored configuration that prevents a system from functioning.
- Avoid exceptions for duplicate clue IDs, unavailable interpretations, missing popup prefabs, or failed expected interactions.
- Preserve diagnostic logs around room registration, tool equip, popup placement, dialogue target resolution, and report changes.
- Do not hide a warning without repairing the missing dependency that caused it.

