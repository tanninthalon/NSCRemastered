# Dialogue Sequence Flow

```mermaid
flowchart TD
    A["Play sequence"] --> B["Read next step"]
    B --> C{"Step type"}
    C -->|Dialogue| D["Show formatted dialogue and await playback"]
    C -->|TextPopup| E["Show popup and await hide"]
    C -->|ToggleObjects| F["Enable and disable lists"]
    C -->|Wait| G["Wait configured seconds"]
    C -->|SpawnPrefab| H["Instantiate at configured parent and position"]
    C -->|WaitForTargetClick| I["Resolve direct refs and runtime keys"]
    I --> J["Show temporary target highlights"]
    J --> K{"Require all targets?"}
    K -->|Yes| L["Wait until each target clicked"]
    K -->|No| M["Continue after any target clicked"]
    D --> N["Next step"]
    E --> N
    F --> N
    G --> N
    H --> N
    L --> N
    M --> N
    N --> B
```
