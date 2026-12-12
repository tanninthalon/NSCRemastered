# Investigation Score

- Categories are `Preparation`, `Completion`, `Correctness`, `Cleanliness`, and `Restoration`.
- `ChangeScore(category, delta)` adds a signed integer delta.
- Scores may go negative.
- Total score is the sum of all categories.
- Score changes emit an event and are logged for diagnostics.
- Gameplay currently keeps score hidden; evaluation uses the total against `InvestigationPointsManager`'s configured maximum score (currently `100`).
- The final evaluation score is `clamp(base score + correct-conclusion bonus, 0, maximum score)`.
- A conclusion bonus is evaluation-only and never mutates the stored investigation category scores.
- The developer `F8` shortcut sets the runtime total to the configured maximum and distributes it evenly across all score categories.
