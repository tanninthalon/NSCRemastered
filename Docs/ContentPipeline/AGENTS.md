# Content Authoring Pipeline

## General Rules

- Create the definition asset first, then wire a real Unity prefab or scene object to it.
- Use Unity Editor prefab creation for valid file IDs; do not synthesize prefab YAML.
- Store assets in the existing feature directory rather than creating parallel generated folders.
- Keep IDs stable after content is referenced.
- Use ScriptableObject references instead of new magic strings.
- Test content in play mode and confirm its manager log, report effect, quest effect, and reset behavior.
- Update `Docs/CaseContent/AGENTS.md` and `Docs/ChangeLog/AGENTS.md` with every content addition.

## Add A Main Room

- Create a room prefab under `Assets/Rooms/` in the existing intended room folder.
- Add `RoomController` to the prefab root.
- Assign a unique exact `RoomId`.
- Create `RoomData` through `Create > NSC > Room Data` under `Assets/RoomData/`.
- Set `RoomData.RoomId` exactly equal to `RoomController.RoomId`.
- Assign the room prefab to the `RoomData`.
- Add the `RoomData` to `RoomManager` on `MainScene/Manager` if it must be manager-loadable.
- Add navigation UI or a supported caller that requests the exact room ID.
- Test first load, return load, camera snap, room registration, and key reuse.

## Add A Subroom

- Add `SubroomInteractable` to a clickable object that already has a `Collider2D`.
- Assign a `RoomData` background when the background is a registered reusable room.
- Otherwise assign direct background prefab and a stable subroom prefab ID.
- Assign `OpenedContentPrefab` for foreground content that sits over the shared background.
- Keep foreground transforms authored correctly in the prefab when no runtime anchor is needed.
- Test open, close, history return, dynamic-content cleanup, and re-open without duplicate instances.

## Add A Normal Interactable

- Add a `Collider2D` whose shape matches the visible click area.
- Add `Interactable`.
- Assign `InspectTarget` if the camera should zoom.
- Assign custom UI prefab only when the interaction needs dedicated inspection UI.
- Wire `OnInteractEvent` for local one-off behavior.
- Keep visual sorting and collider overlap intentional because click priority uses render metadata.
- Test with no tool, matching tool, mismatching tool, and while another object is inspected.

## Add A Tool Interaction

- Add or reuse `ToolInteractable` on an object with `Collider2D`.
- Add one `ToolBehaviorEntry` per independently repeatable or independently one-shot action.
- Select required built-in tool or required `ItemSO`.
- Combine behavior flags only when those effects should always execute together.
- Use multiple score entries for multi-category scoring.
- Assign one-shot only to the action that must lock.
- Give equivalent actions on multiple hitboxes the same non-empty shared one-shot key.
- Leave repeatable measurement on a separate non-one-shot entry.
- Use global auto-unequip in `ToolManager` rather than adding per-interactable unequip flags.
- Test every matching entry fires and unrelated entries remain available.

## Add An Item

- Create `ItemSO` under `Assets/Items/` through `Create > NSC > Inventory > Item`.
- Assign a globally unique item ID.
- Assign player-facing display name and sprite.
- Use `GiveItem` in a tool behavior or a focused gameplay API to add it.
- Use an `ItemSO` reference as the required interaction item.
- Enable consume behavior only for destructive processing.
- Verify inventory display, equip popup, exclusive equip, removal, and re-collection policy.

## Add A Clue

- Create `ClueData` under `Assets/CluesData/`.
- Assign a globally unique, stable `ClueID`.
- Add every main report update needed from this observation.
- Assign `TargetOrgan` for organ updates; use legacy `OrganID` only for old content.
- Add every organ update needed from this observation.
- Keep ordered mark/wound entries in desired display order.
- Assign the clue to a tool behavior, lab result, interpretation, or other supported collector.
- Add the clue ID to quest and interpretation requirements where relevant.
- Test duplicate collection is idempotent.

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

## Add Report Auto-Fill

- Create `ReportAutoFillDefinitionSO` under the matching report/clue content directory.
- Assign a unique auto-fill ID.
- List every required clue ID.
- Add ordered main-report updates.
- Add organ update blocks with exact target organ definitions/IDs.
- Add the definition to `CaseReportSO.AutoFillDefinitions` on the report template.
- Do not drag auto-fill definitions into `ReportManager`; the manager resolves them from the runtime report template.
- Test all-but-one clue, final clue, one-time application, and duplicate clue collection.

## Add A Quest

- Create `QuestSO` under `Assets/Quests/` in the matching stage folder.
- Assign globally unique stable `QuestID`.
- Write a concise player-facing description stating the observable objective.
- Add subquest assets in desired display order.
- Enable clue auto-completion only when the quest has concrete clue IDs.
- Add all required clue IDs for an all-of requirement.
- Add only top-level quests to `QuestManager`; children are reached recursively.
- For action-only completion, use `CompleteQuest` behavior with exact quest ID.
- Test child completion, parent propagation, popup, collapsed layout, and wrapped text.

## Add An Interpretation

- Create `InterpretationDefinitionSO` under `Assets/Interpretation/`.
- Assign stable ID, title, and player-facing description.
- List the clue IDs that make the choice available.
- List report fields the selection should overlay.
- Include injury/wound clue requirements needed by evaluation body output.
- Add the asset to the interpretation sticky-note source list.
- Test unavailable, newly available, selected, changed selection, cleared selection, and sign-off readiness.

## Add Dialogue

- Assign a `DialogueBoxController` prefab to `PopupManager` default dialogue field or pass a specific prefab in code.
- Configure TMP body, bubble `RectTransform`, `ContentSizeFitter`/layout behavior, and optional typewriter audio.
- Anchor/pivot the bubble so expansion occurs right and down when required.
- Write formatted text using the documented mini-language.
- Use `ShowDialogue`, `ShowDialogueAt`, or cursor-relative overloads.
- Let the dialogue controller start animation in `OnShow`; `PopupManager` only places it.
- Test long wrapping, parser mode changes, speed persistence, close token, and missing audio.

## Add A Dialogue Sequence

- Add `DialogueSequencePlayer` to the scene or stable bootstrap object.
- Enable play-on-start only for sequences that should begin when the level opens.
- Add ordered steps of the six supported types.
- Use direct click references only for objects available in the same scene/prefab editing context.
- Use target keys for room objects instantiated at runtime.
- Add `DialogueSequenceClickTarget` directly to every clickable/highlighted target.
- Use the same key on multiple targets when either or all equivalent targets should resolve together.
- Set `RequireAllClickTargets` false when any target can continue.
- Test registration logs, resolved count, highlight visibility, click notification, and continuation.

## Add A Popup

- Derive visual behavior from `PopupBase` or use `TextPopupController`/`DialogueBoxController`.
- Build an editable prefab under `Assets/UIPrefab/`.
- Assign its own width, anchors, content sizing, and animation settings in the prefab.
- Assign it as a default manager prefab only when it is a global style.
- Use placement anchor plus local offset for anchor-relative display.
- Use custom anchored position for exact canvas-local display.
- Use cursor placement for pointer-relative display.
- Do not make `PopupManager` overwrite prefab width for presentation styling.
- Test with canvas scale changes and more than one active placement.

## Add An Evaluation Outcome

- Keep report and score as the source of truth.
- Add or change rank thresholds in `EvaluationController` serialized configuration.
- Add explicit correctness comparison only if wrong answers need different narrative.
- Keep title, intro animation gate, rank, time, and body order synchronized with docs.
- Test double-click skip, empty optional body values, long text duration, and main-menu reveal.

