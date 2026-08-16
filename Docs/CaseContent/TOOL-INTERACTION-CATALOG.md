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
| Skull fracture | `Pen` | Observe and report | One-shot | Unique radiology clue required |
| Cervical fracture | `Pen` | Observe and report | One-shot | Unique radiology clue required |
| Both lungs | `Syringe` | Give fluid specimen | One-shot/shared key | Item and laboratory result clue require approval |
| Pericardial fluid | `Syringe` | Give fluid specimen | One-shot | Item and laboratory result clue require approval |
| Peritoneal fluid | `Syringe` | Give fluid specimen | One-shot | Item and laboratory result clue require approval |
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
| Centrifuge tube | `GastricContents` | `CustomItem` + consume + give processed gastric tube | Processed-tube item requires approval if none exists |
| Centrifuge machine | Processed gastric tube | `CustomItem` + consume + give centrifuged specimen | Must precede spectrometer route |
| Spectrometer | Centrifuged gastric specimen | `CustomItem` + consume + `UpdateReport` | `GastricContentsResult` |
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
