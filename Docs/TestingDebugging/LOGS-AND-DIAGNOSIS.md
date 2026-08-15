# Diagnostic Logs, Failure Diagnosis, And Hazards

## Diagnostic Logs To Keep

- `[RoomManager] Room Registered`: confirms runtime room instance and ID.
- `[RoomManager] Room Unregistered`: confirms room cleanup.
- `[ToolManager] Equipped tool`: confirms selected tool and previous value.
- `[ToolManager] Unequipped`: confirms toggle-off path.
- `[PopupManager] Showing popup instance`: confirms parent, placement, requested position, and resolved position.
- `[DialogueSequenceClickTarget] Registered`: confirms runtime key registration, not a click.
- `[DialogueSequencePlayer] WaitForTargetClick started`: confirms direct refs, keys, resolved count, and all/any mode.
- `[DialogueSequencePlayer] Target clicked`: confirms click notification reached the sequencer.
- Investigation score logs: confirm category and signed delta.
- Report and quest warnings: confirm duplicate IDs or missing configuration.

## Common Failure Diagnosis

- `UIManager.Instance is null`: confirm the Manager object exists and its singleton was not destroyed by a duplicate/debug object.
- Room warning disappears but room still missing: restore manager dependency and inspect ID/prefab registration; never remove only the log.
- Tool button selects neighbor: inspect transparent rotated `RectTransform` overlap and hierarchy raycast order.
- Popup width resets: inspect TMP preferred width, `ContentSizeFitter`, parent layout group, and `LayoutElement` source column.
- Popup absent with normal tool logs only: verify `ToolManager` has item popup prefab assigned and code path calls item/tool popup for the relevant equip type.
- Cursor offset appears ineffective: inspect canvas scale/local units and resolved parent log.
- Subroom loads random content with organ entry: verify `SubroomInteractable.OpenedContentPrefab`, organ specific content, and no self-reference.
- Organ invisible but clickable: body hitbox was not registered for disable.
- Organ visible after inspection: body visual reference missing or zoom restore is restoring stale active state.
- Quest child overlap: verify TMP preferred height, `LayoutElement`, fixed intended width, and root vertical layout rebuild.
- Sequencer key registers but click does not advance: registration is not click notification; verify target receives `NotifyClicked` through UI pointer or interactable notification.
- Highlight works but click does not: verify collider/UI raycast and `DialogueSequenceClickTarget` is on the actual clicked object or parent/child notification path.

## Known Architectural Hazards

- One Manager GameObject holds many manager components; this is acceptable composition, but each script must retain one focused responsibility.
- Static one-shot behavior state must be reset intentionally for a new full session.
- Static dialogue click-target registry must unregister disabled/destroyed targets.
- Registry hit buffer supports only 10 colliders at one point; extreme overlap can omit candidates.
- Room and organ IDs are strings; typo drift can silently produce wrong pools or missing hub entries.
- Authored but unregistered `RoomData` is not automatically available.
- Hand-edited Unity YAML can corrupt prefab file IDs.
- Multi-instance Unity editing can overwrite saved scene/prefab values.
