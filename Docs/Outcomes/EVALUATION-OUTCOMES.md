# Evaluation Rank And Text Outcomes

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
