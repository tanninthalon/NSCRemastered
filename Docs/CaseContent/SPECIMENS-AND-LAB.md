# Specimens, Items, And Laboratory Results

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
