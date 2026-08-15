# Organ Investigation

- `OrganInvestigationEntry` lives on the body organ hitbox.
- It supplies the organ ID, organ-specific content prefab, and the separate body visual to hide.
- The same hitbox can also hold `SubroomInteractable` for the shared background metadata.
- First body inspection marks the organ inspected and hides both body visual and body hitbox.
- It loads a reusable organ background with organ-specific foreground content.
- Leaving a body-opened organ room routes to the organ hub.
- Leaving a hub-opened organ room routes back to the hub through normal subroom history.
- `OrganInvestigationHubController` shows only manually mapped roots whose IDs are inspected.
- Unmapped hub organs remain in their authored state; every organ must be added explicitly.
- Inspected state is session-only and survives room prefab reuse.
