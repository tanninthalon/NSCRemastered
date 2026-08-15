# Serialization Safety

- Close Unity before external bulk edits to scene, prefab, or `.asset` YAML.
- Let Unity regenerate `.meta` files for assets created through the Editor.
- Never duplicate arbitrary file IDs across hand-authored prefabs.
- Save prefab mode and scene before entering play mode.
- If Inspector fields close/revert while editing, check compile errors and prefab import errors before assuming runtime code changed the value.
- Ignore generated `Library`, `Temp`, `Logs`, and `UserSettings` content in version control and documentation.
