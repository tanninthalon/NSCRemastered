# Sign-Off And Evaluation

- Sign-off readiness requires non-empty cause, non-empty probable time, and manner other than `Null` or `Unknown`.
- The signature hotspot is hidden until readiness is true.
- Clicking signs once through `ReportManager.TrySignCase`.
- The signature image appears immediately.
- The report interaction group is locked.
- A full-screen fade group blocks raycasts during the transition.
- If no fade group is assigned, `ReportSignOffController` creates one at runtime.
- After the configured hold and fade, `EvaluationScene` loads.
- Evaluation types title first, waits for the report-paper intro animation gate, then types rank, time, and body.
- Double-clicking within the skip window completes the current field.
- The main-menu button appears only after all fields finish.
- Body text lists only collected wounds required by the selected interpretation, followed by probable time and comment.
