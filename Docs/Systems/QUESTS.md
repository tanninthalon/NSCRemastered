# Quest System

- `QuestSO` stores `QuestID`, description, runtime state, subquests, and optional clue requirements.
- `QuestManager` clones all quest templates and recursively clones subquests.
- Runtime completion never modifies the source `.asset`.
- Manual completion enters through `QuestManager.TryCompleteQuest` or `QuestManager.RequestQuestComplete`; the static request resolves the active manager directly.
- Clue-driven completion subscribes to `ReportManager.OnReportUpdated`.
- A clue-driven quest completes when every required clue ID has been collected.
- A parent quest completes automatically when all direct subquests are done.
- Duplicate quest IDs are warned and the later duplicate is ignored.
- Completed quest text changes color and uses strikethrough; there is no separate done icon.
- Quest rows start collapsed.
- The arrow and toggle are the same control; right means collapsed and down means expanded.
- A leaf quest retains the arrow area, shows its alternate leaf sprite, and cannot expand.
- Quest text height and row hitbox use TMP preferred height plus layout sizing.
- Completion can show the configured automatic popup; manual duplicate completion popups should not be authored.
