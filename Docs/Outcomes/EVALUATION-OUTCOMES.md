# Evaluation Rank And Text Outcomes

## Evaluation Grade Outcomes

- The evaluation percentage is `final score / maximum score * 100`, with final score clamped from `0` through the configured maximum.
- Current serialized grade bands are `F` at `0%`, `D` at `20%`, `C` at `40%`, `B` at `60%`, and `A` at `80%`.
- The authored correct interpretation receives a `40` point bonus on the current `100` point scale, enough to move a non-capped result by two grade bands.
- Incorrect interpretations receive no bonus and show their authored case-specific explanation.
- Score categories remain visible in evaluation for diagnosis, but only their total contributes to the percentage.

## Evaluation Text Outcomes

- Title types before the report-paper intro animation gate.
- Intro gate can be a configured delay/animation-finished condition.
- Rank types after the intro gate.
- Time field contains the locked duration from MainScene case startup through signature.
- Body types last.
- Per-field typing speed is calculated so visible text completes within that field's configured duration.
- Double-click skips only the current typing field.
- Main-menu button remains hidden until all fields finish.
- Body includes only interpretation-required collected wounds, with `- ` bullet lines.
- Body also includes selected-interpretation feedback, every category value, base score, bonus, final score/percentage, probable time, and report comment.
