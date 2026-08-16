# Class Diagram And Script Inventory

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
- Miscellaneous: `SceneLoader`, `LoadingSceneController`, and `MachinePulse`.
- If a new `.cs` file adds or removes a public class, enum, struct, or interface, update this inventory and the relevant relationship diagram.

## Class Responsibility Map

- Definition objects: `RoomData`, `ItemSO`, `QuestSO`, `CaseReportSO`, `ClueData`, `OrganDefinitionSO`, `OrganReportSO`, `ReportAutoFillDefinitionSO`, and `InterpretationDefinitionSO` hold authored data.
- State owners: singleton managers hold runtime session state and expose events.
- World adapters: interactable classes turn clicks and held equipment into public manager calls.
- UI controllers: display classes render manager state and forward explicit player choices.
- Transition controllers: `RoomManager`, `ReportSignOffController`, `SceneLoader`, and `EvaluationController` own movement between major contexts.
- Static helpers: `InteractableRegistry`, `ToolBehaviorExecutor`, and `DialogueFormatParser` provide focused stateless/global operations.
