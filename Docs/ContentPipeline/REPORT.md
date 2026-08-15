# Authoring: Report Auto-Fill

- Create `ReportAutoFillDefinitionSO` under the matching report/clue content directory.
- Assign a unique auto-fill ID.
- List every required clue ID.
- Add ordered main-report updates.
- Add organ update blocks with exact target organ definitions/IDs.
- Add the definition to `CaseReportSO.AutoFillDefinitions` on the report template.
- Do not drag auto-fill definitions into `ReportManager`; the manager resolves them from the runtime report template.
- Test all-but-one clue, final clue, one-time application, and duplicate clue collection.
