# Current MainScene Wiring Snapshot

- `RoomManager` registered list observed: `ForensicRoom.asset`, `LabRoom.asset`, and `OrganHubContent.asset`.
- `RoomManager` auto-loads the first configured room.
- Room fade duration observed: approximately `0.1` seconds.
- `ReportManager` template observed: `Assets/ReportData/Tutorial.asset`.
- `QuestManager` top-level order matches the list in `Docs/CaseContent/QUEST-TREE.md`.
- Quest automatic popup is enabled with text `{quest} has been completed!`.
- Report automatic popup is enabled with text `The Report has been updated.`.
- Both automatic cues were observed at center placement with approximately `(-900, 390)` offset and `2` second duration.
- `OrganInvestigationManager` hub ID was observed as `organs`; verify against `OrganHubContent` controller/data before editing.
- `QuestBoxUI` and `DialogueSequencePlayer` exist in `MainScene` outside or alongside manager services.
- A scene-root `PauseMenu` UI Toolkit document is wired to the authored pause UXML and panel settings at sorting order `1000`.
- `EvaluationController` exists in `EvaluationScene`.
