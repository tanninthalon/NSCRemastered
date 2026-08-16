# Test Matrices

## Interaction Matrix

- No tool + normal interactable: normal zoom/event fires once.
- Matching tool + tool interactable: all matching behaviors fire once each.
- Mismatching tool + tool interactable: normal fallback fires; no tool behavior fires.
- Mismatching tool/item + a `None` entry: normal fallback fires; the empty-hand entry does not fire.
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
