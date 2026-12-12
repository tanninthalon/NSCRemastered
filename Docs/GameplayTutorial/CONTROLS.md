# Controls And Interaction

## Session Start

- Start in `MainMenu`.
- Starting a case loads `MainScene`.
- `MainScene` initializes the persistent managers and loads the first registered room.
- The current `RoomManager` setup auto-loads the first configured room, normally `Forensic`.
- A dialogue sequence may play on scene start when its `_playOnStart` field is enabled.
- Tutorial dialogue can pause until highlighted navigation or room objects are clicked.

## Basic Controls

- Left-click the highest-priority world interactable under the cursor.
- Left-click UI buttons for navigation, tools, inventory, report, quest, and interpretation actions.
- Click an inspectable object to zoom or open its inspection UI when no matching tool action consumes the click.
- Click a different tool to switch directly to it.
- Click the equipped tool again to unequip it.
- Equip an inventory item through its inventory UI; this clears any built-in tool.
- Drag a sticky note from any part of its surface, including over option buttons after drag threshold is passed.
- Use the mouse wheel to scroll interpretation options; left-drag does not scroll the list.
- Press keyboard `0` or numpad `0` in development to rebuild the current room from its prefab.
- Press `Esc` to pause. Press it again to resume; when Settings is open, the first `Esc` returns to the main pause view.

## Interaction Decision Order

- If a selected tool or item matches one or more `ToolInteractable` entries, execute every matching entry.
- If no entry matches, use normal `Interactable` behavior such as zooming.
- If no tool is equipped, use normal `Interactable` behavior unless an explicit `None` tool behavior matches.
- Only the top resolved collider receives the click.
- UI under the pointer blocks world clicks.
- While zoomed into one object, only that object's hierarchy can receive world clicks.
