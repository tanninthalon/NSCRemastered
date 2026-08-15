# Report And Clues

- `ReportManager.CurrentReport` is the one runtime case report.
- Main fields include identity, examination data, body description, rigor, probable time, ordered marks/wounds, cause, comment, and manner.
- Organ pages support organ identity, image, weight, size, color, ordered marks/wounds, and comment.
- `CollectClue` ignores a previously collected `ClueID`.
- `ClueData.TargetOrgan` is preferred over legacy string `OrganID`.
- A clue can update multiple main and organ fields.
- The first organ clue creates or unlocks that organ page.
- Report auto-fill definitions apply once when all required clue IDs exist.
- Auto-fill can update a list of main fields and a list of organ update blocks.
- Report updates emit `OnReportUpdated` and can show one automatic report-update popup.
- Manual report-update popups inside content prefabs should remain unwired to avoid duplicate cues.
