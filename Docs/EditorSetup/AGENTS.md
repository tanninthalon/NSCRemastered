# Unity Editor Setup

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

## Current MainScene Wiring Snapshot

- `RoomManager` registered list observed: `ForensicRoom.asset`, `LabRoom.asset`, and `OrganHubContent.asset`.
- `RoomManager` auto-loads the first configured room.
- Room fade duration observed: approximately `0.1` seconds.
- `ReportManager` template observed: `Assets/ReportData/Tutorial.asset`.
- `QuestManager` top-level order matches the list in `Docs/CaseContent/AGENTS.md`.
- Quest automatic popup is enabled with text `{quest} has been completed!`.
- Report automatic popup is enabled with text `The Report has been updated.`.
- Both automatic cues were observed at center placement with approximately `(-900, 390)` offset and `2` second duration.
- `OrganInvestigationManager` hub ID was observed as `organs`; verify against `OrganHubContent` controller/data before editing.
- `QuestBoxUI` and `DialogueSequencePlayer` exist in `MainScene` outside or alongside manager services.
- `EvaluationController` exists in `EvaluationScene`.

## Interactable Prefab Checklist

- Root or hitbox has enabled `Collider2D`.
- Collider matches visible shape and does not overlap neighboring controls unintentionally.
- `Interactable` reference fields are assigned.
- Sprite sorting layer/order reflects desired click priority.
- Inspection children begin in their intended pre-zoom active state.
- Objects that should activate only during zoom are direct children or explicitly controlled.
- Objects visible before zoom are not accidentally included in permanent disable lists.

## Custom Tool Button Prefab

- Use a `Toggle` as the selectable control.
- Add `UIToolEquipButton` to the button/toggle object.
- Assign exact `ToolType` or item source expected by the script.
- Put all tool buttons in the same `ToggleGroup` only if current equip code expects group behavior.
- Allow re-click of the selected toggle to reach unequip logic; do not configure a group that forbids all-off if unequip is required.
- Keep the actual clickable `RectTransform` axis-aligned with the visible button.
- Do not rotate a diamond hitbox into a square when transparent corners overlap neighbors.
- Verify hierarchy/sorting does not let the right-hand button steal overlap clicks.

## Quest Entry Prefab

- Root uses a vertical or content-sized layout compatible with `LayoutElement`.
- Arrow `Toggle` is the dropdown control itself.
- Arrow image points right in collapsed state and rotates down in expanded state.
- Assign alternate leaf sprite for quests without subquests.
- Assign TMP description field with correct fixed width and variable preferred height.
- Set TMP alignment left or top-left as desired; do not center wrapped text.
- Let code/layout change height, not the intended text width.
- Assign indentation target to the text/subquest content group, not the whole row containing the arrow.
- Keep row collider/button hitbox driven by final preferred height.
- Test a description that barely wraps to two lines.

## Report Panel And Tabs

- Assign `ReportPaperController` main page, organ page container, organ tab container, and prefabs.
- Assign main `ReportPaperDisplay` TMP fields and ordered mark/wound container.
- Assign `OrganReportDisplay` text fields, image field, and ordered finding container.
- Give organ tab button a `LayoutElement` or content sizing that uses TMP preferred dimensions.
- Configure horizontal and vertical padding relative to the preferred text size.
- Do not use a manager script to force a designer-authored tab width unless the component explicitly exposes that policy.
- Keep all organ data in one tab per organ definition; side-specific details belong in ordered text entries.

## Sign-Off UI

- Put `ReportSignOffController` on the report/signature prefab or report root.
- Assign the invisible signature hotspot `Button`.
- Assign the signed signature image object and leave it inactive initially.
- Assign the report interaction `CanvasGroup` when the whole report must lock during transition.
- Assign a full-screen black fade `CanvasGroup` on the main canvas when possible.
- If fade is unassigned, the controller creates `ReportSceneFadeBlocker` at runtime.
- Set evaluation scene name exactly to `EvaluationScene` unless Build Settings changes.
- Use approximately `0.2` second signature hold and `0.7` second fade for the current dramatic timing.

## Evaluation Scene

- Add `EvaluationController` to a stable scene object.
- Assign title, rank, time label/value, and body TMP fields.
- Assign the main-menu button and keep it hidden initially.
- Assign report-paper Animator or animation completion source used by the intro gate.
- Set initial delay and per-field target durations.
- Assign one optional typewriter SFX clip and AudioSource.
- Set main menu scene name exactly.
- Test with no animation component, with animation, and with double-click skip.

## Popup Manager

- Assign one default parent under the main Canvas.
- Add placement anchor entries for each placement used by content.
- Assign default dialogue prefab.
- Assign default text popup prefab.
- Assign item-equipped popup prefab.
- Keep prefab `RectTransform` width in prefab mode and confirm no layout component overrides it.
- If width resets to preferred text width, inspect `ContentSizeFitter`, parent layout group, and `LayoutElement` before changing manager code.
- Cursor offsets are canvas-local; values that look too small may simply be small relative to canvas scale.

## Dialogue Bubble Sizing

- Use a 9-sliced image for the bubble background.
- Use TMP word wrapping.
- Keep intended maximum or fixed text width.
- Use preferred height to grow vertically.
- Use layout padding around text.
- Set bubble anchors/pivot to the fixed corner so growth occurs right and down rather than both directions.
- Do not use TMP auto-size as a substitute for container sizing when font size should remain stable.

## Organ Body And Hub Setup

- Keep body visual and body hitbox as separate objects when they enable/disable differently.
- Assign the body hitbox's `OrganInvestigationEntry` specific organ content.
- Assign body visual to the explicit hide field.
- Let the entry disable its own hitbox; do not require visual to be its child.
- Keep `SubroomInteractable.OpenedContentPrefab` assigned for the organ content source.
- Add hub visual/hitbox root to the manual hub mapping with exact organ ID.
- Verify the hub root begins inactive for an uninspected organ.

## Serialization Safety

- Close Unity before external bulk edits to scene, prefab, or `.asset` YAML.
- Let Unity regenerate `.meta` files for assets created through the Editor.
- Never duplicate arbitrary file IDs across hand-authored prefabs.
- Save prefab mode and scene before entering play mode.
- If Inspector fields close/revert while editing, check compile errors and prefab import errors before assuming runtime code changed the value.
- Ignore generated `Library`, `Temp`, `Logs`, and `UserSettings` content in version control and documentation.

