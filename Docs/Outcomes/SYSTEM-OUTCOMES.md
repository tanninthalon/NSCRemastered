# System Outcomes

## Interpretation Outcomes

- Requirements missing: interpretation option is unavailable.
- Requirements met: option appears in the sticky-note list.
- First selection: option changes to selected color and applies report updates.
- Different selection: prior overlay is restored and new overlay applies.
- Clear selection: pre-overlay field values are restored.
- Confirm selection through API: selected interpretation also becomes confirmed and emits confirmation event.
- Directly editing an interpretation-controlled report field can be lost on selection change.

## Tool Interaction Outcomes

- Matching tool with one entry: that entry runs.
- Matching tool with multiple entries: every matching entry runs.
- Matching continuous plus one-shot entries: continuous action repeats; one-shot action runs once.
- Matching shared one-shot key on two hitboxes: first successful action locks that keyed action on both hitboxes.
- Shared key does not disable other actions on either hitbox.
- Mismatched equipped tool/item: no tool action; normal interaction fallback runs.
- No equipped tool: normal interaction fallback runs unless an explicit `None` behavior is authored.
- Give item duplicate ID: inventory ignores the duplicate.
- Consume missing item: expected failure returns without creating a duplicate state.
- Measured-data popup dismissed elsewhere: clue is not committed.
- Measured-data popup clicked: clue commits and confirmation one-shot state can lock.

## Quest Outcomes

- Manual completion by valid ID: quest changes to done and emits completion.
- Manual completion by missing ID: warning/no completion.
- Clue requirement missing one ID: quest remains unfinished.
- All required clue IDs collected: quest completes.
- All direct subquests complete: parent completes.
- Duplicate completion request: no second state change or duplicate completion event.
- Duplicate quest ID in authored tree: later duplicate is ignored.
- Leaf row: cannot expand but retains consistent arrow spacing.

## Organ Outcomes

- First body inspection: organ becomes inspected; body visual and hitbox disable; specific room opens.
- Reinspection from body should not occur because the hitbox is disabled.
- Reinspection from hub: organ-specific room opens without re-awarding first-inspection effects.
- Hub organ inspected and mapped: root is active.
- Hub organ inspected but not mapped: it cannot be revealed by the hub controller.
- Hub organ uninspected and mapped: root is inactive.
- Visual assigned but hitbox omitted: invisible clickable organ bug.
- Hitbox assigned but visual omitted: visible non-clickable organ bug.

## Report Outcomes

- New unique clue: values apply and report update event fires.
- Duplicate clue ID: clue is ignored and values do not reapply.
- Organ-targeted clue: organ page is created/unlocked and updated.
- Auto-fill requirements incomplete: definition waits.
- Auto-fill requirements complete: all configured updates apply once.
- Automatic report popup enabled: one cue appears after update.
- Manual popup also wired: duplicate cues appear; manual cue should be removed.
- Ordered marks/wounds: list order is preserved in report and evaluation display.
