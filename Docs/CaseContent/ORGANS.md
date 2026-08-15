# Organs: Definitions, Prefabs, And Clue Pattern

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
