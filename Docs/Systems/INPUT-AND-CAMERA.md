# Input, Interaction, And Camera

## Input And Interaction

- `ClickInputHandler` reads pointer input from Unity's Input System.
- UI pointer hits block world interaction.
- `InteractableRegistry` uses `Physics2D.OverlapPointNonAlloc` with a fixed buffer of 10 hits.
- Highest hit priority wins; overlapping interactables do not all execute.
- Base `Interactable.OnInteract` focuses the inspection target, invokes its UnityEvent, and notifies dialogue click targets.
- `Interactable` snapshots direct-child active states before zooming.
- Exiting inspection restores children to their exact pre-inspection active state.
- `SubroomInteractable` can open a room background and optional foreground content prefab.
- A `SubroomInteractable` with `OrganInvestigationEntry` delegates organ routing and does not run normal subroom loading twice.

## Camera And Inspection

- `InspectionController` tracks one current interactable.
- Entering inspection moves camera to `InspectTarget`, activates inspection children, and opens optional custom UI.
- Exiting inspection restores child visibility and camera position.
- `CameraController.SnapToRoom` is used for immediate room/subroom transitions.
- Room navigation must not leave the camera slowly tweening from a previous zoom state.
