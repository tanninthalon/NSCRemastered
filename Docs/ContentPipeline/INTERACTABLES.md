# Authoring: Interactables

## Add A Normal Interactable

- Add a `Collider2D` whose shape matches the visible click area.
- Add `Interactable` for an action-only click surface.
- Add `ZoomInteractable` instead when the camera should inspect the target.
- On `ZoomInteractable`, assign `InspectTarget` and an optional custom UI prefab.
- Wire `OnInteractEvent` for local one-off behavior.
- Keep visual sorting and collider overlap intentional because click priority uses render metadata.
- Test with no tool, matching tool, mismatching tool, and while another object is inspected.

## Add A Tool Interaction

- Add or reuse `ToolInteractable` on an object with `Collider2D`.
- Add one `ToolBehaviorEntry` per independently repeatable or independently one-shot action.
- Select a required built-in tool, or select `CustomItem` plus a required `ItemSO`. Do not use `None` to require an item.
- Use `RequiredTool = None` only for an empty-hand behavior. A held but mismatched tool/item must not execute the behavior or fall through to zoom.
- Combine behavior flags only when those effects should always execute together.
- Use multiple score entries for multi-category scoring.
- Assign one-shot only to the action that must lock.
- Give equivalent actions on multiple hitboxes the same non-empty shared one-shot key.
- Leave repeatable measurement on a separate non-one-shot entry.
- Use global auto-unequip in `ToolManager` rather than adding per-interactable unequip flags.
- Test every matching entry fires and unrelated entries remain available.
- For specimen processing, set `ConsumeRequiredItemOnUse` on the matching `CustomItem` entry instead of using a separate generic `ConsumeItem` action.
- For a player-confirmed measurement, use `ShowMeasuredData`; do not also set `UpdateReport` on the same entry, or the clue would be collected before confirmation.
