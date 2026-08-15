# Authoring: Items And Clues

## Add An Item

- Create `ItemSO` under `Assets/Items/` through `Create > NSC > Inventory > Item`.
- Assign a globally unique item ID.
- Assign player-facing display name and sprite.
- Use `GiveItem` in a tool behavior or a focused gameplay API to add it.
- Use an `ItemSO` reference as the required interaction item.
- Enable consume behavior only for destructive processing.
- Verify inventory display, equip popup, exclusive equip, removal, and re-collection policy.

## Add A Clue

- Create `ClueData` under `Assets/CluesData/`.
- Assign a globally unique, stable `ClueID`.
- Add every main report update needed from this observation.
- Assign `TargetOrgan` for organ updates; use legacy `OrganID` only for old content.
- Add every organ update needed from this observation.
- Keep ordered mark/wound entries in desired display order.
- Assign the clue to a tool behavior, lab result, interpretation, or other supported collector.
- Add the clue ID to quest and interpretation requirements where relevant.
- Test duplicate collection is idempotent.
