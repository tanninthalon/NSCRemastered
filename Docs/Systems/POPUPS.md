# Popup System

- `PopupManager` accepts any `PopupBase` prefab or existing instance.
- Prefab calls instantiate a new object and destroy it after hide.
- Existing-instance calls deactivate the object after hide.
- Active popup tracking is by placement and by instance.
- Placement values support configured anchors, exact custom positions, and cursor-relative positions.
- Cursor offsets are in the local units of the resolved parent `RectTransform`, usually canvas units rather than screen pixels.
- `closeExistingInPlacement` closes the currently tracked popup at that placement.
- `DialogueBoxController` and `TextPopupController` own their animation; `PopupManager` only places and tracks them.
- Text popup animation supports movement/scale/fade and fade-only modes.
- Item equip uses only body text and the configured item-name prefab.
