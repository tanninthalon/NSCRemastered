# Scene And Runtime Data Lifecycles

## Scene Lifecycle

- `MainMenu` starts the game through scene loading code.
- `MainScene` creates the gameplay `Manager`, UI, input, and initial room.
- `RoomManager` loads room prefabs inside `MainScene`; entering a room does not load another Unity scene.
- `ReportSignOffController` locks report interaction, fades to black, and loads `EvaluationScene`.
- Persistent report and score managers remain available to `EvaluationController` after the scene change.
- `EvaluationController` can load `MainMenu` after evaluation text finishes.
- Entering `MainScene` twice without destroying persistent managers must not create duplicate singleton state.

## Runtime Data Lifecycle

- `ReportManager.Awake` instantiates the `CaseReportSO` template.
- Prefilled organ pages are also runtime clones.
- New organ pages are runtime `OrganReportSO` instances keyed by exact organ ID.
- `QuestManager` recursively clones every top-level quest and subquest template.
- Quest runtime state must never write back to `.asset` templates.
- Inventory uses `ItemSO` references as definitions; possession is the runtime list membership.
- Collected clues are stored by unique `ClueID`; duplicate collection is intentionally ignored.
- Interpretation changes are overlays over report values, not permanent source-template edits.
- Organ inspected state and one-shot tool behavior state last for the play session.
- Pressing `0` resets the active room instance from its source prefab but does not reset all session managers.
