# World Click Resolution Flow

```mermaid
flowchart TD
    A["Left click"] --> B{"Pointer over UI?"}
    B -->|Yes| Z["UI handles click; world stops"]
    B -->|No| C["Registry samples Collider2D hits"]
    C --> D["Sort by visual and hierarchy priority"]
    D --> E{"Inside current inspection hierarchy?"}
    E -->|No| Z2["Reject click"]
    E -->|Yes| F{"Matching tool or item behaviors?"}
    F -->|Yes| G["Execute every matching behavior"]
    G --> H["Apply global auto-unequip policy"]
    F -->|No| I["Run base Interactable behavior"]
    I --> J["Zoom, UI event, or subroom route"]
```
