# Quest System

- `QuestSO` stores `QuestID`, description, runtime state, subquests, and optional clue requirements.
- `QuestManager` clones all quest templates and recursively clones subquests.
- Runtime completion never modifies the source `.asset`.
- Manual completion enters through `QuestManager.TryCompleteQuest` or `QuestManager.RequestQuestComplete`; the static request resolves the active manager directly.
- Clue-driven completion subscribes to `ReportManager.OnReportUpdated`. `QuestManager` retries this subscription in `Start` because Unity can enable it before `ReportManager` has assigned its singleton instance, then immediately checks clues collected before the listener bound.
- Organ recordings, prepared/reviewed slides, trace analysis, and toxicology use the same path: interaction collects `ClueData`, then any quest whose required clue IDs are now present completes.
- A clue-driven quest completes when every required clue ID has been collected.
- A parent quest completes automatically when all direct subquests are done.
- Duplicate quest IDs are warned and the later duplicate is ignored.
- Completed quest text changes color and uses strikethrough; there is no separate done icon.
- Quest rows start collapsed.
- The arrow and toggle are the same control; right means collapsed and down means expanded.
- A leaf quest retains the arrow area, shows its alternate leaf sprite, and cannot expand.
- Quest text height and row hitbox use TMP preferred height plus layout sizing.
- Completion can show the configured automatic popup; manual duplicate completion popups should not be authored.
- The developer `F7` shortcut marks the entire runtime quest tree done, refreshes the quest UI once, and intentionally suppresses per-quest popup spam.
- `MicroscopeRoom/Slide` is the active slide-preparation interaction. It consumes each tissue specimen, gives its matching slide item, and completes the matching preparation quest. The misplaced Histology-room processor and its older `Tissue` pen interaction are disabled.
- The visible `Spectrometer` is the active toxicology interaction and accepts all current case specimen ItemSOs. The old `CaseToxicologyAnalyzer` placeholder is inactive, and the legacy Couvette path does not drive current toxicology quests.
