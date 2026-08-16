# Sign-Off And Evaluation

- Sign-off readiness requires non-empty cause, non-empty probable time, and manner other than `Null` or `Unknown`.
- The signature hotspot is hidden until readiness is true.
- Clicking signs once through `ReportManager.TrySignCase`.
- The signature image appears immediately.
- The report interaction group is locked.
- A full-screen fade group blocks raycasts during the transition.
- If no fade group is assigned, `ReportSignOffController` creates one at runtime.
- After the configured hold and fade, `EvaluationScene` loads.
- Sign-off permits every available interpretation; correctness is evaluated after signing, not used as a gate.
- `CaseSessionTimer` lives on the persistent `Manager` and locks the case duration when `ReportManager.OnCaseSigned` fires.
- Evaluation types title first, waits for the report-paper intro animation gate, then types rank, time, and body.
- Double-clicking within the skip window completes the current field.
- The main-menu button appears only after all fields finish.
- Evaluation reads the selected interpretation, runtime report, runtime score categories, and locked case duration directly from persistent managers.
- Body text includes the selected conclusion, its authored feedback, every score category, base score, conclusion bonus, final percentage, interpretation-required wounds, probable time, and report comment.
