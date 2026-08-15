# Authoring: Popups

- Derive visual behavior from `PopupBase` or use `TextPopupController`/`DialogueBoxController`.
- Build an editable prefab under `Assets/UIPrefab/`.
- Assign its own width, anchors, content sizing, and animation settings in the prefab.
- Assign it as a default manager prefab only when it is a global style.
- Use placement anchor plus local offset for anchor-relative display.
- Use custom anchored position for exact canvas-local display.
- Use cursor placement for pointer-relative display.
- Do not make `PopupManager` overwrite prefab width for presentation styling.
- Test with canvas scale changes and more than one active placement.
