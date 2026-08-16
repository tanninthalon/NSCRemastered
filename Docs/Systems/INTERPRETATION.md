# Interpretation

- `InterpretationDefinitionSO` defines required clue IDs and report updates.
- An interpretation appears only when its required clues are collected.
- Selecting an interpretation immediately changes its option text color and updates report fields.
- Selecting another interpretation restores the saved pre-overlay values, then applies the new overlay.
- Option rows use their TMP preferred height plus padding; the scroll-list layout controls each row height and immediately rebuilds after spawning options.
- This prevents spawned options from overlapping and ensures every visible row receives its own pointer click.
- The sticky note itself can be dragged; a short click selects; only the mouse wheel scrolls its list.
- `ConfirmInterpretation` exists as an API, but the current visible flow uses immediate selection and report preview rather than a separate confirm button.
- Never mutate interpretation-owned report fields outside `ReportManager` while an overlay is active.
