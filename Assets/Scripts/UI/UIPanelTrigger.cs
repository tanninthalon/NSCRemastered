using System.Collections;
using NSC.UI.Dialogue;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NSC.UI
{
    public enum SlideAnimationType
    {
        None,
        FromLeft,
        FromRight,
        FromUp,
        FromDown
    }

    public enum TriggerAction
    {
        Toggle,
        OpenOnly,
        CloseOnly
    }

    /// <summary>
    /// Drop this onto any UI element with a Graphic (Image/Text) that has Raycast Target enabled.
    /// When clicked, it asks UIManager to show/hide the assigned panel prefab via raycast detection.
    /// Includes built-in sliding animation capabilities.
    /// </summary>
    public class UIPanelTrigger : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("The UI Panel prefab this trigger is responsible for.")]
        [SerializeField] private GameObject _panelPrefab;

        [Tooltip("What this trigger should do when clicked.")]
        [SerializeField] private TriggerAction _action = TriggerAction.Toggle;

        [Tooltip("Close all other visible panels before opening this one (only applies to Open/Toggle).")]
        [SerializeField] private bool _closeOthersOnOpen = false;

        [Header("Animation")]
        [SerializeField] private SlideAnimationType _slideAnimation = SlideAnimationType.None;
        [SerializeField] private float _slideDuration = 0.3f;
        [SerializeField] private AnimationCurve _slideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Additional Actions")]
        [Tooltip("Objects in this list will be disabled when this panel opens, and re-enabled when this panel closes.")]
        [SerializeField] private System.Collections.Generic.List<GameObject> _objectsToToggle = new System.Collections.Generic.List<GameObject>();

        /// <summary>Exposes the panel prefab associated with this trigger.</summary>
        public GameObject PanelPrefab => _panelPrefab;

        private System.Collections.Generic.Dictionary<GameObject, bool> _previousActiveStates = new System.Collections.Generic.Dictionary<GameObject, bool>();


        public void OnPointerClick(PointerEventData eventData)
        {
            // Only trigger on left-click
            if (eventData.button != PointerEventData.InputButton.Left) return;

            DialogueSequenceClickTarget.NotifyTargets(gameObject);

            if (_panelPrefab == null)
            {
                Debug.LogWarning($"[UIPanelTrigger] No panel prefab assigned on '{gameObject.name}'.");
                return;
            }

            if (UIManager.Instance == null)
            {
                Debug.LogWarning("[UIPanelTrigger] UIManager.Instance is null.");
                return;
            }

            bool isOpen = UIManager.Instance.IsPanelOpen(_panelPrefab);

            if (_action == TriggerAction.CloseOnly)
            {
                if (isOpen) TriggerClose();
                return;
            }

            if (_action == TriggerAction.OpenOnly)
            {
                if (!isOpen) TriggerOpen();
                return;
            }

            if (_action == TriggerAction.Toggle)
            {
                if (isOpen) TriggerClose();
                else TriggerOpen();
            }
        }

        private void TriggerOpen()
        {
            GameObject panelInstance = UIManager.Instance.ShowPanel(_panelPrefab, _closeOthersOnOpen, this);
            
            // Record states and disable toggle objects when opening
            _previousActiveStates.Clear();
            foreach (var obj in _objectsToToggle)
            {
                if (obj != null) 
                {
                    _previousActiveStates[obj] = obj.activeSelf;
                    obj.SetActive(false);
                }
            }

            // Ensure we re-enable them when the UIManager says the panel is closed,
            // regardless of WHO closed it (e.g., a button inside the prefab).
            UIManager.Instance.OnPanelClosed -= HandlePanelClosed;
            UIManager.Instance.OnPanelClosed += HandlePanelClosed;

            if (panelInstance != null && _slideAnimation != SlideAnimationType.None)
            {
                StartPanelRoutine(panelInstance, SlideInRoutine(panelInstance));
            }
        }

        private void HandlePanelClosed(GameObject closedPanel)
        {
            if (closedPanel == _panelPrefab || closedPanel == UIManager.Instance.GetInstance(_panelPrefab))
            {
                UIManager.Instance.OnPanelClosed -= HandlePanelClosed;

                // Revert toggle objects to their state before opening
                foreach (var obj in _objectsToToggle)
                {
                    if (obj != null && _previousActiveStates.TryGetValue(obj, out bool wasActive))
                    {
                        obj.SetActive(wasActive);
                    }
                }
                _previousActiveStates.Clear();
            }
        }

        /// <summary>
        /// Closes the panel using the configured slide out animations.
        /// </summary>
        public void TriggerClose()
        {
            if (UIManager.Instance == null)
                return;

            GameObject panelInstance = UIManager.Instance.GetInstance(_panelPrefab);
            if (panelInstance == null) return;

            if (_slideAnimation != SlideAnimationType.None)
            {
                StartPanelRoutine(panelInstance, SlideOutAndCloseRoutine(panelInstance));
            }
            else
            {
                UIManager.Instance.ClosePanel(_panelPrefab);
            }
        }

        private void StartPanelRoutine(GameObject panel, IEnumerator routine)
        {
            if (panel == null) return;
            var worker = panel.GetComponent<UITransitionWorker>();
            if (worker == null) worker = panel.AddComponent<UITransitionWorker>();
            
            if (worker.ActiveRoutine != null) worker.StopCoroutine(worker.ActiveRoutine);
            worker.ActiveRoutine = worker.StartCoroutine(routine);
        }

        private Vector2 _defaultShownPos;
        private bool _hasDefaultPos = false;

        private Vector2 GetShownPosition(RectTransform panelRect)
        {
            if (!_hasDefaultPos)
            {
                if (_panelPrefab != null && !_panelPrefab.scene.IsValid())
                {
                    _defaultShownPos = _panelPrefab.GetComponent<RectTransform>().anchoredPosition;
                }
                else
                {
                    _defaultShownPos = panelRect.anchoredPosition;
                }
                _hasDefaultPos = true;
            }
            return _defaultShownPos;
        }

        private IEnumerator SlideInRoutine(GameObject panelInstance)
        {
            RectTransform rect = panelInstance.GetComponent<RectTransform>();
            if (rect == null) yield break;

            Vector2 targetPos = GetShownPosition(rect);
            Vector2 startPos = CalculateHiddenPosition(targetPos, rect.rect.size);

            float elapsed = 0f;
            while (elapsed < _slideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = _slideCurve.Evaluate(Mathf.Clamp01(elapsed / _slideDuration));
                rect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }
            rect.anchoredPosition = targetPos;
        }

        private IEnumerator SlideOutAndCloseRoutine(GameObject panelInstance)
        {
            RectTransform rect = panelInstance.GetComponent<RectTransform>();
            if (rect == null)
            {
                UIManager.Instance.ClosePanel(_panelPrefab);
                yield break;
            }

            Vector2 startPos = rect.anchoredPosition;
            Vector2 targetPos = CalculateHiddenPosition(GetShownPosition(rect), rect.rect.size);

            float elapsed = 0f;
            while (elapsed < _slideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = _slideCurve.Evaluate(Mathf.Clamp01(elapsed / _slideDuration));
                rect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }
            
            rect.anchoredPosition = targetPos;
            UIManager.Instance.ClosePanel(_panelPrefab);
        }

        private Vector2 CalculateHiddenPosition(Vector2 shownPosition, Vector2 size)
        {
            Vector2 hiddenPos = shownPosition;
            switch (_slideAnimation)
            {
                case SlideAnimationType.FromLeft:  hiddenPos.x -= size.x; break;
                case SlideAnimationType.FromRight: hiddenPos.x += size.x; break;
                case SlideAnimationType.FromUp:    hiddenPos.y += size.y; break;
                case SlideAnimationType.FromDown:  hiddenPos.y -= size.y; break;
            }
            return hiddenPos;
        }
    }

    /// <summary>
    /// A small worker component attached dynamically to UI panels to run their transition coroutines.
    /// This ensures coroutines are not stopped if the trigger button itself is disabled.
    /// </summary>
    public class UITransitionWorker : MonoBehaviour
    {
        public Coroutine ActiveRoutine;
    }
}
