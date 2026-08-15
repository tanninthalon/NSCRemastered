# Clue To Report And Quest Flow

```mermaid
flowchart LR
    A["Tool behavior or lab result"] --> B["ReportManager.CollectClue"]
    B --> C{"ClueID already collected?"}
    C -->|Yes| D["Ignore duplicate"]
    C -->|No| E["Store ID and clue reference"]
    E --> F["Apply main field updates"]
    E --> G["Create or update organ page"]
    E --> H["Evaluate auto-fill definitions"]
    F --> I["OnReportUpdated"]
    G --> I
    H --> I
    I --> J["Refresh report UI"]
    I --> K["Refresh sign-off readiness"]
    I --> L["Quest clue requirement check"]
    I --> M["Automatic report popup"]
    L --> N["Complete eligible child quest"]
    N --> O["Complete parent when all children done"]
    O --> P["Automatic quest popup"]
```
