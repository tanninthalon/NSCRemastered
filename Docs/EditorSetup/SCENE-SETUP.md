# Unity Scene And Manager Setup

## Project And Scene Setup

- Open with Unity `6000.4.4f1`.
- Use `Assets/Scenes/MainScene.unity` as gameplay bootstrap.
- Keep one GameObject named `Manager` in `MainScene` for persistent manager components.
- Keep `MainMenu`, `MainScene`, and `EvaluationScene` in Build Settings.
- Match scene-name strings used by `SceneLoader`, `ReportSignOffController`, and `EvaluationController` exactly.
- Do not use `Assets/_Recovery/` objects as canonical scene or prefab content.

## Manager GameObject Checklist

- Add `GameStateManager`.
- Add `RoomManager` and register every manager-loadable `RoomData`.
- Add `CameraController` or assign its scene camera owner according to current scene wiring.
- Add `InspectionController`.
- Add `ToolManager`.
- Add `InventoryManager`.
- Add `QuestManager` and its ordered top-level quest templates.
- Add `ReportManager` and assign `Assets/ReportData/Tutorial.asset` as report template for the current case.
- Add `InvestigationPointsManager`.
- Add `OrganInvestigationManager` and assign hub room ID plus hub content prefab.
- Add `PopupManager` and assign default parent, placement anchors, dialogue, text, and item-name prefabs.
- Add `UIManager` if generic panel triggers are used.
- Verify every singleton duplicate guard before entering play mode.
