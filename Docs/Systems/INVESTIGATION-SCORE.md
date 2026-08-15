# Investigation Score

- Categories are `Preparation`, `Completion`, `Correctness`, `Cleanliness`, and `Restoration`.
- `ChangeScore(category, delta)` adds a signed integer delta.
- Scores may go negative.
- Total score is the sum of all categories.
- Score changes emit an event and are logged for diagnostics.
- Gameplay currently keeps score hidden; evaluation converts total score into a rank.
