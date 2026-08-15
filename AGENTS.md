# AGENTS.md

Guidance for AI agents working in this repository. Unity **6000.4.4f1**, C#, 2D forensic-investigation adventure game ("NSC Remastered").

## Architecture Overview

Single bootstrap scene (`Assets/Scenes/MainScene.unity`) hosts one `GameObject` named **"Manager"** carrying every persistent singleton manager (`DontDestroyOnLoad`). Two other scenes: `MainMenu.unity` and `EvaluationScene.unity` (loaded via `SceneManager.LoadScene` at case sign-off).

**Core pattern: decoupled event-driven singletons.** Every manager exposes `public static X Instance { get; private set; }`, guards against duplicates in `Awake()`, and communicates via C# `event Action<...>` — never poll, never reach across systems with hard references beyond calling public API. New systems should follow this exact singleton + event pattern.

**Rooms are prefabs, not scenes.** `RoomManager` instantiates/pools room prefabs at runtime (keyed by `RoomId` string) rather than loading Unity scenes. Sub-rooms (drawers, organ close-ups, etc.) push onto a history stack and are also pooled.

**Interactables auto-register.** Any clickable object gets an `Interactable` component (`RequireComponent(Collider2D)`); it self-registers with the static `InteractableRegistry` on `OnEnable`/`OnDisable`. `ClickInputHandler` raycasts against the registry every click — no manual wiring, no `FindObjectsOfType`.

**Tools/items are mutually exclusive equip slots.** `ToolManager` holds either one `ToolType` enum value OR one `ItemSO`, never both. Equipping one clears the other. `ToolInteractable` matches held tool/item against a list of `ToolBehaviorEntry` (flags enum `BehaviorType`) to decide what happens on click.

## Directory Structure

Full layout and namespaces live in [Docs/Architecture/PROJECT-STRUCTURE.md](Docs/Architecture/PROJECT-STRUCTURE.md). Brief sketch: `Assets/Scripts/` mirrors namespaces (`NSC.Core`, `NSC.Room`, `NSC.Interaction`, `NSC.Input`, `NSC.Camera`, `NSC.Tools`, `NSC.Inventory`, `NSC.Quest`, `NSC.Investigation`, `NSC.OrganInvestigation`, `NSC.UI.*`); `Assets/RoomData/ Items/ Quests/ CluesData/ Organs/ Interpretation/ ReportData/` hold ScriptableObject content; `Assets/Rooms/` holds room prefabs; `Assets/UIPrefab/` holds UI prefabs; `Assets/_Recovery/` is not canonical.

## Key Invariants

- **One manager per type, ever.** Duplicate `Awake()` always does `if (Instance != null && Instance != this) { Destroy(gameObject); return; }`. Never bypass this.
- **State changes only through `GameStateManager.SetNavigationState/SetInteractionState`.** Never mutate state directly; the setter is a no-op if unchanged and fires the change event — this is what everything else listens to.
- **Interactables must have a `Collider2D`** and get resolved by raycast hit priority (sorting layer → sorting order → depth → hierarchy depth → subclass depth). Don't rely on click order/hierarchy order elsewhere.
- **`RoomController.RoomId` matches `RoomData.RoomId` string exactly** — this string is the pooling key. Typos silently create duplicate/broken pool entries.
- **Report data flows one way: Clue → `ReportManager.CollectClue()` → field update.** `ClueID` must be unique or it's silently ignored on re-collection (idempotent by design, not a bug).
- **Interpretation (cause-of-death) is an overlay, not a merge.** `ReportManager` snapshots pre-overlay field values before applying an `InterpretationDefinitionSO` and restores them if the interpretation changes — don't hand-edit `CurrentReport` fields that an interpretation also controls, or the restore logic will clobber it.
- **`CurrentReport` and all `OrganReportSO` instances are runtime-only clones** (`Instantiate`'d from template SOs in `Awake`). Never edit the source `.asset` files at runtime; they're clean templates for the next playthrough.
- **Popups/panels are pooled per-prefab, not per-call.** `PopupManager`/`UIManager` key their pools by the prefab reference — instantiating your own copy of a popup prefab elsewhere breaks `ClosePlacement`/`IsPanelOpen` tracking.
- **Dialogue markup is a mini-language**, not literal text: `#(0.3)` pause, `$` clear, `%` newline, `*` close, `@`/`!`/`>` switch letter/word/instant mode, `^(0.02)` set speed, `\` escapes. Preserve this syntax when writing/editing `DialogueText`/dialogue sequence steps in the Inspector or via code.
- **Tool/item equip is exclusive**: `ToolType.CustomItem` is a sentinel meaning "an `ItemSO` is equipped" — never assign it directly; use `EquipItem`/`ToggleItem`.

## Conventions

- Singleton MonoBehaviours: `Instance` property, guard-and-destroy duplicate in `Awake`, `DontDestroyOnLoad` if it must survive scene loads.
- Public API is verb-first (`EquipTool`, `LoadRoom`, `CollectClue`, `TrySignCase`); boolean queries are `Is/Has/Can` (`IsHolding`, `HasItem`, `CanConfirmInterpretation`).
- Prefer `TryX(...)`/`bool` return over exceptions for expected-failure paths (missing prefab, duplicate ID, requirements not met) — log a `Debug.LogWarning`/`LogError` and return `false`/`null`, don't throw.
- ScriptableObject content = `[CreateAssetMenu(..., menuName = "NSC/...")]` under a matching submenu; keep `menuName` grouped by feature (`NSC/Room Data`, `NSC/Report/...`, `NSC/Inventory/Item`).
- Flags enums (`BehaviorType`) for multi-select Inspector behavior toggles; plain enums for exclusive state.
- New room/organ/tool content: add the ScriptableObject asset first, then wire the prefab's `Interactable`/`SubroomInteractable`/`ToolInteractable` component to reference it — don't hardcode IDs as magic strings in new code where an SO reference is possible (legacy string-ID fallbacks exist for backward compat only, e.g. `SubroomPrefabId`, `RequiredItemID`).
- UI panels needing slide-in/out reuse `UIPanelTrigger`'s animation system or `GameUIController`'s tray pattern rather than writing a new coroutine-based slider.

## Working in This Repo

- No test suite or CI — verify changes by opening the project in Unity Editor and checking the Console for the extensive existing `Debug.Log`/`LogWarning` trail most systems already emit.
- Git history is minimal; write clear, scoped commits.
- Don't touch `Library/`, `Temp/`, `Logs/`, `UserSettings/` (Unity-generated, gitignored) or treat `Assets/_Recovery/` as real content.
- When adding a new persistent manager, add it to the "Manager" GameObject in `MainScene.unity` and follow the existing singleton pattern exactly — agents should not introduce a second bootstrapping mechanism (e.g. a separate `GameObject.Find`/service locator).
- This file should stay short. If a subsystem needs deep explanation, put it in a comment header on the relevant script, not here.

## Documentation Maintenance

- Start project discovery at [Docs/INDEX.md](Docs/INDEX.md), select the smallest relevant document set, and do not preload the whole documentation tree.
- Keep detailed knowledge in clearly named topic documents; `Docs/INDEX.md` is the only documentation router.
- When behavior or setup changes, update the document that owns that knowledge. Update the history only for broad documentation baselines or major reorganizations.
- Keep intended behavior, implemented behavior, authored-but-unwired content, and known gaps explicitly separated.
- When documentation and runtime sources disagree, verify the code and serialized assets, then update the documentation rather than preserving stale text.

## Quick Routes

- Architecture rules and invariants: `Docs/Architecture/ARCHITECTURE-SPINE.md`
- State ownership and lifecycles: `Docs/Architecture/OWNERSHIP.md`, `Docs/Architecture/LIFECYCLES.md`
- System behavior: one file per system under `Docs/Systems/`
- Flows and class diagrams: `Docs/Diagrams/`
- Current case authored content: `Docs/CaseContent/`
- Add new content: `Docs/ContentPipeline/INDEX.md`
- Editor wiring and prefab guides: `Docs/EditorSetup/`
- Player flow: `Docs/GameplayTutorial/`
- Outcomes, scoring, and ranks: `Docs/Outcomes/`
- Test matrices and diagnosis: `Docs/TestingDebugging/`
