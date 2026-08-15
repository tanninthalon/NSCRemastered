# Interpretation And Sign-Off Flow

```mermaid
flowchart TD
    A["Collected clue IDs"] --> B["Resolve available interpretations"]
    B --> C["Player selects option"]
    C --> D["Restore previous overlay snapshot"]
    D --> E["Snapshot current affected fields"]
    E --> F["Apply selected interpretation updates"]
    F --> G["Report UI updates immediately"]
    G --> H{"Cause + probable time + valid manner?"}
    H -->|No| I["Signature hotspot hidden"]
    H -->|Yes| J["Signature hotspot active"]
    J --> K["TrySignCase"]
    K --> L["Signature visible; interaction locked"]
    L --> M["Fade and load EvaluationScene"]
```
