# Authoring: Organs

## Add An Organ

- Create or reuse `OrganDefinitionSO` with a unique exact organ ID, display name, default image, and report template data.
- Create an editable Unity prefab under `Assets/Organs/`.
- Put visual content and tool hitboxes in the prefab as needed.
- Author basic, measurement, gross, internal, and histology clues as available.
- Add body visual and separate body hitbox objects to the autopsy body manually.
- Add `OrganInvestigationEntry` to the body hitbox.
- Assign organ ID, specific content prefab, and separate body visual to hide.
- Add `SubroomInteractable` to provide the shared organ-room background.
- Keep `OpenedContentPrefab` available as the source; organ routing may use the specific content without replacing unrelated subroom behavior.
- Add an organ root and `OrganHubEntryInteractable` in the hub.
- Add exact organ ID/root mapping to `OrganInvestigationHubController`.
- Add prefilled report page only if it must exist before any clue.
- Test first inspection, body disappearance, hub reveal, hub reinspection, report tab, and room reset.

## Add An Organ Report Field Update

- Use `ExaminedOrgan` to set organ label/status.
- Use `OrganImage` to set the image shown on the report page.
- Use `OrganWeight` and `OrganSize` for measurements.
- Use `Color` for gross color.
- Use `MarksAndWounds` for ordered notable findings.
- Use `Comment` for gross/internal/histology narrative not represented elsewhere.
- Do not create separate side tabs for paired organs unless the design changes; one organ tab can contain side-specific list data.
