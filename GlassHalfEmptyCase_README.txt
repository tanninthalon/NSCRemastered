GLASS HALF EMPTY - STATIC CASE CONTENT

These are ordinary Unity prefabs and ScriptableObject assets. They are not generated at runtime or maintained by an editor generator.
OpenedTorso and ForensicRoom are intentionally untouched. Wire the organ prefabs into your revised torso flow when ready.

Paired lungs, kidneys, adrenal glands, and testes use one report tab with explicit right/left values.
Document-specified values are preserved where available. Plausible fictional measurements were added for gallbladder, urinary bladder,
testes, pituitary, stomach, esophagus, and intestines because the supplied case did not provide complete report-form values for them.

Organ interaction:
- Pen records identity, image, weight, and color.
- Ruler opens measured data and commits dimensions when confirmed.
- Forceps records external/gross findings.
- Scalpel records internal findings and, for documented histology organs, gives a tissue specimen.
- Syringe or scalpel collects the documented toxicology specimen where applicable.

Lab interaction:
- Raw tissue -> Histology Processor -> prepared slide.
- Prepared slide -> Microscope Analyzer -> histology report result.
- Toxicology specimen -> Toxicology Analyzer -> toxicology/source-organ result.
- Trace specimen -> Trace Evidence Analyzer -> trace report result.

The CaseEvidenceCollectionTargets prefab contains the external collection targets that are not part of an organ prefab.
The GlassHalfEmptyLabWorkstation prefab contains every lab analyzer and can be positioned in LabRoom.
