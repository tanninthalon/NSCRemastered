# Extension Boundaries

- Add content with ScriptableObjects and prefab wiring before adding hardcoded branches.
- Add a new persistent manager only if no existing manager owns that state.
- Add a focused component when behavior belongs to one prefab or one feature, rather than expanding a manager into a god object.
- Modify an existing owner when the behavior is a global policy of that owner, such as global tool auto-unequip in `ToolManager`.
- Do not add organ-specific logic to `SubroomInteractable`; keep it in the organ-investigation subsystem.
- Do not make popup-specific animation logic part of `PopupManager`; each `PopupBase` subclass owns its animation.
- Do not make report displays own report data; they render `ReportManager.CurrentReport`.
