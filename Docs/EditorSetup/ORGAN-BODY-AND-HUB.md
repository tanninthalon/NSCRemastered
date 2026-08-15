# Organ Body And Hub Setup

- Keep body visual and body hitbox as separate objects when they enable/disable differently.
- Assign the body hitbox's `OrganInvestigationEntry` specific organ content.
- Assign body visual to the explicit hide field.
- Let the entry disable its own hitbox; do not require visual to be its child.
- Keep `SubroomInteractable.OpenedContentPrefab` assigned for the organ content source.
- Add hub visual/hitbox root to the manual hub mapping with exact organ ID.
- Verify the hub root begins inactive for an uninspected organ.
