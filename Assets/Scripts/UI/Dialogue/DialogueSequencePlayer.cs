using System;
using System.Collections;
using System.Collections.Generic;
using NSC.UI.Popup;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NSC.UI.Dialogue
{
    public enum DialogueSequenceStepType
    {
        Dialogue = 0,
        TextPopup = 1,
        ToggleObjects = 2,
        Wait = 3,
        SpawnPrefab = 4,
        WaitForTargetClick = 5,
    }

    [System.Serializable]
    public class DialogueSequenceStep
    {
        public DialogueSequenceStepType StepType = DialogueSequenceStepType.Dialogue;

        [Header("Dialogue / Text Popup")]
        [TextArea(2, 8)]
        public string Text;
        public PopupPlacement Placement = PopupPlacement.Center;
        public Vector2 AnchoredOffset = Vector2.zero;
        public bool UseExactPosition = false;
        public Vector2 ExactAnchoredPosition = Vector2.zero;
        public float TextPopupDuration = -1f;

        [Header("Procedure Guide")]
        public string ProcedureLabel = "CASE PROCEDURE";
        public string ProcedureTitle;
        [TextArea(2, 4)]
        public string ProcedureInstruction;
        public string ProcedureStatus;

        [Header("Toggle Objects")]
        public List<GameObject> ObjectsToEnable = new List<GameObject>();
        public List<GameObject> ObjectsToDisable = new List<GameObject>();

        [Header("Spawn Prefab")]
        public GameObject PrefabToSpawn;
        public Transform SpawnParentOverride;
        public bool DestroyPreviousSpawnOfSameStep = true;

        [Header("Wait For Target Click")]
        public List<GameObject> ClickTargets = new List<GameObject>();
        public List<string> ClickTargetKeys = new List<string>();
        public bool RequireAllClickTargets = true;
        public bool ResetTargetClickedStateBeforeWaiting = true;
        public bool ShowClickTargetHighlightsWhileWaiting = true;

        [Header("Wait")]
        public float WaitSeconds = 0.25f;
    }

    public class DialogueSequencePlayer : MonoBehaviour
    {
        [SerializeField] private bool _playOnStart = true;
        [SerializeField] private bool _playOnlyOnce = true;
        [Header("Presentation")]
        [SerializeField] private bool _useProcedureGuide = true;
        [SerializeField] [Min(0.5f)] private float _procedureAutoCloseSeconds = 3.5f;
        [SerializeField] private List<DialogueSequenceStep> _steps = new List<DialogueSequenceStep>();

        private Coroutine _playRoutine;
        private bool _hasPlayed;
        private readonly Dictionary<int, GameObject> _spawnedPrefabsByStep = new Dictionary<int, GameObject>();
        private DialogueBoxController _heldDialoguePopup;
        private ProcedureGuideController _procedureGuide;
        private int _preparedWaitStepIndex = -1;

        private void Start()
        {
            if (_playOnStart)
                Play();
        }

        public void Play()
        {
            if (_playOnlyOnce && _hasPlayed)
                return;

            if (_playRoutine != null)
                StopCoroutine(_playRoutine);

            _playRoutine = StartCoroutine(PlayRoutine());
        }

        public void Stop()
        {
            if (_playRoutine == null)
                return;

            StopCoroutine(_playRoutine);
            _playRoutine = null;
        }

        private IEnumerator PlayRoutine()
        {
            _hasPlayed = true;

            for (int i = 0; i < _steps.Count; i++)
            {
                DialogueSequenceStep step = _steps[i];
                if (step == null)
                    continue;

                yield return StartCoroutine(ExecuteStep(step, i));
            }

            _playRoutine = null;
        }

        private IEnumerator ExecuteStep(DialogueSequenceStep step, int stepIndex)
        {
            switch (step.StepType)
            {
                case DialogueSequenceStepType.Dialogue:
                    if (_useProcedureGuide)
                        yield return StartCoroutine(ShowProcedureStep(step, stepIndex));
                    else
                        yield return StartCoroutine(ShowDialogueStep(step, stepIndex));
                    break;

                case DialogueSequenceStepType.TextPopup:
                    yield return StartCoroutine(ShowTextPopupStep(step));
                    break;

                case DialogueSequenceStepType.ToggleObjects:
                    ApplyToggleStep(step);
                    break;

                case DialogueSequenceStepType.Wait:
                    if (step.WaitSeconds > 0f)
                        yield return new WaitForSeconds(step.WaitSeconds);
                    break;

                case DialogueSequenceStepType.SpawnPrefab:
                    SpawnPrefabStep(step, stepIndex);
                    break;

                case DialogueSequenceStepType.WaitForTargetClick:
                    yield return StartCoroutine(WaitForTargetClickStep(step, stepIndex));
                    break;
            }
        }

        private IEnumerator ShowDialogueStep(DialogueSequenceStep step, int stepIndex)
        {
            if (PopupManager.Instance == null)
            {
                Debug.LogWarning($"[DialogueSequencePlayer] No PopupManager exists for '{gameObject.name}'.");
                yield break;
            }

            bool keepVisibleForNextWait = ShouldKeepDialogueVisibleForNextWait(stepIndex);

            DialogueBoxController popup = step.UseExactPosition
                ? PopupManager.Instance.ShowDialogueAt(step.Text, step.ExactAnchoredPosition)
                : PopupManager.Instance.ShowDialogue(step.Text, step.Placement, step.AnchoredOffset);

            if (popup == null)
                yield break;

            popup.SetCloseWhenPlaybackCompletes(!keepVisibleForNextWait);

            if (!keepVisibleForNextWait)
            {
                yield return StartCoroutine(WaitForPopupToHide(popup));
                yield break;
            }

            _heldDialoguePopup = popup;
            yield return StartCoroutine(WaitForDialoguePlaybackToComplete(popup));
        }

        private IEnumerator ShowProcedureStep(DialogueSequenceStep step, int stepIndex)
        {
            if (!EnsureProcedureGuide())
            {
                Debug.LogWarning($"[DialogueSequencePlayer] No active canvas exists for procedure guide on '{gameObject.name}'.");
                yield break;
            }

            bool keepVisibleForNextWait = ShouldKeepDialogueVisibleForNextWait(stepIndex);
            string instruction = string.IsNullOrWhiteSpace(step.ProcedureInstruction)
                ? GetPlainDialogueText(step.Text)
                : step.ProcedureInstruction;

            _procedureGuide.Show(
                step.ProcedureLabel,
                step.ProcedureTitle,
                instruction,
                step.ProcedureStatus);

            if (keepVisibleForNextWait)
                PrepareNextWaitStep(stepIndex + 1);

            yield return new WaitForSecondsRealtime(0.2f);

            if (keepVisibleForNextWait)
                yield break;

            yield return new WaitForSecondsRealtime(Mathf.Max(0.5f, _procedureAutoCloseSeconds));
            _procedureGuide.Hide();
            yield return new WaitForSecondsRealtime(0.18f);
        }

        private IEnumerator ShowTextPopupStep(DialogueSequenceStep step)
        {
            if (PopupManager.Instance == null)
            {
                Debug.LogWarning($"[DialogueSequencePlayer] No PopupManager exists for '{gameObject.name}'.");
                yield break;
            }

            TextPopupController popup = step.UseExactPosition
                ? PopupManager.Instance.ShowTextPopupAt(step.Text, step.ExactAnchoredPosition, duration: step.TextPopupDuration)
                : PopupManager.Instance.ShowTextPopup(step.Text, step.Placement, step.AnchoredOffset, duration: step.TextPopupDuration);

            yield return StartCoroutine(WaitForPopupToHide(popup));
        }

        private void ApplyToggleStep(DialogueSequenceStep step)
        {
            for (int i = 0; i < step.ObjectsToEnable.Count; i++)
            {
                GameObject target = step.ObjectsToEnable[i];
                if (target != null)
                    target.SetActive(true);
            }

            for (int i = 0; i < step.ObjectsToDisable.Count; i++)
            {
                GameObject target = step.ObjectsToDisable[i];
                if (target != null)
                    target.SetActive(false);
            }
        }

        private void SpawnPrefabStep(DialogueSequenceStep step, int stepIndex)
        {
            if (step.PrefabToSpawn == null)
                return;

            if (step.DestroyPreviousSpawnOfSameStep
                && _spawnedPrefabsByStep.TryGetValue(stepIndex, out GameObject previousSpawn)
                && previousSpawn != null)
            {
                Destroy(previousSpawn);
            }

            Transform parent = ResolveSpawnParent(step);
            GameObject instance = Instantiate(step.PrefabToSpawn);

            if (parent != null)
                instance.transform.SetParent(parent, false);

            if (instance.transform is RectTransform rectTransform)
            {
                rectTransform.anchoredPosition = ResolveAnchoredPosition(step, parent);
            }
            else
            {
                instance.transform.localPosition = new Vector3(
                    step.UseExactPosition ? step.ExactAnchoredPosition.x : step.AnchoredOffset.x,
                    step.UseExactPosition ? step.ExactAnchoredPosition.y : step.AnchoredOffset.y,
                    0f);
            }

            _spawnedPrefabsByStep[stepIndex] = instance;
        }

        private IEnumerator WaitForTargetClickStep(DialogueSequenceStep step, int stepIndex)
        {
            List<DialogueSequenceClickTarget> targets = ResolveClickTargets(step);
            Debug.Log($"[DialogueSequencePlayer] WaitForTargetClick started on '{gameObject.name}'. Resolved targets: {targets.Count}. Direct refs: {step.ClickTargets.Count}. Keys: {step.ClickTargetKeys.Count}. RequireAll: {step.RequireAllClickTargets}");
            if (targets.Count == 0)
            {
                Debug.LogWarning($"[DialogueSequencePlayer] WaitForTargetClick on '{gameObject.name}' resolved zero targets.");
                yield break;
            }

            bool wasPreparedBeforeWait = _preparedWaitStepIndex == stepIndex;
            if (step.ResetTargetClickedStateBeforeWaiting && !wasPreparedBeforeWait)
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    Debug.Log($"[DialogueSequencePlayer] Reset clicked state for target '{targets[i].gameObject.name}' key '{targets[i].TargetKey}'.");
                    targets[i].ResetClickedState();
                }
            }

            if (step.ShowClickTargetHighlightsWhileWaiting && !wasPreparedBeforeWait)
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    Debug.Log($"[DialogueSequencePlayer] Showing highlight for target '{targets[i].gameObject.name}' key '{targets[i].TargetKey}'.");
                    targets[i].ShowHighlight();
                }
            }

            _preparedWaitStepIndex = -1;

            if (step.RequireAllClickTargets)
            {
                for (int i = 0; i < targets.Count; i++)
                {
                    DialogueSequenceClickTarget target = targets[i];
                    bool wasClicked = target.WasClickedThisSession;

                    void HandleClicked(DialogueSequenceClickTarget _)
                    {
                        Debug.Log($"[DialogueSequencePlayer] Target clicked for sequence '{gameObject.name}': '{target.gameObject.name}' key '{target.TargetKey}'.");
                        wasClicked = true;
                    }

                    target.Clicked += HandleClicked;

                    while (!wasClicked)
                        yield return null;

                    target.Clicked -= HandleClicked;
                    target.HideHighlight();
                }

                CloseHeldDialoguePopupIfAny();
                CloseProcedureGuideIfAny();
                yield break;
            }

            bool anyClicked = false;
            for (int i = 0; i < targets.Count; i++)
            {
                if (targets[i].WasClickedThisSession)
                {
                    anyClicked = true;
                    break;
                }
            }
            Action<DialogueSequenceClickTarget> handler = target =>
            {
                Debug.Log($"[DialogueSequencePlayer] Any-target click satisfied for sequence '{gameObject.name}': '{target.gameObject.name}' key '{target.TargetKey}'.");
                anyClicked = true;
            };

            for (int i = 0; i < targets.Count; i++)
                targets[i].Clicked += handler;

            while (!anyClicked)
                yield return null;

            for (int i = 0; i < targets.Count; i++)
            {
                targets[i].Clicked -= handler;
                targets[i].HideHighlight();
            }

            CloseHeldDialoguePopupIfAny();
            CloseProcedureGuideIfAny();
        }

        private void PrepareNextWaitStep(int waitStepIndex)
        {
            if (waitStepIndex < 0 || waitStepIndex >= _steps.Count)
                return;

            DialogueSequenceStep waitStep = _steps[waitStepIndex];
            if (waitStep == null || waitStep.StepType != DialogueSequenceStepType.WaitForTargetClick)
                return;

            List<DialogueSequenceClickTarget> targets = ResolveClickTargets(waitStep);
            if (targets.Count == 0)
                return;

            if (waitStep.ResetTargetClickedStateBeforeWaiting)
            {
                for (int i = 0; i < targets.Count; i++)
                    targets[i].ResetClickedState();
            }

            if (waitStep.ShowClickTargetHighlightsWhileWaiting)
            {
                for (int i = 0; i < targets.Count; i++)
                    targets[i].ShowHighlight();
            }

            _preparedWaitStepIndex = waitStepIndex;
        }

        private bool EnsureProcedureGuide()
        {
            if (_procedureGuide != null)
                return true;

            Canvas canvas = ProcedureGuideController.FindBestCanvas();
            _procedureGuide = ProcedureGuideController.Create(canvas);
            return _procedureGuide != null;
        }

        private static string GetPlainDialogueText(string formattedText)
        {
            List<DialogueFormatToken> tokens = DialogueFormatParser.Parse(formattedText ?? string.Empty);
            var text = new System.Text.StringBuilder();

            for (int i = 0; i < tokens.Count; i++)
            {
                DialogueFormatToken token = tokens[i];
                if (token.Type == DialogueFormatTokenType.Text)
                    text.Append(token.Text);
                else if (token.Type == DialogueFormatTokenType.NewLine || token.Type == DialogueFormatTokenType.Clear)
                    text.Append(' ');
            }

            return text.ToString().Trim();
        }

        private List<DialogueSequenceClickTarget> ResolveClickTargets(DialogueSequenceStep step)
        {
            var targets = new List<DialogueSequenceClickTarget>();

            for (int i = 0; i < step.ClickTargets.Count; i++)
            {
                GameObject targetObject = step.ClickTargets[i];
                if (targetObject == null)
                    continue;

                DialogueSequenceClickTarget clickTarget = targetObject.GetComponent<DialogueSequenceClickTarget>();
                if (clickTarget == null)
                {
                    Debug.LogWarning($"[DialogueSequencePlayer] Direct target '{targetObject.name}' had no DialogueSequenceClickTarget. Adding one at runtime.");
                    clickTarget = targetObject.AddComponent<DialogueSequenceClickTarget>();
                }

                targets.Add(clickTarget);
                Debug.Log($"[DialogueSequencePlayer] Added direct click target '{clickTarget.gameObject.name}' key '{clickTarget.TargetKey}'.");
            }

            for (int i = 0; i < step.ClickTargetKeys.Count; i++)
            {
                string targetKey = step.ClickTargetKeys[i];
                Debug.Log($"[DialogueSequencePlayer] Resolving click target key '{targetKey}' for sequence '{gameObject.name}'.");
                DialogueSequenceClickTarget.CollectTargetsForKey(targetKey, targets);
            }

            return targets;
        }

        private Transform ResolveSpawnParent(DialogueSequenceStep step)
        {
            if (step.SpawnParentOverride != null)
                return step.SpawnParentOverride;

            if (PopupManager.Instance != null)
                return PopupManager.Instance.GetPlacementParent(step.UseExactPosition ? PopupPlacement.Custom : step.Placement);

            return transform;
        }

        private Vector2 ResolveAnchoredPosition(DialogueSequenceStep step, Transform parent)
        {
            if (step.UseExactPosition)
                return step.ExactAnchoredPosition;

            if (PopupManager.Instance != null)
                return PopupManager.Instance.GetResolvedAnchoredPositionForPlacement(step.Placement, parent, step.AnchoredOffset);

            return step.AnchoredOffset;
        }

        private IEnumerator WaitForPopupToHide(PopupBase popup)
        {
            if (popup == null)
                yield break;

            bool isHidden = false;

            void HandleHidden(PopupBase _)
            {
                isHidden = true;
            }

            popup.Hidden += HandleHidden;

            while (!isHidden && popup != null)
                yield return null;

            if (popup != null)
                popup.Hidden -= HandleHidden;
        }

        private IEnumerator WaitForDialoguePlaybackToComplete(DialogueBoxController popup)
        {
            if (popup == null)
                yield break;

            bool playbackComplete = false;

            void HandlePlaybackCompleted(DialogueBoxController _)
            {
                playbackComplete = true;
            }

            popup.PlaybackCompleted += HandlePlaybackCompleted;

            while (!playbackComplete && popup != null)
                yield return null;

            if (popup != null)
                popup.PlaybackCompleted -= HandlePlaybackCompleted;
        }

        private void CloseHeldDialoguePopupIfAny()
        {
            if (_heldDialoguePopup == null)
                return;

            _heldDialoguePopup.SetCloseWhenPlaybackCompletes(true);
            _heldDialoguePopup.Manager?.ClosePopup(_heldDialoguePopup, false);
            _heldDialoguePopup = null;
        }

        private void CloseProcedureGuideIfAny()
        {
            if (_procedureGuide != null)
                _procedureGuide.Hide();
        }

        private void OnDisable()
        {
            CloseHeldDialoguePopupIfAny();
            if (_procedureGuide != null)
                _procedureGuide.Hide(true);
        }

        private bool ShouldKeepDialogueVisibleForNextWait(int stepIndex)
        {
            int nextIndex = stepIndex + 1;
            if (nextIndex < 0 || nextIndex >= _steps.Count)
                return false;

            DialogueSequenceStep nextStep = _steps[nextIndex];
            return nextStep != null && nextStep.StepType == DialogueSequenceStepType.WaitForTargetClick;
        }

        private void OnDrawGizmosSelected()
        {
            for (int i = 0; i < _steps.Count; i++)
            {
                DialogueSequenceStep step = _steps[i];
                if (step == null)
                    continue;

                switch (step.StepType)
                {
                    case DialogueSequenceStepType.Dialogue:
                        DrawPopupStepGizmo(step, new Color(0.95f, 0.35f, 1f, 1f), $"Dialogue {i + 1}");
                        break;

                    case DialogueSequenceStepType.TextPopup:
                        DrawPopupStepGizmo(step, new Color(0.45f, 0.75f, 1f, 1f), $"Text Popup {i + 1}");
                        break;

                    case DialogueSequenceStepType.SpawnPrefab:
                        DrawSpawnPrefabGizmo(step, i + 1);
                        break;

                    case DialogueSequenceStepType.WaitForTargetClick:
                        DrawWaitForTargetClickGizmos(step, i + 1);
                        break;
                }
            }
        }

        private void DrawPopupStepGizmo(DialogueSequenceStep step, Color color, string label)
        {
            PopupManager popupManager = PopupManager.Instance;
            if (popupManager == null)
                return;

            PopupPlacement placement = step.UseExactPosition
                ? PopupPlacement.Custom
                : step.Placement;

            if (placement == PopupPlacement.Cursor)
                return;

            Vector2 previewOffset = step.UseExactPosition
                ? step.ExactAnchoredPosition
                : step.AnchoredOffset;

            if (!popupManager.TryGetPreviewWorldPosition(placement, previewOffset, out Vector3 worldPosition))
                return;

            Gizmos.color = color;
            Gizmos.DrawLine(transform.position, worldPosition);
            Gizmos.DrawWireCube(worldPosition, Vector3.one * 0.14f);

#if UNITY_EDITOR
            Handles.color = color;
            Handles.Label(worldPosition + Vector3.up * 0.12f, label);
#endif
        }

        private void DrawSpawnPrefabGizmo(DialogueSequenceStep step, int stepIndex)
        {
            if (step.PrefabToSpawn == null)
                return;

            Transform parent = ResolveSpawnParent(step);
            Vector3 worldPosition = ResolveSpawnPreviewWorldPosition(step, parent);
            Color color = new Color(1f, 0.6f, 0.2f, 1f);

            Gizmos.color = color;
            Gizmos.DrawLine(transform.position, worldPosition);

            if (!TryDrawPrefabShapePreview(step.PrefabToSpawn, parent, worldPosition, color))
            {
                Gizmos.DrawWireCube(worldPosition, Vector3.one * 0.18f);
            }

#if UNITY_EDITOR
            Handles.color = color;
            Handles.Label(worldPosition + Vector3.up * 0.12f, $"Spawn Prefab {stepIndex}");
#endif
        }

        private Vector3 ResolveSpawnPreviewWorldPosition(DialogueSequenceStep step, Transform parent)
        {
            Vector2 anchoredPosition = ResolveAnchoredPosition(step, parent);

            RectTransform rectParent = parent as RectTransform;
            if (rectParent != null)
                return rectParent.TransformPoint(anchoredPosition);

            if (parent != null)
                return parent.TransformPoint(new Vector3(anchoredPosition.x, anchoredPosition.y, 0f));

            return transform.TransformPoint(new Vector3(anchoredPosition.x, anchoredPosition.y, 0f));
        }

        private bool TryDrawPrefabShapePreview(GameObject prefab, Transform parent, Vector3 worldPosition, Color color)
        {
            if (prefab == null)
                return false;

            if (TryDrawRectTransformPreview(prefab, parent, worldPosition, color))
                return true;

            if (TryDrawSpritePreview(prefab, worldPosition, color))
                return true;

            if (TryDrawRendererPreview(prefab, worldPosition, color))
                return true;

            if (TryDrawColliderPreview(prefab, worldPosition, color))
                return true;

            return false;
        }

        private bool TryDrawRectTransformPreview(GameObject prefab, Transform parent, Vector3 worldPosition, Color color)
        {
            RectTransform rectTransform = prefab.GetComponent<RectTransform>();
            if (rectTransform == null)
                rectTransform = prefab.GetComponentInChildren<RectTransform>(true);

            if (rectTransform == null)
                return false;

            Vector2 size = rectTransform.rect.size;
            if (size == Vector2.zero)
                size = rectTransform.sizeDelta;

            if (size == Vector2.zero)
                return false;

            Vector3 lossyScale = parent != null ? parent.lossyScale : Vector3.one;
            Vector3 worldSize = new Vector3(
                Mathf.Abs(size.x * lossyScale.x),
                Mathf.Abs(size.y * lossyScale.y),
                0.01f);

            Gizmos.color = color;
            Gizmos.DrawWireCube(worldPosition, worldSize);
            return true;
        }

        private bool TryDrawSpritePreview(GameObject prefab, Vector3 worldPosition, Color color)
        {
            SpriteRenderer spriteRenderer = prefab.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
                spriteRenderer = prefab.GetComponentInChildren<SpriteRenderer>(true);

            if (spriteRenderer == null || spriteRenderer.sprite == null)
                return false;

            Vector2 size = spriteRenderer.sprite.bounds.size;
            Vector3 scale = spriteRenderer.transform.lossyScale;
            Vector3 worldSize = new Vector3(
                Mathf.Abs(size.x * scale.x),
                Mathf.Abs(size.y * scale.y),
                0.01f);

            Gizmos.color = color;
            Gizmos.DrawWireCube(worldPosition, worldSize);
            return true;
        }

        private bool TryDrawRendererPreview(GameObject prefab, Vector3 worldPosition, Color color)
        {
            Renderer renderer = prefab.GetComponent<Renderer>();
            if (renderer == null)
                renderer = prefab.GetComponentInChildren<Renderer>(true);

            if (renderer == null)
                return false;

            Bounds bounds = renderer.bounds;
            Vector3 size = bounds.size;
            if (size == Vector3.zero)
                return false;

            Gizmos.color = color;
            Gizmos.DrawWireCube(worldPosition, new Vector3(size.x, size.y, Mathf.Max(size.z, 0.01f)));
            return true;
        }

        private bool TryDrawColliderPreview(GameObject prefab, Vector3 worldPosition, Color color)
        {
            Collider2D collider = prefab.GetComponent<Collider2D>();
            if (collider == null)
                collider = prefab.GetComponentInChildren<Collider2D>(true);

            if (collider == null)
                return false;

            Bounds bounds = collider.bounds;
            Vector3 size = bounds.size;
            if (size == Vector3.zero)
                return false;

            Gizmos.color = color;
            Gizmos.DrawWireCube(worldPosition, new Vector3(size.x, size.y, 0.01f));
            return true;
        }

        private void DrawWaitForTargetClickGizmos(DialogueSequenceStep step, int stepIndex)
        {
            Color color = new Color(0.25f, 1f, 0.85f, 1f);

            for (int i = 0; i < step.ClickTargets.Count; i++)
            {
                GameObject target = step.ClickTargets[i];
                if (target == null)
                    continue;

                Gizmos.color = color;
                Gizmos.DrawLine(transform.position, target.transform.position);
                Gizmos.DrawWireSphere(target.transform.position, 0.11f);

#if UNITY_EDITOR
                Handles.color = color;
                Handles.Label(target.transform.position + Vector3.up * (0.12f + (i * 0.08f)), $"Wait Click {stepIndex}");
#endif
            }

#if UNITY_EDITOR
            for (int i = 0; i < step.ClickTargetKeys.Count; i++)
            {
                string targetKey = step.ClickTargetKeys[i];
                if (string.IsNullOrWhiteSpace(targetKey))
                    continue;

                Handles.color = color;
                Handles.Label(transform.position + Vector3.up * (0.12f + ((step.ClickTargets.Count + i) * 0.08f)), $"Wait Key {stepIndex}: {targetKey}");
            }
#endif
        }
    }
}
