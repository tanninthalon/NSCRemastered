# Validation Policy And Smoke Test

## Validation Policy

- No automated test suite or CI currently exists.
- Compile in Unity and require a clean Console before behavior testing.
- Test in play mode from `MainScene` and through the normal `MainMenu` path.
- Test both a clean session and room-prefab reset.
- Record durable diagnostic knowledge here when it will help future work.
- Do not silence logs that expose a missing manager, prefab, ID, or event subscription.

## Smoke Test

- Start game from main menu.
- Confirm one Manager survives and no duplicate manager replaces it.
- Confirm `Forensic` room registers and appears.
- Navigate to another room and back.
- Zoom one normal interactable and exit.
- Equip, switch, and unequip tools.
- Receive, equip, and consume one item.
- Collect one clue and confirm report popup plus report field update.
- Complete one quest and confirm row state plus quest popup.
- Inspect one organ, leave to hub, and reinspect it.
- Select an interpretation and change selection.
- Fill sign-off fields, sign, fade, and reach evaluation.
- Double-click skip one evaluation field and return to main menu.
