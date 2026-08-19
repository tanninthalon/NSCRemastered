# Quest Tree: Glass Half Empty

## Implemented Top-Level Quest Order

- `BodyIdentify`: open the Case Report to identify and establish the body record.
- `ExternalExam`: document non-injury external findings and distinguishing features with the Pen.
- `PostmortemChanges`: establish postmortem indicators and time-related findings; confirm the temperature measurement popup to collect its clue.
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
