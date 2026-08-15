# Current Case And Authored Content

## Case Identity

- Case working source: `Forensic_Pathology_Case_Glass_Half_Empty.pdf` supplied outside the repository.
- Decedent: Narin Vachirakorn.
- Age: 42.
- Sex: male.
- Race/national context: Thai.
- Height: 176 cm.
- Weight: 78.4 kg.
- Scene context: found in an office with a broken drinking glass and circumstances requiring toxicology and injury interpretation.
- Canonical report template: `Assets/ReportData/Tutorial.asset`.

## Correct Interpretation

- Cause of death: acute sodium azide poisoning.
- Route: oral ingestion.
- Manner of death: homicide.
- Probable time of death: approximately 19:30 to 21:30 on 10 July 2026.
- Broader postmortem estimate used during investigation: approximately 4 to 8 hours.
- Facial laceration: recent but nonfatal.
- Left forearm contusions: recent but nonfatal.
- Injuries must not replace poisoning as the fatal mechanism.

## Authored Interpretation Assets

- `Assets/Interpretation/Interp_Poisoning.asset` represents the poisoning conclusion.
- `Assets/Interpretation/Interp_Trauma.asset` represents the trauma alternative.
- Availability is driven by each asset's required clue IDs.
- Report updates are driven by the asset's update list, with title-to-cause fallback when no explicit cause update is authored.
- Selection is reversible until sign-off because interpretation values are report overlays.

## Implemented Top-Level Quest Order

- `BodyIdentify`: identify and establish the body record.
- `ExternalExam`: document non-injury external findings and distinguishing features.
- `PostmortemChanges`: establish postmortem indicators and time-related findings.
- `ExternalInjuries`: document and measure injuries.
- `CollectEvidence`: collect and review trace/reference evidence.
- `Imaging`: complete regional imaging.
- `Cavity`: open and document body cavities and fluids.
- `CraniumExam`: complete head, skull, dura, brain, and oral examination.
- `ThoraxExam`: complete major thoracic and abdominal organ examinations.
- `ToxicologySampling`: collect toxicology specimens.
- `Histology`: collect/process representative slides and review them.
- `ToxicologyTest`: run laboratory testing on toxicology specimens.
- `Intepret`: select the case interpretation; asset spelling is currently `Intepret`.
- `Completion`: finish and sign the report.

## Implemented Quest Children

- `ExternalExam`: `AppendixScar`, `Nevus`, `ShoulderScar`, `Frothing`, `LipDiscoloration`, `LigatureMark`, `ArmInjection`, `ChemicalBurn`.
- `PostmortemChanges`: `MeasureTemperature`, `GastricContent`.
- `ExternalInjuries`: `FacialLaceration`, `Ecchymosis`, `Hemorrhage`, `ForearmContusion`, `HandAbration`.
- `CollectEvidence`: `FingernailScraping`, `HairCollect`, `BuccalSwab`, `ReviewFingernail`, `ReviewBuccal`.
- `Imaging`: `HeadImaging`, `NeckImaging`, `ChestImaging`, `AbdomenImaging`.
- `Cavity`: `OpenBody`, `FatMuscle`, `PleuralFluid`, `PrecardialFluid`, `PeritonealFluid`.
- `CraniumExam`: `ScalpHemorrhage`, `SkullExam`, `DuraExam`, `BrainExam`, `OralExam`.
- `ThoraxExam`: `CoronaExam`, `PneumonicExam`, `HepaticExam`, `PyloricExam`, `PancreaticExam`, `IntestineExam`, `RenalExam`.
- `ToxicologySampling`: `PeripheralFemoralBlood`, `HeartBlood`, `Urine`, `VitreousHumor`, `GastricContent`, `LiverTissue`, `KidneyTissue`, `Bile`.
- `Histology`: `BrainSlide`, `HeartSlide`, `LungSlide`, `LiverSlide`, `KidneySlide`, `PancreasSlide`, `AdrenalSlide`, `ThyroidSlide`, `FacialWoundSlide`, `ForearmContusionSlide`, `ReviewSlides`.
- `ToxicologyTest`: `PeripheralBlood`, `GastricContent`, `UrineTest`, `LiverTest`, `HeartBloodTest`, `KidneyTest`, `BileTest`, `VitreousTest`.

## Quest Coverage Gaps

- The full intended procedure also includes explicit case-brief review and clothing/property documentation.
- Those steps are not represented as current top-level quest assets.
- Many child quest assets are structural content and must be checked for `AutoCompleteFromClues` plus required clue IDs before they can be called fully wired.
- Asset spelling errors such as `Intepret`, `PrecardialFluid`, `HandAbration`, and `Contuision` are existing IDs/paths; renaming requires reference migration.
- Do not correct serialized ID spellings casually because scenes and prefabs may reference them.

## Organ Definitions And Prefabs

- Authored organ report definitions: adrenal glands, brain, esophagus, gallbladder, heart, kidneys, liver, lungs, pancreas, pituitary, prostate, small/large intestines, spleen, stomach, testes, thyroid, and urinary bladder.
- Additional report categories: histology, toxicology, and trace evidence.
- Organ prefabs exist under `Assets/Organs/` for the authored organ set.
- Body hitbox IDs currently observed: `bladder`, `liver`, `esophagus`, `lungs`, `gallbladder`, `pancreas`, `kidney`, `heart`, `stomach`, and `intestine`.
- Body hitbox IDs and `OrganDefinitionSO.OrganID` values must be made exact before relying on report-page lookup.
- The organ hub has historically mapped only lungs, heart, liver, stomach, esophagus, and intestine; verify gallbladder, bladder, kidneys, pancreas, and later organs in the hub list.

## Organ Data Pattern

- `Basic` clues establish organ identity or initial report data.
- `Measurements` clues fill weight and/or size.
- `Gross` clues fill color, external appearance, marks, or comments.
- `Internal` clues fill cut-surface or internal findings.
- `Histology` clues fill microscopic findings when that organ has a slide workflow.
- Every clue can update ordered organ marks/wounds without replacing unrelated entries.
- Organ image is supplied through the organ report definition or an organ-targeted clue update.

## Specimens And Items

- Trace/reference items include fingernail scrapings, hair standard, buccal swab, clothing stain swab, and DNA-related samples.
- Blood items include peripheral femoral blood, heart blood, blood syringe, and blood vial definitions.
- Fluid/content items include urine, vitreous humor, gastric contents, and bile.
- Toxicology tissue items include liver and kidney samples.
- Histology tissue/slide items exist for brain, heart, lungs, liver, kidneys, pancreas, adrenal glands, thyroid, facial wound, and forearm contusion.
- Item possession uses exact `ItemSO.ItemID`; duplicate IDs are rejected.
- Laboratory interactions should consume the correct specimen only when intended and produce a result clue.

## Laboratory Result Clues

- Toxicology results exist for peripheral femoral blood, heart blood, urine, liver, kidney, bile, and gastric contents.
- Vitreous chemistry has a result clue.
- Trace/reference results exist for buccal sample, fingernail trace, hair standard, and clothing stain.
- Histology results exist for key organs and both relevant injuries.
- Result clues are the bridge from instrument use to report update, interpretation availability, and quest completion.

## Room Content Assets

- Main registered gameplay data currently includes `ForensicRoom`, `LabRoom`, and `OrganHubContent` in `MainScene`.
- Additional authored `RoomData` assets include `CentrifugeRoom`, `ElectrophoresisRoom`, `Histology`, `MicroscopeRoom`, `OrganInvestigationRoom`, `SpectrometerRoom`, and `XrayRoom`.
- An authored `RoomData` asset does not become loadable through the manager until it is registered or opened through a supported direct-prefab path.
- Room IDs are case-sensitive string keys in practice and must match controllers and callers exactly.

## Content Integrity Rules

- Use existing prefab directories; do not create a parallel generated-content hierarchy.
- Build prefabs through Unity so file IDs and references are valid; hand-generated YAML can produce corrupt prefabs.
- Keep organ visual and hitbox separate when their active-state timing differs.
- Assign both the body visual and hitbox to organ disappearance handling.
- Do not edit `OpenedTorso` automatically when the task explicitly leaves body composition to the designer.
- Do not fabricate forensic values unless the design explicitly permits authored case completion.
- When values are fabricated for gameplay, label them as game canon in this file and keep them internally consistent.

