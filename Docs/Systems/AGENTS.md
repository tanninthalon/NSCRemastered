# Game Systems

## Core State

- `GameStateManager` exposes `NavigationState` and `InteractionState`.
- Navigation values are `RoomView`, `OverviewView`, and `SubRoomView`.
- Interaction values are `Idle` and `InspectingObject`.
- Setters are no-ops when the value is unchanged and fire events when it changes.
- `GameSessionResetHotkey` listens for keyboard `0` or numpad `0` and requests an active-room rebuild.

## Rooms

- `RoomData` defines a room ID and room prefab.
- `RoomController` registers itself with `RoomManager` when enabled.
- `RoomManager` caches `RoomData`, instantiates room prefabs, and reuses registered room instances.
- `LoadRoom` enters a main room and clears subroom history as appropriate.
- `LoadSubRoom` pushes the current context onto history.
- `ReplaceSubRoom` swaps the current subroom without adding an unwanted history entry.
- `ExitSubRoom` returns to the most recent valid history context.
- Room transitions reset active inspection and snap the camera before changing content.
- Dynamic content can be spawned into a room controller and cleared when that context exits.
- `ResetActiveRoomFromPrefab` destroys only the current room instance, recreates it from the registered prefab, and keeps session-level state.

## Input And Interaction

- `ClickInputHandler` reads pointer input from Unity's Input System.
- UI pointer hits block world interaction.
- `InteractableRegistry` uses `Physics2D.OverlapPointNonAlloc` with a fixed buffer of 10 hits.
- Highest hit priority wins; overlapping interactables do not all execute.
- Base `Interactable.OnInteract` focuses the inspection target, invokes its UnityEvent, and notifies dialogue click targets.
- `Interactable` snapshots direct-child active states before zooming.
- Exiting inspection restores children to their exact pre-inspection active state.
- `SubroomInteractable` can open a room background and optional foreground content prefab.
- A `SubroomInteractable` with `OrganInvestigationEntry` delegates organ routing and does not run normal subroom loading twice.

## Camera And Inspection

- `InspectionController` tracks one current interactable.
- Entering inspection moves camera to `InspectTarget`, activates inspection children, and opens optional custom UI.
- Exiting inspection restores child visibility and camera position.
- `CameraController.SnapToRoom` is used for immediate room/subroom transitions.
- Room navigation must not leave the camera slowly tweening from a previous zoom state.

## Tools And Inventory

- Built-in tools: `None`, `Pen`, `Marker`, `Syringe`, `Thermometer`, `Ruler`, `Scalpel`, `Forceps`, and `Swab`.
- `CustomItem` is an internal sentinel for an equipped `ItemSO`.
- Clicking the currently equipped tool unequips it.
- Clicking a different tool changes directly to that tool.
- Equipping an item clears the tool; equipping a tool clears the item.
- `ToolManager` can globally unequip after a successful tool use.
- Removing an equipped item from inventory automatically unequips it.
- Tool and item equip can display a black item-name popup using the configured popup prefab.
- `InventoryManager.AddItem` ignores duplicate item IDs.
- `InventoryManager` emits `OnItemAdded` and `OnItemRemoved`.

## Tool Interactions

- `ToolInteractable` evaluates every matching behavior entry, not only the first one.
- Multiple entries for the same tool can run together; use this for a repeatable measurement plus a one-shot score adjustment.
- A matching tool/item behavior executes and suppresses the normal zoom interaction for that click.
- A mismatched equipped tool does not execute tool behavior and falls back to base `Interactable` behavior.
- No equipped tool also falls back to base `Interactable` behavior unless a `None` behavior is authored.
- Behavior flags are `SwitchState`, `UpdateReport`, `GiveItem`, `ConsumeItem`, `ToggleObjects`, `CompleteQuest`, `ShowDialogue`, `ShowTextPopup`, `ChangeInvestigationPoints`, and `ShowMeasuredData`.
- `SwitchState` changes the active visual/state variant.
- `UpdateReport` collects one `ClueData` through `ReportManager`.
- `GiveItem` adds an `ItemSO`; `ConsumeItem` removes one.
- `ToggleObjects` uses explicit enable and disable lists.
- `CompleteQuest` requests quest completion by quest ID.
- `ShowDialogue` and `ShowTextPopup` use `PopupManager` placement and offsets.
- `ChangeInvestigationPoints` supports a list of category/delta entries in one action.
- `ShowMeasuredData` presents a confirmation popup and commits its clue only when the popup is clicked.
- `OneShot` locks one behavior entry or every behavior sharing the same non-empty one-shot key.
- A shared one-shot key locks that action group, not the whole hitbox and not unrelated behavior entries.

## Investigation Score

- Categories are `Preparation`, `Completion`, `Correctness`, `Cleanliness`, and `Restoration`.
- `ChangeScore(category, delta)` adds a signed integer delta.
- Scores may go negative.
- Total score is the sum of all categories.
- Score changes emit an event and are logged for diagnostics.
- Gameplay currently keeps score hidden; evaluation converts total score into a rank.

## Quest System

- `QuestSO` stores `QuestID`, description, runtime state, subquests, and optional clue requirements.
- `QuestManager` clones all quest templates and recursively clones subquests.
- Runtime completion never modifies the source `.asset`.
- Manual completion enters through `QuestManager.CompleteQuest` or the static request event.
- Clue-driven completion subscribes to `ReportManager.OnReportUpdated`.
- A clue-driven quest completes when every required clue ID has been collected.
- A parent quest completes automatically when all direct subquests are done.
- Duplicate quest IDs are warned and the later duplicate is ignored.
- Completed quest text changes color and uses strikethrough; there is no separate done icon.
- Quest rows start collapsed.
- The arrow and toggle are the same control; right means collapsed and down means expanded.
- A leaf quest retains the arrow area, shows its alternate leaf sprite, and cannot expand.
- Quest text height and row hitbox use TMP preferred height plus layout sizing.
- Completion can show the configured automatic popup; manual duplicate completion popups should not be authored.

## Report And Clues

- `ReportManager.CurrentReport` is the one runtime case report.
- Main fields include identity, examination data, body description, rigor, probable time, ordered marks/wounds, cause, comment, and manner.
- Organ pages support organ identity, image, weight, size, color, ordered marks/wounds, and comment.
- `CollectClue` ignores a previously collected `ClueID`.
- `ClueData.TargetOrgan` is preferred over legacy string `OrganID`.
- A clue can update multiple main and organ fields.
- The first organ clue creates or unlocks that organ page.
- Report auto-fill definitions apply once when all required clue IDs exist.
- Auto-fill can update a list of main fields and a list of organ update blocks.
- Report updates emit `OnReportUpdated` and can show one automatic report-update popup.
- Manual report-update popups inside content prefabs should remain unwired to avoid duplicate cues.

## Interpretation

- `InterpretationDefinitionSO` defines required clue IDs and report updates.
- An interpretation appears only when its required clues are collected.
- Selecting an interpretation immediately changes its option text color and updates report fields.
- Selecting another interpretation restores the saved pre-overlay values, then applies the new overlay.
- The sticky note itself can be dragged; a short click selects; only the mouse wheel scrolls its list.
- `ConfirmInterpretation` exists as an API, but the current visible flow uses immediate selection and report preview rather than a separate confirm button.
- Never mutate interpretation-owned report fields outside `ReportManager` while an overlay is active.

## Organ Investigation

- `OrganInvestigationEntry` lives on the body organ hitbox.
- It supplies the organ ID, organ-specific content prefab, and the separate body visual to hide.
- The same hitbox can also hold `SubroomInteractable` for the shared background metadata.
- First body inspection marks the organ inspected and hides both body visual and body hitbox.
- It loads a reusable organ background with organ-specific foreground content.
- Leaving a body-opened organ room routes to the organ hub.
- Leaving a hub-opened organ room routes back to the hub through normal subroom history.
- `OrganInvestigationHubController` shows only manually mapped roots whose IDs are inspected.
- Unmapped hub organs remain in their authored state; every organ must be added explicitly.
- Inspected state is session-only and survives room prefab reuse.

## Popup System

- `PopupManager` accepts any `PopupBase` prefab or existing instance.
- Prefab calls instantiate a new object and destroy it after hide.
- Existing-instance calls deactivate the object after hide.
- Active popup tracking is by placement and by instance.
- Placement values support configured anchors, exact custom positions, and cursor-relative positions.
- Cursor offsets are in the local units of the resolved parent `RectTransform`, usually canvas units rather than screen pixels.
- `closeExistingInPlacement` closes the currently tracked popup at that placement.
- `DialogueBoxController` and `TextPopupController` own their animation; `PopupManager` only places and tracks them.
- Text popup animation supports movement/scale/fade and fade-only modes.
- Item equip uses only body text and the configured item-name prefab.

## Dialogue And Sequencing

- Dialogue markup: `#(0.3)` pauses, `$` clears, `%` inserts newline, `*` closes, `@` selects letter mode, `!` selects word mode, `>` selects instant mode, `^(0.02)` changes step speed, and `\` escapes the next symbol.
- Dialogue speed changes persist through the remaining formatted dialogue rather than resetting after each token.
- Dialogue can use one optional typewriter SFX clip and audio source.
- `DialogueSequenceStepType` values are `Dialogue`, `TextPopup`, `ToggleObjects`, `Wait`, `SpawnPrefab`, and `WaitForTargetClick`.
- Dialogue steps wait for playback completion.
- Text popup steps wait until the popup hides.
- Spawn steps instantiate arbitrary prefabs under an optional parent and can replace their previous spawn.
- Click waits accept direct scene references, string keys, or both.
- `RequireAllClickTargets` chooses all-target or any-target completion.
- `DialogueSequenceClickTarget` registers a key at runtime so room-prefab objects can be resolved after instantiation.
- Click targets can tint SpriteRenderers and add/enable UI `Outline` components while highlighted.
- Sequencer gizmos preview popup points, spawn prefab bounds, and click targets in the Editor.

## Generic UI

- `UIManager` manages generic panel prefabs and open/close state.
- `UIPanelTrigger` can toggle, open only, or close only.
- Panel slide animation belongs to existing panel/trigger systems; do not create a second panel slider.
- `GameUIController` reacts to navigation/interaction state for room navigation, tray, and case-file panels.
- `MouseWheelOnlyScroll` prevents left-drag scrolling so sticky notes can be dragged while their lists scroll only by wheel.
- `UIDragHandle` and `UIDragProxy` support draggable UI surfaces without stealing short button clicks.

## Sign-Off And Evaluation

- Sign-off readiness requires non-empty cause, non-empty probable time, and manner other than `Null` or `Unknown`.
- The signature hotspot is hidden until readiness is true.
- Clicking signs once through `ReportManager.TrySignCase`.
- The signature image appears immediately.
- The report interaction group is locked.
- A full-screen fade group blocks raycasts during the transition.
- If no fade group is assigned, `ReportSignOffController` creates one at runtime.
- After the configured hold and fade, `EvaluationScene` loads.
- Evaluation types title first, waits for the report-paper intro animation gate, then types rank, time, and body.
- Double-clicking within the skip window completes the current field.
- The main-menu button appears only after all fields finish.
- Body text lists only collected wounds required by the selected interpretation, followed by probable time and comment.

