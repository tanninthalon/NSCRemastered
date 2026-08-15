# Core State

- `GameStateManager` exposes `NavigationState` and `InteractionState`.
- Navigation values are `RoomView`, `OverviewView`, and `SubRoomView`.
- Interaction values are `Idle` and `InspectingObject`.
- Setters are no-ops when the value is unchanged and fire events when it changes.
- `GameSessionResetHotkey` listens for keyboard `0` or numpad `0` and requests an active-room rebuild.
