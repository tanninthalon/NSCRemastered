# Unity Scene And Manager Setup

## Project And Scene Setup

- Open with Unity `6000.4.4f1`.
- Use `Assets/Scenes/MainScene.unity` as gameplay bootstrap.
- Keep one GameObject named `Manager` in `MainScene` for persistent manager components.
- Keep `MainMenu`, `MainScene`, and `EvaluationScene` in Build Settings.
- Match scene-name strings used by `SceneLoader`, `ReportSignOffController`, and `EvaluationController` exactly.
- Do not use `Assets/_Recovery/` objects as canonical scene or prefab content.

## Main Menu Settings

- `Assets/Scenes/MainMenu.unity` owns its own static `SettingsPanel` under the `MainMenu` canvas object; it is not instantiated procedurally.
- `NSC.UI.MainMenuController` is attached to the scene's `MainMenu` object and references the existing Settings and Quit buttons, the settings panel, its master-volume scrollbar, and its Back button.
- The Settings button reveals the authored panel. The scrollbar writes `AudioListener.volume` and persists the normalized value in `PlayerPrefs` under `NSC.MasterVolume`.
- The Quit button saves preferences then calls `Application.Quit()` in a built player. Unity Editor only logs the request because the editor cannot be quit by that API.
- `MainMenu > Start` targets `LoadingScene` after a `0.5` second input-animation delay. `LoadingElement` in `LoadingScene` carries `LoadingSceneController`, which preloads `MainScene` and keeps the authored loading animation visible for at least `4` real-time seconds before activation.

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
- Add `CaseSessionTimer`; it starts case timing at MainScene bootstrap and freezes it on report sign-off.
- Keep `DeveloperCaseCompletionHotkey` on `Manager` for development. Its `F9` shortcut receives the authored clue list directly from serialized scene references; interpretations remain player-selected.
- Add `OrganInvestigationManager` and assign hub room ID plus hub content prefab.
- Add `PopupManager` and assign default parent, placement anchors, dialogue, text, and item-name prefabs.
- Add `UIManager` if generic panel triggers are used.
- Verify every singleton duplicate guard before entering play mode.

## Pause Menu

- Keep the scene-owned `PauseMenu` root in `MainScene`; it carries `UIDocument` and `PauseMenuController`.
- Its document references `Assets/UIPrefab/PauseMenu/PauseMenu.uxml` and `PausePanelSettings.asset` directly. No runtime UI generation or Manager component is required.
- Keep the panel sorting order above gameplay canvases so its full-screen overlay captures pointer input while paused.
