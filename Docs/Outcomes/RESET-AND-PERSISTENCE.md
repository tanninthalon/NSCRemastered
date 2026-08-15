# Reset And Persistence Outcomes

- Room reset recreates the active room from its source prefab.
- Room reset does not intentionally erase report, quest, inventory, score, or inspected-organ session state.
- Leaving play mode recreates a clean future session from ScriptableObject templates.
- Source `.asset` state must remain unchanged after a normal play session.
- Loading `EvaluationScene` retains persistent managers needed for evaluation.
- Returning to the menu may require an explicit full-session reset if a new game is started in the same process; verify this path when modifying scene persistence.
