# Core State

- `GameStateManager` exposes `NavigationState` and `InteractionState`.
- `GameStateManager.IsPaused` is the shared runtime pause gate; `SetPaused` publishes `OnPauseStateChanged`.
- Navigation values are `RoomView`, `OverviewView`, and `SubRoomView`.
- Interaction values are `Idle` and `InspectingObject`.
- Setters are no-ops when the value is unchanged and fire events when it changes.
- `GameSessionResetHotkey` listens for keyboard `0` or numpad `0` and requests an active-room rebuild.
- `PauseMenuController` sets time scale to zero while paused, restores the previous value on resume, and updates the shared pause gate so world clicks cannot execute behind the overlay.
