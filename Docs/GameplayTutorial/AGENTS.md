# Gameplay Tutorial And Player Flow

## Session Start

- Start in `MainMenu`.
- Starting a case loads `MainScene`.
- `MainScene` initializes the persistent managers and loads the first registered room.
- The current `RoomManager` setup auto-loads the first configured room, normally `Forensic`.
- A dialogue sequence may play on scene start when its `_playOnStart` field is enabled.
- Tutorial dialogue can pause until highlighted navigation or room objects are clicked.

## Basic Controls

- Left-click the highest-priority world interactable under the cursor.
- Left-click UI buttons for navigation, tools, inventory, report, quest, and interpretation actions.
- Click an inspectable object to zoom or open its inspection UI when no matching tool action consumes the click.
- Click a different tool to switch directly to it.
- Click the equipped tool again to unequip it.
- Equip an inventory item through its inventory UI; this clears any built-in tool.
- Drag a sticky note from any part of its surface, including over option buttons after drag threshold is passed.
- Use the mouse wheel to scroll interpretation options; left-drag does not scroll the list.
- Press keyboard `0` or numpad `0` in development to rebuild the current room from its prefab.

## Interaction Decision Order

- If a selected tool or item matches one or more `ToolInteractable` entries, execute every matching entry.
- If no entry matches, use normal `Interactable` behavior such as zooming.
- If no tool is equipped, use normal `Interactable` behavior unless an explicit `None` tool behavior matches.
- Only the top resolved collider receives the click.
- UI under the pointer blocks world clicks.
- While zoomed into one object, only that object's hierarchy can receive world clicks.

## Core Case Loop

- Review the case context and identify the decedent.
- Navigate between available forensic and laboratory rooms.
- Perform an external examination and document visible findings.
- Measure injuries and temperature with the correct tool.
- Collect trace, reference, histology, and toxicology specimens with the correct tool or item.
- Use laboratory equipment to turn collected specimens into result clues.
- Open body cavities and inspect organs.
- Enter an organ-specific room from the body.
- Leave the organ room into the organ hub, where inspected organs remain available for reinspection.
- Observe that the inspected organ's body visual and hitbox are removed from the original body view.
- Collect clues; the report and relevant organ pages fill automatically.
- Watch the quest panel for clue-driven and parent completion.
- Select an available interpretation on the draggable sticky note.
- Fill or select cause, probable time, and manner of death.
- Sign the report when the invisible signature hotspot becomes available.
- Watch the fade into `EvaluationScene` and read the typed evaluation.

## Full Intended Autopsy Procedure

- Review case brief: read scene, history, chain-of-custody, and known circumstances before examination.
- Receive and identify body: confirm identity, case number, seals, tags, and continuity.
- Document clothing and property: photograph, describe, preserve, and sample relevant clothing or property.
- External examination: record sex, age, build, nutrition, scars, tattoos, medical intervention, and postmortem changes.
- Document external injuries: locate, describe, measure, photograph, and distinguish recent from old findings.
- Collect trace and reference evidence: fingernails, hair, buccal reference, stains, and other case-relevant evidence.
- Perform imaging: head, neck, chest, abdomen, and any case-specific regions.
- Open body cavities: make the approved incision, reflect tissue, and record cavity fluids and abnormal contents.
- Examine head, neck, and brain: scalp, skull, dura, brain, oral structures, and neck structures.
- Examine thoracic and abdominal organs: in situ relationships, removal, weight, size, color, surfaces, cuts, and lesions.
- Collect toxicology specimens: peripheral blood, heart blood, urine, vitreous, gastric contents, liver, kidney, and bile as available.
- Collect histology: representative organ and injury tissue, process slides, and review microscopy.
- Run toxicology and chemistry: process each specimen through the appropriate laboratory instrument and collect result clues.
- Interpret all findings: compare injuries, postmortem interval, histology, toxicology, and scene evidence.
- Complete report: select cause, manner, probable time, comments, and required organ findings.
- Sign and evaluate: sign once the required fields exist and transition to the final evaluation.

## Report Feedback

- Every new clue can update one or more report fields.
- The automatic report popup confirms that the report changed.
- The report contains a main page plus organ pages in one tabbed report system.
- Organ tabs appear as organ pages are prefilled or unlocked.
- Marks and wounds preserve authored list order.
- Organ marks and wounds use the same ordered-list pattern as the main report.
- Interpretation selection previews its report values immediately.
- Changing selection restores the previous interpretation's overlay before applying the next one.

## Quest Feedback

- Quests begin collapsed.
- Click the right-facing arrow to rotate it down and reveal subquests.
- Click again to rotate it right and collapse.
- Leaf quests show an alternate arrow sprite and do not expand.
- Completed text changes to the configured completion color and strikethrough.
- Parent quests complete when all children are complete.
- Automatic completion popup text defaults to `{quest} has been completed!`.
- A quest popup is a cue only; quest state lives in `QuestManager`.

## Dialogue Markup For Tutorial Authors

- Use `#(0.3)` to pause for 0.3 seconds.
- Use `$` to clear the dialogue body.
- Use `%` to insert a line break.
- Use `*` to close the dialogue at that point.
- Use `@` for letter-by-letter animation.
- Use `!` for word-by-word animation.
- Use `>` to display following text instantly.
- Use `^(0.02)` to set animation step time.
- Use `\` before a control symbol to print it literally.
- Keep markup valid; malformed parameter syntax can display unexpectedly or be ignored by the parser.

## Organ Route

- Enter body inspection from the autopsy room.
- Click an organ body hitbox.
- The organ is marked inspected and immediately hidden on the body.
- The organ-specific foreground content opens over the shared organ-investigation background.
- Leave the organ-specific room.
- If it was opened from the body, arrive at the organ hub.
- The newly inspected organ and all previously inspected organs are visible in the hub when mapped.
- Click an organ in the hub to reopen its organ-specific room.
- Leave a hub-opened organ room to return to the hub.
- Exit the hub through the normal main-room navigation flow.

## Laboratory Route

- Collect a specimen into inventory with the required interaction.
- Navigate to the corresponding laboratory instrument room or instrument subroom.
- Equip the specimen item.
- Click the matching `ToolInteractable` entry on the instrument.
- Consume the specimen only when the authored behavior requests it.
- Collect the result `ClueData`.
- Allow `ReportManager` auto-fill and quest clue requirements to react to the result.
- Avoid hardcoding a result directly into UI text; result state must be a clue ID.

## Completion And Evaluation

- Cause of death must contain text.
- Probable time of death must contain text.
- Manner must be a real value, not `Null` or `Unknown`.
- Readiness does not mean the answer is correct; it only means the required fields are present.
- Click the signature-field hotspot when it appears.
- The signature image becomes visible and cannot be signed twice.
- All report interaction is blocked during the fade.
- Evaluation title types first.
- The report-paper intro animation gate runs after the title.
- Rank, elapsed time, and body text type afterward in that order.
- Double-click to finish the current text field immediately.
- The main-menu button appears after every evaluation field is complete.

