# Generic UI

- `UIManager` manages generic panel prefabs and open/close state.
- `UIPanelTrigger` can toggle, open only, or close only.
- Panel slide animation belongs to existing panel/trigger systems; do not create a second panel slider.
- `GameUIController` reacts to navigation/interaction state for room navigation, tray, and case-file panels.
- `MouseWheelOnlyScroll` prevents left-drag scrolling so sticky notes can be dragged while their lists scroll only by wheel.
- `UIDragHandle` and `UIDragProxy` support draggable UI surfaces without stealing short button clicks.
