# Case Overview: Glass Half Empty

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
- `Assets/Interpretation/Interp_Alcohol.asset` represents the alcohol-intoxication differential.
- `Assets/Interpretation/Interp_NaturalCardiac.asset` represents the natural-cardiac-death differential.
- `Assets/Interpretation/Interp_AccidentalExposure.asset` represents accidental chemical exposure.
- `Assets/Interpretation/Interp_Suicide.asset` represents suicide by ingestion.
- Availability is driven by each asset's required clue IDs.
- Report updates are driven by the asset's update list, with title-to-cause fallback when no explicit cause update is authored.
- Selection is reversible until sign-off because interpretation values are report overlays.
- The final poisoning interpretation requires actual peripheral-blood, gastric, urine, liver, injury, and fingernail-trace clue IDs; it does not use the obsolete `toxicology` ID.
