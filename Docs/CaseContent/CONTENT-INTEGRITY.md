# Content Integrity Rules

- Use existing prefab directories; do not create a parallel generated-content hierarchy.
- Build prefabs through Unity so file IDs and references are valid; hand-generated YAML can produce corrupt prefabs.
- Keep organ visual and hitbox separate when their active-state timing differs.
- Assign both the body visual and hitbox to organ disappearance handling.
- Do not edit `OpenedTorso` automatically when the task explicitly leaves body composition to the designer.
- Do not fabricate forensic values unless the design explicitly permits authored case completion.
- When values are fabricated for gameplay, label them as game canon in this file and keep them internally consistent.
