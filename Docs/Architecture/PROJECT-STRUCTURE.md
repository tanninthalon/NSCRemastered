# Project Structure

## Directory Layout

```
Assets/
  Scripts/
    Core/           GameStateManager, NavigationState, InteractionState enums, dev reset hotkey
    Room/           RoomData (SO), RoomController, RoomManager (pooling/transitions)
    Interaction/    Interactable, InteractableRegistry, SubroomInteractable, ToolInteractable(+Behavior), InspectionController
    Input/          ClickInputHandler (New Input System raycasts)
    Camera/         CameraController (tween to room / inspect focus)
    Tools/          ToolManager, ToolType enum
    Inventory/      InventoryManager, ItemSO
    Quest/          QuestSO (tree), QuestManager, QuestBoxUI/QuestEntryUI
    Investigation/  InvestigationPointsManager (5 scoring categories)
    OrganInvestigation/ Hub <-> body dual-entry into reusable organ subrooms
    UI/             GameUIController (state-driven visibility, tray/case-file slide panels), UIManager (generic panel pool), UIPanelTrigger
      Dialogue/     DialogueFormatParser (inline markup), DialogueBoxController, DialogueSequencePlayer (scripted steps), DialogueSequenceClickTarget
      Popup/        PopupManager (placement-based popup pool), PopupBase, TextPopupController
      Report/       CaseReportSO, ClueData, ReportManager (the autopsy report — largest subsystem), OrganReportSO/Display, InterpretationDefinitionSO, ReportPaperController/Display, ReportSignOffController
      Evaluation/   EvaluationController (post-signoff scored cinematic screen)
  RoomData/ Items/ Quests/ CluesData/ Organs/ Interpretation/ ReportData/   ScriptableObject content assets
  Rooms/          Room prefabs (one folder per room, background + interactables as children)
  Scenes/         MainScene, MainMenu, EvaluationScene
  UIPrefab/       Popup/panel/report/tool-tray prefabs
  _Recovery/      Stray leftover files — do not treat as canonical content
```

## Namespaces

Namespaces mirror folders: `NSC.Core`, `NSC.Room`, `NSC.Interaction`, `NSC.Input`, `NSC.Camera`, `NSC.Tools`, `NSC.Inventory`, `NSC.Quest`, `NSC.Investigation`, `NSC.OrganInvestigation`, `NSC.UI`, `NSC.UI.Dialogue`, `NSC.UI.Popup`, `NSC.UI.Report`, `NSC.UI.Evaluation`.
