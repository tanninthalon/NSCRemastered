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

- `Interactable` is an action-only surface. `ZoomInteractable` owns inspection/camera behavior, while `ToolInteractable` owns tool/item behavior; a target may contain both components on one collider.
- When both components are present, holding any tool/item selects `ToolInteractable`; empty hands select a bare-hand tool behavior when one exists, otherwise `ZoomInteractable`.

- `ToolInteractable` evaluates every matching behavior entry, not only the first one.
- Multiple entries for the same tool can run together; use this for a repeatable measurement plus a one-shot score adjustment.
- A matching tool/item behavior executes without zooming.
- A mismatched equipped tool does not execute tool behavior and invokes the target's authored interaction event without zooming.
- A `RequiredTool = None` entry is treated as a bare-hand tool behavior and executes without zooming.
- With no equipped tool or item, interaction uses a matching `None` behavior; otherwise it follows the normal `Interactable` inspection/zoom flow.
- A mismatched equipped tool or item invokes its authored event and never runs a `None` entry.
- Before a target accepts a compatible tool or item, a mismatched equipped tool or item shows a short yellow cursor popup naming the compatible requirement. After a compatible behavior executes on that target, later mismatched clicks do not show this requirement popup.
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
- Keep effects with different repeatability in separate entries. For example, a repeatable `Ruler` measurement and one-shot `Scalpel` specimen collection can coexist on one hitbox.
- Lab entries that transform an equipped specimen use `RequiredTool = CustomItem`, an `ItemSO` reference (preferred) or ID, and `ConsumeRequiredItemOnUse`. The item is removed and unequipped only after its matching entry executes.
- `ShowMeasuredData` displays the value first. Its `ClueToCollect` is collected only when the player confirms the popup; use its separate confirmation one-shot fields for this commit.
