# Dialogue And Sequencing

- Dialogue markup: `#(0.3)` pauses, `$` clears, `%` inserts newline, `*` closes, `@` selects letter mode, `!` selects word mode, `>` selects instant mode, `^(0.02)` changes step speed, and `\` escapes the next symbol.
- Dialogue speed changes persist through the remaining formatted dialogue rather than resetting after each token.
- Dialogue can use one optional typewriter SFX clip and audio source.
- `DialogueSequenceStepType` values are `Dialogue`, `TextPopup`, `ToggleObjects`, `Wait`, `SpawnPrefab`, and `WaitForTargetClick`.
- Dialogue steps wait for playback completion.
- Text popup steps wait until the popup hides.
- Spawn steps instantiate arbitrary prefabs under an optional parent and can replace their previous spawn.
- Click waits accept direct scene references, string keys, or both.
- `RequireAllClickTargets` chooses all-target or any-target completion.
- `DialogueSequenceClickTarget` registers a key at runtime so room-prefab objects can be resolved after instantiation.
- Click targets can tint SpriteRenderers and add/enable UI `Outline` components while highlighted.
- Sequencer gizmos preview popup points, spawn prefab bounds, and click targets in the Editor.
