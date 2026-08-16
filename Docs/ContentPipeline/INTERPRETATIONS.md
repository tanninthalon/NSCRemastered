# Authoring: Interpretations

- Create `InterpretationDefinitionSO` under `Assets/Interpretation/`.
- Assign stable ID, title, and player-facing description.
- List the clue IDs that make the choice available.
- List report fields the selection should overlay.
- Mark exactly one current-case interpretation as `IsCorrectForCase` and set its `CorrectConclusionBonus`; the current case uses `40` bonus points on a `100` point scale.
- Write `EvaluationExplanation` for every interpretation. It is the player-facing evaluation feedback shown after sign-off.
- Include injury/wound clue requirements needed by evaluation body output.
- Add the asset to the interpretation sticky-note source list.
- Test unavailable, newly available, selected, changed selection, cleared selection, and sign-off readiness.
