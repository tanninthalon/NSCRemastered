# UI Prefab Guides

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
- Use `EvaluationController`'s `Evaluation Paper Fields` section to assign the paper's title, grade, time, and body TMP fields.
- Those fields receive the same fully resolved strings as the side title/rank/time/body fields immediately, without typewriter animation.
- The paper grade is the raw letter only; its time is formatted as `MM.SS mins`; its body remains an exact copy of the side body text.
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
