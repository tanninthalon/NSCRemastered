# Authoring: Interactables

## Add A Normal Interactable

- Add a `Collider2D` whose shape matches the visible click area.
- Add `Interactable`.
- Assign `InspectTarget` if the camera should zoom.
- Assign custom UI prefab only when the interaction needs dedicated inspection UI.
- Wire `OnInteractEvent` for local one-off behavior.
- Keep visual sorting and collider overlap intentional because click priority uses render metadata.
- Test with no tool, matching tool, mismatching tool, and while another object is inspected.

## Add A Tool Interaction

- Add or reuse `ToolInteractable` on an object with `Collider2D`.
- Add one `ToolBehaviorEntry` per independently repeatable or independently one-shot action.
- Select required built-in tool or required `ItemSO`.
- Combine behavior flags only when those effects should always execute together.
- Use multiple score entries for multi-category scoring.
- Assign one-shot only to the action that must lock.
- Give equivalent actions on multiple hitboxes the same non-empty shared one-shot key.
- Leave repeatable measurement on a separate non-one-shot entry.
- Use global auto-unequip in `ToolManager` rather than adding per-interactable unequip flags.
- Test every matching entry fires and unrelated entries remain available.
