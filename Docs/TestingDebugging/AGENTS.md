# Testing And Debugging

## Validation Policy

- No automated test suite or CI currently exists.
- Compile in Unity and require a clean Console before behavior testing.
- Test in play mode from `MainScene` and through the normal `MainMenu` path.
- Test both a clean session and room-prefab reset.
- Record new reproducible bugs and fixes in `Docs/ChangeLog/AGENTS.md`.
- Do not silence logs that expose a missing manager, prefab, ID, or event subscription.

## Smoke Test

- Start game from main menu.
- Confirm one Manager survives and no duplicate manager replaces it.
- Confirm `Forensic` room registers and appears.
- Navigate to another room and back.
- Zoom one normal interactable and exit.
- Equip, switch, and unequip tools.
- Receive, equip, and consume one item.
- Collect one clue and confirm report popup plus report field update.
- Complete one quest and confirm row state plus quest popup.
- Inspect one organ, leave to hub, and reinspect it.
- Select an interpretation and change selection.
- Fill sign-off fields, sign, fade, and reach evaluation.
- Double-click skip one evaluation field and return to main menu.

## Interaction Matrix

- No tool + normal interactable: normal zoom/event fires once.
- Matching tool + tool interactable: all matching behaviors fire once each.
- Mismatching tool + tool interactable: normal fallback fires; no tool behavior fires.
- Matching tool + overlapping normal interactable: only top resolved collider fires.
- Click over UI: no world interactable fires.
- Click outside inspected hierarchy: ignored.
- Two behaviors same tool: both execute.
- Repeatable plus one-shot same tool: repeatable executes every click; one-shot only first click.
- Shared one-shot key across hitboxes: first locks only that keyed behavior on all linked entries.

## Quest Matrix

- Runtime tree starts unfinished even if templates were changed during a prior play session.
- Leaf starts with leaf arrow sprite and cannot expand.
- Parent starts collapsed and subquest visuals are hidden.
- Expanding rotates arrow right-to-down.
- Long one-line text uses expected width.
- Barely wrapped text expands row and hitbox to two lines.
- Indentation moves only intended content and reduces available width appropriately.
- Required clue subset does not complete quest.
- Final required clue completes child.
- Final child completes parent.
- Duplicate completion request produces no duplicate popup.

## Report Matrix

- New clue updates every configured field.
- Duplicate clue is ignored.
- Main ordered findings retain order.
- Organ ordered findings retain order.
- Organ image appears on correct organ page.
- Organ clue unlocks only correct tab.
- Auto-fill waits until every ID is present.
- Auto-fill applies once.
- Interpretation selection overlays expected fields.
- Changing interpretation restores pre-overlay values.
- Automatic report popup appears exactly once per real update.

## Organ Matrix

- Uninspected organ visible and clickable on body.
- First inspection disables body visual and body hitbox immediately.
- Zoomed-in and zoomed-out body views both omit inspected organ.
- Leaving first inspection enters hub.
- Inspected and mapped organ appears in hub.
- Uninspected mapped organ remains hidden.
- Hub reinspection opens correct specific foreground, not a random object.
- Leaving hub-opened room returns to hub.
- Room reset does not resurrect a session-inspected body organ.
- Every manually mapped organ ID exactly matches manager inspected ID.

## Popup And Dialogue Matrix

- Default popup prefab assigned: popup appears.
- Missing prefab: clear warning appears.
- Anchor placement: expected anchor and offset.
- Custom placement: exact local position.
- Cursor placement: current pointer plus local offset.
- Close-existing true: prior popup at placement closes.
- Existing popup: hides by deactivation.
- Prefab popup: destroys after hide.
- Long dialogue resizes bubble without centering or clipping.
- Every parser token produces expected behavior.
- Speed change persists through later text in the same dialogue.
- Close token hides dialogue.
- Typewriter SFX is optional and does not block playback.

## Dialogue Sequence Matrix

- Play-on-start sequence begins after scene initialization.
- Direct target reference resolves in same scene.
- Runtime target key resolves after room prefab instantiates.
- Any-target mode continues after first target.
- All-target mode waits for every target.
- Highlight appears only while waiting and restores original appearance.
- Sprite target receives configured tint.
- UI target receives `Outline` and restores prior outline state.
- Target click log appears and sequence advances.
- Spawned prefab appears at configured parent/position.
- Replaying a replace-enabled spawn step removes/replaces its prior spawn.

## Sign-Off Matrix

- Empty report: hotspot hidden.
- Cause only: hidden.
- Cause plus time: hidden.
- Cause plus time plus `Unknown`: hidden.
- Cause plus time plus valid manner: visible and interactable.
- Click: signature visible immediately.
- Re-click: impossible after hotspot disables.
- Fade layer is top sibling and blocks raycasts.
- Evaluation scene loads after hold and fade.
- Runtime report and score are readable in evaluation.

## Evaluation Matrix

- Title types first.
- Intro animation gate occurs after title.
- Rank, time, and body follow in order.
- Each field completes within configured target duration.
- Double-click completes only current field.
- Required collected wounds render as `- finding` lines.
- Irrelevant wounds do not render.
- Probable time and comment render.
- Main-menu button appears only at sequence completion.
- Rank boundaries at 49/50 and 99/100 produce expected default rank.

## Diagnostic Logs To Keep

- `[RoomManager] Room Registered`: confirms runtime room instance and ID.
- `[RoomManager] Room Unregistered`: confirms room cleanup.
- `[ToolManager] Equipped tool`: confirms selected tool and previous value.
- `[ToolManager] Unequipped`: confirms toggle-off path.
- `[PopupManager] Showing popup instance`: confirms parent, placement, requested position, and resolved position.
- `[DialogueSequenceClickTarget] Registered`: confirms runtime key registration, not a click.
- `[DialogueSequencePlayer] WaitForTargetClick started`: confirms direct refs, keys, resolved count, and all/any mode.
- `[DialogueSequencePlayer] Target clicked`: confirms click notification reached the sequencer.
- Investigation score logs: confirm category and signed delta.
- Report and quest warnings: confirm duplicate IDs or missing configuration.

## Common Failure Diagnosis

- `UIManager.Instance is null`: confirm the Manager object exists and its singleton was not destroyed by a duplicate/debug object.
- Room warning disappears but room still missing: restore manager dependency and inspect ID/prefab registration; never remove only the log.
- Tool button selects neighbor: inspect transparent rotated `RectTransform` overlap and hierarchy raycast order.
- Popup width resets: inspect TMP preferred width, `ContentSizeFitter`, parent layout group, and `LayoutElement` source column.
- Popup absent with normal tool logs only: verify `ToolManager` has item popup prefab assigned and code path calls item/tool popup for the relevant equip type.
- Cursor offset appears ineffective: inspect canvas scale/local units and resolved parent log.
- Subroom loads random content with organ entry: verify `SubroomInteractable.OpenedContentPrefab`, organ specific content, and no self-reference.
- Organ invisible but clickable: body hitbox was not registered for disable.
- Organ visible after inspection: body visual reference missing or zoom restore is restoring stale active state.
- Quest child overlap: verify TMP preferred height, `LayoutElement`, fixed intended width, and root vertical layout rebuild.
- Sequencer key registers but click does not advance: registration is not click notification; verify target receives `NotifyClicked` through UI pointer or interactable notification.
- Highlight works but click does not: verify collider/UI raycast and `DialogueSequenceClickTarget` is on the actual clicked object or parent/child notification path.

## Known Architectural Hazards

- One Manager GameObject holds many manager components; this is acceptable composition, but each script must retain one focused responsibility.
- Static one-shot behavior state must be reset intentionally for a new full session.
- Static dialogue click-target registry must unregister disabled/destroyed targets.
- Registry hit buffer supports only 10 colliders at one point; extreme overlap can omit candidates.
- Room and organ IDs are strings; typo drift can silently produce wrong pools or missing hub entries.
- Authored but unregistered `RoomData` is not automatically available.
- Hand-edited Unity YAML can corrupt prefab file IDs.
- Multi-instance Unity editing can overwrite saved scene/prefab values.

