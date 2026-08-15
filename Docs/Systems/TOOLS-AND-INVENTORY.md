# Tools, Inventory, And Tool Behaviors

## Tools And Inventory

- Built-in tools: `None`, `Pen`, `Marker`, `Syringe`, `Thermometer`, `Ruler`, `Scalpel`, `Forceps`, and `Swab`.
- `CustomItem` is an internal sentinel for an equipped `ItemSO`.
- Clicking the currently equipped tool unequips it.
- Clicking a different tool changes directly to that tool.
- Equipping an item clears the tool; equipping a tool clears the item.
- `ToolManager` can globally unequip after a successful tool use.
- Removing an equipped item from inventory automatically unequips it.
- Tool and item equip can display a black item-name popup using the configured popup prefab.
- `InventoryManager.AddItem` ignores duplicate item IDs.
- `InventoryManager` emits `OnItemAdded` and `OnItemRemoved`.

## Tool Interactions

- `ToolInteractable` evaluates every matching behavior entry, not only the first one.
- Multiple entries for the same tool can run together; use this for a repeatable measurement plus a one-shot score adjustment.
- A matching tool/item behavior executes and suppresses the normal zoom interaction for that click.
- A mismatched equipped tool does not execute tool behavior and falls back to base `Interactable` behavior.
- No equipped tool also falls back to base `Interactable` behavior unless a `None` behavior is authored.
- Behavior flags are `SwitchState`, `UpdateReport`, `GiveItem`, `ConsumeItem`, `ToggleObjects`, `CompleteQuest`, `ShowDialogue`, `ShowTextPopup`, `ChangeInvestigationPoints`, and `ShowMeasuredData`.
- `SwitchState` changes the active visual/state variant.
- `UpdateReport` collects one `ClueData` through `ReportManager`.
- `GiveItem` adds an `ItemSO`; `ConsumeItem` removes one.
- `ToggleObjects` uses explicit enable and disable lists.
- `CompleteQuest` requests quest completion by quest ID.
- `ShowDialogue` and `ShowTextPopup` use `PopupManager` placement and offsets.
- `ChangeInvestigationPoints` supports a list of category/delta entries in one action.
- `ShowMeasuredData` presents a confirmation popup and commits its clue only when the popup is clicked.
- `OneShot` locks one behavior entry or every behavior sharing the same non-empty one-shot key.
- A shared one-shot key locks that action group, not the whole hitbox and not unrelated behavior entries.
