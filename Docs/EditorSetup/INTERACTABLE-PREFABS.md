# Interactable And Tool Button Prefabs

## Interactable Prefab Checklist

- Root or hitbox has enabled `Collider2D`.
- Collider matches visible shape and does not overlap neighboring controls unintentionally.
- `Interactable` reference fields are assigned.
- Sprite sorting layer/order reflects desired click priority.
- Inspection children begin in their intended pre-zoom active state.
- Objects that should activate only during zoom are direct children or explicitly controlled.
- Objects visible before zoom are not accidentally included in permanent disable lists.

## Custom Tool Button Prefab

- Use a `Toggle` as the selectable control.
- Add `UIToolEquipButton` to the button/toggle object.
- Assign exact `ToolType` or item source expected by the script.
- Put all tool buttons in the same `ToggleGroup` only if current equip code expects group behavior.
- Allow re-click of the selected toggle to reach unequip logic; do not configure a group that forbids all-off if unequip is required.
- Keep the actual clickable `RectTransform` axis-aligned with the visible button.
- Do not rotate a diamond hitbox into a square when transparent corners overlap neighbors.
- Verify hierarchy/sorting does not let the right-hand button steal overlap clicks.
