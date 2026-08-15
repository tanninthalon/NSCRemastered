# Organ Investigation Flow

```mermaid
flowchart TD
    A["Autopsy room body zoom"] --> B["Click organ body hitbox"]
    B --> C["OrganInvestigationEntry delegates"]
    C --> D["Mark organ inspected"]
    D --> E["Disable body visual and body hitbox"]
    E --> F["Load shared organ background plus specific content"]
    F --> G{"Leave specific room"}
    G -->|Opened from body| H["Replace route with organ hub"]
    H --> I["Show every inspected and mapped organ root"]
    I --> J["Click organ hub entry"]
    J --> F
    G -->|Opened from hub| H
```
