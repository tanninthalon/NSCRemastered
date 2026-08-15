# Architecture And Flow Diagrams

## Core Class Diagram

- This diagram shows ownership and high-value calls, not every serialized reference.

```mermaid
classDiagram
    class GameStateManager {
      +Instance
      +SetNavigationState()
      +SetInteractionState()
    }
    class RoomManager {
      +Instance
      +LoadRoom()
      +LoadSubRoom()
      +ReplaceSubRoom()
      +ExitSubRoom()
      +ResetActiveRoomFromPrefab()
    }
    class RoomController {
      +RoomId
      +SpawnDynamicContent()
      +ClearDynamicContent()
    }
    class InteractableRegistry {
      +Register()
      +Unregister()
      +GetTopInteractableAtPoint()
    }
    class Interactable {
      +OnInteract()
    }
    class SubroomInteractable
    class ToolInteractable
    class ToolBehaviorExecutor
    class ToolManager
    class InventoryManager
    class QuestManager
    class ReportManager
    class OrganInvestigationManager
    class PopupManager
    class EvaluationController

    RoomManager --> RoomController : instantiates and registers
    RoomManager --> GameStateManager : changes navigation
    InteractableRegistry o-- Interactable : runtime registry
    Interactable <|-- SubroomInteractable
    Interactable <|-- ToolInteractable
    ToolInteractable --> ToolManager : matches held tool or item
    ToolInteractable --> ToolBehaviorExecutor : executes all matches
    ToolBehaviorExecutor --> InventoryManager : give or consume
    ToolBehaviorExecutor --> ReportManager : collect clue
    ToolBehaviorExecutor --> QuestManager : complete quest
    ToolBehaviorExecutor --> PopupManager : dialogue or popup
    SubroomInteractable --> RoomManager : open subroom
    SubroomInteractable --> OrganInvestigationManager : organ route
    QuestManager --> ReportManager : reacts to collected clues
    EvaluationController --> ReportManager : reads final report
```

## Complete Script Class Inventory

- Core: `GameStateManager`, `GameSessionResetHotkey`, `NavigationState`, and `InteractionState`.
- Camera: `CameraController`.
- Room: `RoomData`, `RoomController`, and `RoomManager`.
- Input: `ClickInputHandler`.
- Interaction: `Interactable`, `InteractableRegistry`, `InspectionController`, `SubroomInteractable`, `ToolInteractable`, `ToolBehaviorEntry`, `InvestigationPointChangeEntry`, `BehaviorType`, and `ToolBehaviorExecutor`.
- Tools: `ToolManager` and `ToolType`.
- Inventory: `InventoryManager` and `ItemSO`.
- Investigation score: `InvestigationPointsManager` and `InvestigationPointCategory`.
- Quest: `QuestSO`, `QuestState`, `QuestManager`, `QuestBoxUI`, and `QuestEntryUI`.
- Organ investigation: `OrganInvestigationManager`, `OrganInvestigationEntry`, `OrganInvestigationHubController`, and `OrganHubEntryInteractable`.
- Popup: `PopupManager`, `PopupBase`, `TextPopupController`, `PopupView`, `PopupStylePreset`, `PopupRequest`, `PopupPlacement`, and `PopupKind`.
- Dialogue: `DialogueBoxController`, `DialogueFormatParser`, `DialogueFormatToken`, `DialogueFormatTokenType`, `DialogueAnimationMode`, `DialogueSequencePlayer`, `DialogueSequenceStep`, `DialogueSequenceStepType`, and `DialogueSequenceClickTarget`.
- Report data: `CaseReportSO`, `PrefilledOrganReportPage`, `ClueData`, `ClueFieldUpdate`, `OrganClueFieldUpdate`, `OrganDefinitionSO`, `OrganReportSO`, `ReportAutoFillDefinitionSO`, `OrganAutoFillUpdateBlock`, and `InterpretationDefinitionSO`.
- Report enums/data: `BodyDescription`, `BodyPart`, `MarkData`, `RigorState`, `MannerOfDeath`, `ReportField`, and `OrganReportField`.
- Report runtime/UI: `ReportManager`, `ReportPaperController`, `ReportPaperDisplay`, `CheckboxOption<T>`, `OrganReportDisplay`, `OrganTabButton`, `InterpretationStickyNoteController`, `InterpretationOptionButton`, `ReportMannerOfDeathClickTarget`, and `ReportSignOffController`.
- Evaluation: `EvaluationController` and `EvaluationRankTier`.
- General UI: `GameUIController`, `InspectionUIPanel`, `UIManager`, `UIPanelTrigger`, `UITransitionWorker`, `SlideAnimationType`, `TriggerAction`, `UIToolEquipButton`, `InventoryUIController`, `InventorySlotContainer`, `InventorySlotUI`, `MouseWheelOnlyScroll`, `UIDragHandle`, `UIDragProxy`, and `TransformableButton`.
- Miscellaneous: `SceneLoader` and `MachinePulse`.
- If a new `.cs` file adds or removes a public class, enum, struct, or interface, update this inventory and the relevant relationship diagram.

## Class Responsibility Map

- Definition objects: `RoomData`, `ItemSO`, `QuestSO`, `CaseReportSO`, `ClueData`, `OrganDefinitionSO`, `OrganReportSO`, `ReportAutoFillDefinitionSO`, and `InterpretationDefinitionSO` hold authored data.
- State owners: singleton managers hold runtime session state and expose events.
- World adapters: interactable classes turn clicks and held equipment into public manager calls.
- UI controllers: display classes render manager state and forward explicit player choices.
- Transition controllers: `RoomManager`, `ReportSignOffController`, `SceneLoader`, and `EvaluationController` own movement between major contexts.
- Static helpers: `InteractableRegistry`, `ToolBehaviorExecutor`, and `DialogueFormatParser` provide focused stateless/global operations.

## Bootstrap And Scene Flow

```mermaid
flowchart LR
    A["MainMenu scene"] -->|Start game| B["MainScene"]
    B --> C["Manager singletons initialize"]
    C --> D["RoomManager loads first room prefab"]
    D --> E["Gameplay loop"]
    E -->|TrySignCase succeeds| F["Signature and interaction lock"]
    F --> G["Full-screen fade"]
    G --> H["EvaluationScene"]
    H -->|Main menu button| A
```

## World Click Resolution

```mermaid
flowchart TD
    A["Left click"] --> B{"Pointer over UI?"}
    B -->|Yes| Z["UI handles click; world stops"]
    B -->|No| C["Registry samples Collider2D hits"]
    C --> D["Sort by visual and hierarchy priority"]
    D --> E{"Inside current inspection hierarchy?"}
    E -->|No| Z2["Reject click"]
    E -->|Yes| F{"Matching tool or item behaviors?"}
    F -->|Yes| G["Execute every matching behavior"]
    G --> H["Apply global auto-unequip policy"]
    F -->|No| I["Run base Interactable behavior"]
    I --> J["Zoom, UI event, or subroom route"]
```

## Clue To Report And Quest Flow

```mermaid
flowchart LR
    A["Tool behavior or lab result"] --> B["ReportManager.CollectClue"]
    B --> C{"ClueID already collected?"}
    C -->|Yes| D["Ignore duplicate"]
    C -->|No| E["Store ID and clue reference"]
    E --> F["Apply main field updates"]
    E --> G["Create or update organ page"]
    E --> H["Evaluate auto-fill definitions"]
    F --> I["OnReportUpdated"]
    G --> I
    H --> I
    I --> J["Refresh report UI"]
    I --> K["Refresh sign-off readiness"]
    I --> L["Quest clue requirement check"]
    I --> M["Automatic report popup"]
    L --> N["Complete eligible child quest"]
    N --> O["Complete parent when all children done"]
    O --> P["Automatic quest popup"]
```

## Organ Investigation Flow

```mermaid
flowchart TD
    A["Autopsy room body zoom"] --> B["Click organ body hitbox"]
    B --> C["OrganInvestigationEntry delegates"]
    C --> D["Mark organ inspected"]
    D --> E["Disable body visual and body hitbox"]
    E --> F["Load shared organ background plus specific content"]
    F --> G{"Leave specific room"}
    G -->|Opened from body| H["Replace route with organ hub"]
    H --> I["Show every inspected and mapped organ root"]
    I --> J["Click organ hub entry"]
    J --> F
    G -->|Opened from hub| H
```

## Interpretation And Sign-Off Flow

```mermaid
flowchart TD
    A["Collected clue IDs"] --> B["Resolve available interpretations"]
    B --> C["Player selects option"]
    C --> D["Restore previous overlay snapshot"]
    D --> E["Snapshot current affected fields"]
    E --> F["Apply selected interpretation updates"]
    F --> G["Report UI updates immediately"]
    G --> H{"Cause + probable time + valid manner?"}
    H -->|No| I["Signature hotspot hidden"]
    H -->|Yes| J["Signature hotspot active"]
    J --> K["TrySignCase"]
    K --> L["Signature visible; interaction locked"]
    L --> M["Fade and load EvaluationScene"]
```

## Dialogue Sequence Flow

```mermaid
flowchart TD
    A["Play sequence"] --> B["Read next step"]
    B --> C{"Step type"}
    C -->|Dialogue| D["Show formatted dialogue and await playback"]
    C -->|TextPopup| E["Show popup and await hide"]
    C -->|ToggleObjects| F["Enable and disable lists"]
    C -->|Wait| G["Wait configured seconds"]
    C -->|SpawnPrefab| H["Instantiate at configured parent and position"]
    C -->|WaitForTargetClick| I["Resolve direct refs and runtime keys"]
    I --> J["Show temporary target highlights"]
    J --> K{"Require all targets?"}
    K -->|Yes| L["Wait until each target clicked"]
    K -->|No| M["Continue after any target clicked"]
    D --> N["Next step"]
    E --> N
    F --> N
    G --> N
    H --> N
    L --> N
    M --> N
    N --> B
```

## Runtime Reset Scope

```mermaid
flowchart LR
    A["Press 0"] --> B["Remember active room source and ID"]
    B --> C["End inspection and unregister room"]
    C --> D["Destroy current room instance"]
    D --> E["Instantiate fresh room prefab"]
    E --> F["Re-register and enter fresh room"]
    F --> G["Keep runtime report, quests, inventory, score, and inspected-organ state"]
```
