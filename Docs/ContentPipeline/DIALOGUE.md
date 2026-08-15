# Authoring: Dialogue And Sequences

## Add Dialogue

- Assign a `DialogueBoxController` prefab to `PopupManager` default dialogue field or pass a specific prefab in code.
- Configure TMP body, bubble `RectTransform`, `ContentSizeFitter`/layout behavior, and optional typewriter audio.
- Anchor/pivot the bubble so expansion occurs right and down when required.
- Write formatted text using the documented mini-language.
- Use `ShowDialogue`, `ShowDialogueAt`, or cursor-relative overloads.
- Let the dialogue controller start animation in `OnShow`; `PopupManager` only places it.
- Test long wrapping, parser mode changes, speed persistence, close token, and missing audio.

## Add A Dialogue Sequence

- Add `DialogueSequencePlayer` to the scene or stable bootstrap object.
- Enable play-on-start only for sequences that should begin when the level opens.
- Add ordered steps of the six supported types.
- Use direct click references only for objects available in the same scene/prefab editing context.
- Use target keys for room objects instantiated at runtime.
- Add `DialogueSequenceClickTarget` directly to every clickable/highlighted target.
- Use the same key on multiple targets when either or all equivalent targets should resolve together.
- Set `RequireAllClickTargets` false when any target can continue.
- Test registration logs, resolved count, highlight visibility, click notification, and continuation.
