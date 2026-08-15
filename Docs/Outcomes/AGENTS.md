# Outcomes And End States

## Sign-Off Gate Outcomes

- Cause empty: signature hotspot remains hidden.
- Cause filled but probable time empty: signature hotspot remains hidden.
- Cause and probable time filled but manner `Null`: signature hotspot remains hidden.
- Cause and probable time filled but manner `Unknown`: signature hotspot remains hidden.
- Cause and probable time filled with `Accident`, `Natural`, `Suicide`, or `Homicide`: signature hotspot becomes available.
- Signing once: report enters signed state, signature appears, hotspot disappears, interaction locks, and evaluation loads.
- Signing again: `TrySignCase` returns false because the case is already signed.
- Sign-off validation checks completeness, not forensic correctness.

## Manner Values

- `Null`: internal empty state; invalid for sign-off.
- `Unknown`: authored uncertainty state; currently invalid for sign-off.
- `Accident`: valid completeness value, even when incorrect for this case.
- `Natural`: valid completeness value, even when incorrect for this case.
- `Suicide`: valid completeness value, even when incorrect for this case.
- `Homicide`: valid completeness value and correct for the current case.

## Current Case Conclusions

- Correct fatal conclusion: acute sodium azide poisoning by oral ingestion.
- Correct manner: homicide.
- Correct probable time: approximately 19:30 to 21:30 on 10 July 2026.
- Correct injury interpretation: facial laceration and left forearm contusions are recent but nonfatal.
- Available authored alternatives include poisoning and trauma interpretations.
- Potential incorrect conclusions supported by the case design include blunt head trauma, alcohol intoxication, natural cardiac death, accidental occupational exposure, suicide, an unjustifiably exact time of death, or naming a suspect without adequate evidence.
- The current code does not provide a dedicated narrative branch for every wrong answer.
- Incorrect but complete answers can still reach evaluation unless evaluation content adds explicit correctness comparison.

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

## Evaluation Rank Outcomes

- Total score below 50 and at least 0: default rank is `TRAINEE`.
- Total score from 50 through 99: default rank is `INVESTIGATOR`.
- Total score 100 or greater: default rank is `FORENSIC SPECIALIST`.
- Total score below the lowest configured threshold resolves to `UNRANKED`; with current defaults this means any negative total.
- Rank uses total score, not an individual category.
- Score categories remain useful for diagnostics even when only the rank is displayed.

## Evaluation Text Outcomes

- Title types before the report-paper intro animation gate.
- Intro gate can be a configured delay/animation-finished condition.
- Rank types after the intro gate.
- Time field contains a constant label plus the actual elapsed-time value.
- Body types last.
- Per-field typing speed is calculated so visible text completes within that field's configured duration.
- Double-click skips only the current typing field.
- Main-menu button remains hidden until all fields finish.
- Body includes only interpretation-required collected wounds, with `- ` bullet lines.
- Body also includes probable time and report comment.

## Reset And Persistence Outcomes

- Room reset recreates the active room from its source prefab.
- Room reset does not intentionally erase report, quest, inventory, score, or inspected-organ session state.
- Leaving play mode recreates a clean future session from ScriptableObject templates.
- Source `.asset` state must remain unchanged after a normal play session.
- Loading `EvaluationScene` retains persistent managers needed for evaluation.
- Returning to the menu may require an explicit full-session reset if a new game is started in the same process; verify this path when modifying scene persistence.
