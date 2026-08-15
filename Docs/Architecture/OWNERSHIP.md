# Runtime Ownership

- `GameStateManager` owns navigation and interaction state.
- `RoomManager` owns room registration, prefab instantiation, room reuse, subroom history, transitions, and active dynamic content.
- `CameraController` owns focus, return, and room snap camera movement.
- `InspectionController` owns the currently inspected interactable and its inspection UI lifecycle.
- `ToolManager` owns exactly one equipped built-in tool or one equipped inventory item.
- `InventoryManager` owns the ordered runtime item list.
- `QuestManager` owns cloned runtime quest trees and completion propagation.
- `ReportManager` owns the cloned runtime case report, organ pages, collected clue IDs, auto-fill state, interpretation overlay, and signed state.
- `InvestigationPointsManager` owns the five hidden score categories.
- `OrganInvestigationManager` owns session-only inspected organ IDs and body/hub routing.
- `PopupManager` owns active popup placement and popup lifetime.
- `UIManager` owns generic panel instances and open/close tracking.
- `EvaluationController` reads surviving runtime state and owns the final typed evaluation sequence.
