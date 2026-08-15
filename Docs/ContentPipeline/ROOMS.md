# Authoring: Rooms

## Add A Main Room

- Create a room prefab under `Assets/Rooms/` in the existing intended room folder.
- Add `RoomController` to the prefab root.
- Assign a unique exact `RoomId`.
- Create `RoomData` through `Create > NSC > Room Data` under `Assets/RoomData/`.
- Set `RoomData.RoomId` exactly equal to `RoomController.RoomId`.
- Assign the room prefab to the `RoomData`.
- Add the `RoomData` to `RoomManager` on `MainScene/Manager` if it must be manager-loadable.
- Add navigation UI or a supported caller that requests the exact room ID.
- Test first load, return load, camera snap, room registration, and key reuse.

## Add A Subroom

- Add `SubroomInteractable` to a clickable object that already has a `Collider2D`.
- Assign a `RoomData` background when the background is a registered reusable room.
- Otherwise assign direct background prefab and a stable subroom prefab ID.
- Assign `OpenedContentPrefab` for foreground content that sits over the shared background.
- Keep foreground transforms authored correctly in the prefab when no runtime anchor is needed.
- Test open, close, history return, dynamic-content cleanup, and re-open without duplicate instances.
