# Rooms

- `RoomData` defines a room ID and room prefab.
- `RoomController` registers itself with `RoomManager` when enabled.
- `RoomManager` caches `RoomData`, instantiates room prefabs, and reuses registered room instances.
- `LoadRoom` enters a main room and clears subroom history as appropriate.
- `LoadSubRoom` pushes the current context onto history.
- `ReplaceSubRoom` swaps the current subroom without adding an unwanted history entry.
- `ExitSubRoom` returns to the most recent valid history context.
- Room transitions reset active inspection and snap the camera before changing content.
- Dynamic content can be spawned into a room controller and cleared when that context exits.
- `ResetActiveRoomFromPrefab` destroys only the current room instance, recreates it from the registered prefab, and keeps session-level state.
- Room fades use unscaled time and clear the transition guard in a `finally` block, so pausing gameplay or an exception during content activation cannot permanently block later room changes.
