# Content Authoring Pipeline

## General Rules

- Create the definition asset first, then wire a real Unity prefab or scene object to it.
- Use Unity Editor prefab creation for valid file IDs; do not synthesize prefab YAML.
- Store assets in the existing feature directory rather than creating parallel generated folders.
- Keep IDs stable after content is referenced.
- Use ScriptableObject references instead of new magic strings.
- Test content in play mode and confirm its manager log, report effect, quest effect, and reset behavior.
- Update `Docs/CaseContent/CASE-OVERVIEW.md` and related case files when the authored case knowledge changes.

## Authoring Routes

| I want to add... | Read |
| --- | --- |
| A main room or a subroom | `ROOMS.md` |
| A normal or tool-driven interactable | `INTERACTABLES.md` |
| An item or a clue | `ITEMS-AND-CLUES.md` |
| An organ or organ report field updates | `ORGANS.md` |
| Report auto-fill definitions | `REPORT.md` |
| A quest | `QUESTS.md` |
| An interpretation | `INTERPRETATIONS.md` |
| Dialogue or a dialogue sequence | `DIALOGUE.md` |
| A popup | `POPUPS.md` |
| An evaluation outcome | `EVALUATION.md` |
