# Scene, Bootstrap, And Reset Flows

## Bootstrap And Scene Flow

```mermaid
flowchart LR
    A["MainMenu scene"] -->|Start game| B["MainScene"]
    B --> C["Manager singletons initialize"]
    C --> D["RoomManager loads first room prefab"]
    D --> E["Gameplay loop"]
    E -->|TrySignCase succeeds| F["Signature and interaction lock"]
    F --> G["Full-screen fade"]
    G --> H["EvaluationScene"]
    H -->|Main menu button| A
```

## Runtime Reset Scope

```mermaid
flowchart LR
    A["Press 0"] --> B["Remember active room source and ID"]
    B --> C["End inspection and unregister room"]
    C --> D["Destroy current room instance"]
    D --> E["Instantiate fresh room prefab"]
    E --> F["Re-register and enter fresh room"]
    F --> G["Keep runtime report, quests, inventory, score, and inspected-organ state"]
```
