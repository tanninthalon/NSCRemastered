# Architecture Spine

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

## Error Strategy

- Log a warning and return `false` or `null` for missing runtime prerequisites.
- Log an error for invalid authored configuration that prevents a system from functioning.
- Avoid exceptions for duplicate clue IDs, unavailable interpretations, missing popup prefabs, or failed expected interactions.
- Preserve diagnostic logs around room registration, tool equip, popup placement, dialogue target resolution, and report changes.
- Do not hide a warning without repairing the missing dependency that caused it.
