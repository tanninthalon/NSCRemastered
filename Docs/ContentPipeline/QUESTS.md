# Authoring: Quests

- Create `QuestSO` under `Assets/Quests/` in the matching stage folder.
- Assign globally unique stable `QuestID`.
- Write a concise player-facing description stating the observable objective.
- Add subquest assets in desired display order.
- Enable clue auto-completion only when the quest has concrete clue IDs.
- Add all required clue IDs for an all-of requirement.
- Add only top-level quests to `QuestManager`; children are reached recursively.
- For action-only completion, use `CompleteQuest` behavior with exact quest ID.
- Test child completion, parent propagation, popup, collapsed layout, and wrapped text.
