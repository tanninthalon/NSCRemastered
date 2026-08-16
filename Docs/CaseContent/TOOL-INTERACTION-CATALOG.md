# Forensic Tool Interaction Catalog

## Purpose And Status

This is the source catalog for tool-sensitive case content requested for the current forensic workflow. It distinguishes the authored interaction mechanics from the forensic result content that must be approved before prefab wiring.

- Runtime interaction uses `ToolInteractable`; do not create a second interaction component or manager.
- Each listed target requires a `Collider2D` and one `ToolBehaviorEntry` per independently repeatable action.
- Use existing `ItemSO` and `ClueData` assets when their semantic meaning matches. Do not hand-edit prefabs as YAML; wire them through Unity Editor.
- A blank output below means the provided task list specifies the operation but not the report wording, item, clue, score, or quest outcome. It remains an authoring decision, not an implementation default.

## Runtime Availability

- `ForensicRoom` is registered in the current `MainScene` room list.
- `XrayRoom`, `CentrifugeRoom`, `SpectrometerRoom`, and `MicroscopeRoom` are registered in `RoomManager` on the `Manager` object in `MainScene`. No editor registration helper is required.
- Their authored `RoomData.RoomId` values are `xray`, `centrifuge`, `spectrometer`, and `microscope`. Every corresponding `RoomController.RoomId` must remain an exact match.
- The room prefabs already contain `ToolInteractable` targets. Extend their existing behavior lists and item IDs rather than creating a second interaction component or registration helper.

## Implemented Workflow Content

- `PleuralFluid`, `PericardialFluid`, and `PeritonealFluid` now give the unique specimen items `case_pleural_fluid`, `case_pericardial_fluid`, and `case_peritoneal_fluid` through their existing `Syringe` behaviors.
- `LungsIntact` also accepts `Syringe` and shares the `case_pleural_fluid` one-shot key with the forensic-room pleural-fluid target.
- The gastric route is now enforced: `GastricContents` -> `GastricCentrifugeTube` -> `CentrifugedGastricSpecimen` -> `GastricContentsResult`. The direct `GastricContents` spectrometer behavior was removed.
- The microscope slide station now prepares heart, liver, kidneys, and pancreas histology slides in addition to the existing lung route. Each entry consumes the equipped tissue item and gives its matching slide.
- The spectrometer already accepts `UrineSpecimen`, `BileSpecimen`, and `VitreousHumor`. Each entry consumes the equipped specimen, is one-shot, and collects `UrineResult`, `BileToxicologyResult`, or `VitreousChemistryResult` respectively.
- X-ray head and neck targets are operational `Pen` interactions. They currently complete their existing imaging quests and show a one-shot result popup, but intentionally have no `ClueData` assigned yet.

## Forensic Room

| Target | Required input | Entry behavior | Repeatability | Output/dependency |
| --- | --- | --- | --- | --- |
| Appendix scar | `Pen` | Observe and report | One-shot | Unique gross-finding clue required |
| Head wound | `Pen` | Observe and report | One-shot | Unique wound clue required |
| Neck compression marks | `Pen` | Observe and report | One-shot | Unique wound clue required |
| Left-arm contusion | `Pen` | Observe and report | One-shot | Unique wound clue required |
| Right-hand abrasion | `Pen` | Observe and report | One-shot | Unique wound clue required |
| Bilateral fingernails | `Swab` | Give `FingernailScrapings` | One-shot/shared key | `specimen_case_fingernail_trace`; use one shared key if each hand has a separate hitbox |
| Scalp hair | `Forceps` | Give `HairStandard` | One-shot | `case_hair_standard` |
| Buccal mucosa | `Swab` | Give `BuccalSwab` | One-shot | `case_buccal_swab` |
| Lower abdomen / bladder | `Syringe` | Give `UrineSpecimen` | One-shot | `case_urine` |
| Both eyes | `Syringe` | Give `VitreousHumor` | One-shot/shared key | `case_vitreous_humor`; shared key across eye hitboxes |

## X-Ray And Organs

| Target | Required input | Entry behavior | Repeatability | Output/dependency |
| --- | --- | --- | --- | --- |
| Skull / head imaging | `Pen` | Show result popup and complete `head_imaging` | One-shot | Current text records no skull fracture; `ClueData` is pending only if this result must appear in the report |
| Cervical / neck imaging | `Pen` | Show result popup and complete `neck_imaging` | One-shot | Current text records no hyoid or laryngeal-framework fracture; `ClueData` is pending only if this result must appear in the report |
| Both lungs | `Syringe` | Give `PleuralFluidSpecimen` | One-shot/shared key | `case_pleural_fluid`; laboratory result clue remains pending |
| Pericardial fluid | `Syringe` | Give `PericardialFluidSpecimen` | One-shot | `case_pericardial_fluid`; laboratory result clue remains pending |
| Peritoneal fluid | `Syringe` | Give `PeritonealFluidSpecimen` | One-shot | `case_peritoneal_fluid`; laboratory result clue remains pending |
| Heart blood | `Syringe` | Give blood specimen | One-shot | Reuse an existing blood item only after semantic confirmation |
| Gastric contents | `Syringe` | Give `GastricContents` | One-shot | `case_gastric_contents` |
| Gallbladder bile | `Syringe` | Give `BileSpecimen` | One-shot | `case_bile` |
| Liver tissue | `Scalpel` | Give `LiverTissue` | One-shot | Histology/toxicology route must be selected per result |
| Kidney tissue | `Scalpel` | Give kidney tissue | One-shot | Reuse existing item only after asset-name confirmation |
| Pancreas tissue | `Scalpel` | Give `PancreasTissue` | One-shot | Histology route |
| Heart tissue | `Scalpel` | Give `HeartTissue` | One-shot | Histology route |

## Laboratory Pipeline

| Station | Required equipped item | Behavior | Result/dependency |
| --- | --- | --- | --- |
| Microscope slide preparation | Each tissue specimen | `CustomItem` + consume specimen + give matching slide | Define slide `ItemSO` for every tissue that lacks one |
| Centrifuge tube | `GastricContents` | `CustomItem` + consume + give `GastricCentrifugeTube` | `case_gastric_centrifuge_tube` |
| Centrifuge machine | `GastricCentrifugeTube` | `CustomItem` + consume + give `CentrifugedGastricSpecimen` | `case_centrifuged_gastric_specimen`; must precede spectrometer route |
| Spectrometer | `CentrifugedGastricSpecimen` | `CustomItem` + consume + `UpdateReport` | `GastricContentsResult` |
| Spectrometer | `UrineSpecimen` | `CustomItem` + consume + `UpdateReport` | `UrineResult` |
| Spectrometer | `BileSpecimen` | `CustomItem` + consume + `UpdateReport` | `BileToxicologyResult` |
| Spectrometer | `VitreousHumor` | `CustomItem` + consume + `UpdateReport` | `VitreousChemistryResult` |
| Microscope | Prepared tissue slides | `CustomItem` + consume + `UpdateReport` | One unique histology clue per tissue |

## Authoring Rules

- For observation entries, combine `UpdateReport`, `ShowTextPopup`, score, and quest actions only when they must happen together and have the same repeatability.
- Use `ShowMeasuredData` for values the player must review before committing. Its resulting clue must not be reused by a separate preliminary observation when both should appear in the report.
- Keep specimen collection and report observation separate when the collection is one-shot but the observation should remain readable.
- `ClueID` and `ItemID` are globally unique. `ReportManager` ignores a clue with an ID already collected in the session.
- A paired anatomical source needs a shared one-shot key only when collecting either side must block collection from the other; otherwise leave the key empty.

## Remaining Content Decisions

- Define laboratory result clues and report/quest mappings for pleural, pericardial, and peritoneal fluid. The collection interactions are implemented, but no analysis result is implied until this content exists.
- Decide whether the existing negative X-ray findings must be part of the formal report. If yes, author two unique `ClueData` assets for the already-written head and neck imaging results, then add `UpdateReport` to their existing `Pen` entries. If no, their current popup-and-quest behavior is complete.
- Perform a focused play-mode click test on the small collection hitboxes in `ForensicRoom`. Broad parent colliders can outrank a child source collider, so the intended target must win the raycast at its visible location.

## Verification Snapshot (2026-08-16)

- The live spectrometer target has matching, consuming entries for peripheral blood, urine, liver toxicology tissue, heart blood, kidney toxicology tissue, bile, vitreous humor, and centrifuged gastric specimen.
- Every catalogued laboratory result that has an existing result asset is wired to its corresponding specimen. Fluid samples without a defined result asset remain collection-only by design.
- No second interaction system, manager, or editor registration helper is required for this workflow.
