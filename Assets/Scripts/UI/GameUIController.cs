using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using NSC.Core;
using NSC.Interaction;
using NSC.Tools;
// Removed NSC.Inventory from here

namespace NSC.UI
{
    /// <summary>
    /// Reacts to state changes from GameStateManager to show/hide UI elements.
    /// Completely decoupled from scene structure and specific rooms.
    /// </summary>
    public class GameUIController : MonoBehaviour
    {
        [Header("UI Elements")]
        [Tooltip("Button to go to the next room. Visible in RoomView + Idle.")]
        [SerializeField] private Button _forwardButton;

        [Tooltip("Button to go to the previous room. Visible in RoomView + Idle.")]
        [SerializeField] private Button _backwardButton;
        
        [Tooltip("Button to exit inspection. Visible in InspectingObject state.")]
        [SerializeField] private Button _exitInspectButton;

        [Header("Custom Inspection UI")]
        [Tooltip("The parent transform where custom inspection UI panels will be instantiated.")]
        [SerializeField] private Transform _customUIParent;

        public enum SlideDirection
        {
            Left,
            Right,
            Top,
            Bottom
        }

        [Header("Tool Tray")]
        [Tooltip("The tray toggle button that opens the tray. Hides when tray is open.")]
        [SerializeField] private GameObject _trayToggleButton;

        [Tooltip("The RectTransform of the sliding tool tray panel. Position it at where it should appear on screen.")]
        [SerializeField] private RectTransform _trayPanel;

        [Tooltip("Full-screen transparent overlay that catches outside clicks when the tray is open.")]
        [SerializeField] private GameObject _outsideClickOverlay;

        [Tooltip("How long the slide animation takes in seconds.")]
        [SerializeField] private float _traySlideDuration = 0.3f;

        [Tooltip("Easing curve for the tray slide.")]
        [SerializeField] private AnimationCurve _traySlideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Header("Case File UI")]
        [Tooltip("The button that opens the case file. Hides when case file is open.")]
        [SerializeField] private GameObject _caseFileButton;

        [Tooltip("The RectTransform of the sliding case file panel. Position it where it should appear on screen.")]
        [SerializeField] private RectTransform _caseFilePanel;

        [Tooltip("How long the case file slide animation takes in seconds.")]
        [SerializeField] private float _caseFileSlideDuration = 0.3f;

        [Tooltip("Easing curve for the case file slide.")]
        [SerializeField] private AnimationCurve _caseFileSlideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("The direction the case file panel slides in from.")]
        [SerializeField] private SlideDirection _caseFileSlideDirection = SlideDirection.Bottom;


        // Tray state
        private float _trayShownY;
        private float _trayHiddenY;
        private bool _trayIsOpen = false;
        private Coroutine _traySlideCoroutine;

        // Case file state
        private Vector2 _caseFileShownPos;
        private Vector2 _caseFileHiddenPos;
        private bool _caseFileIsOpen = false;
        private Coroutine _caseFileSlideCoroutine;

        private Dictionary<GameObject, GameObject> _uiPool = new Dictionary<GameObject, GameObject>();
        private GameObject _activeCustomUIPanel;

        private void Start()
        {
            // Subscribe to state changes
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnNavigationStateChanged += HandleNavStateChanged;
                GameStateManager.Instance.OnInteractionStateChanged += HandleInteractionStateChanged;
                
                // Initialize UI based on current state
                UpdateUI(GameStateManager.Instance.NavigationState, GameStateManager.Instance.InteractionState);
            }
            else
            {
                Debug.LogWarning("[GameUIController] GameStateManager not found on Start.");
            }

            if (InspectionController.Instance != null)
            {
                InspectionController.Instance.OnInspectionTargetChanged += HandleInspectionTargetChanged;
            }

            if (ToolManager.Instance != null)
            {
                ToolManager.Instance.OnToolChanged += HandleToolChanged;
            }

            // Hook up button listeners
            if (_forwardButton != null)
            {
                _forwardButton.onClick.AddListener(OnForwardClicked);
            }

            if (_backwardButton != null)
            {
                _backwardButton.onClick.AddListener(OnBackwardClicked);
            }

            if (_exitInspectButton != null)
            {
                _exitInspectButton.onClick.AddListener(OnExitInspectClicked);
            }

            // Initialize tray
            if (_trayPanel != null)
            {
                _trayShownY = _trayPanel.anchoredPosition.y;
                _trayHiddenY = _trayShownY - _trayPanel.rect.height;
                SetTrayY(_trayHiddenY);
                _trayPanel.gameObject.SetActive(false);
            }

            // Initialize case file
            if (_caseFilePanel != null)
            {
                _caseFileShownPos = _caseFilePanel.anchoredPosition;
                _caseFileHiddenPos = CalculateHiddenPosition(_caseFilePanel, _caseFileShownPos, _caseFileSlideDirection);
                SetCaseFilePosition(_caseFileHiddenPos);
                _caseFilePanel.gameObject.SetActive(false);
            }

            if (_outsideClickOverlay != null) _outsideClickOverlay.SetActive(false);
            if (_trayToggleButton != null)    _trayToggleButton.SetActive(true);
            if (_caseFileButton != null)       _caseFileButton.SetActive(true);
        }

        private void OnDestroy()
        {
            if (GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnNavigationStateChanged -= HandleNavStateChanged;
                GameStateManager.Instance.OnInteractionStateChanged -= HandleInteractionStateChanged;
            }

            if (InspectionController.Instance != null)
            {
                InspectionController.Instance.OnInspectionTargetChanged -= HandleInspectionTargetChanged;
            }

            if (ToolManager.Instance != null)
            {
                ToolManager.Instance.OnToolChanged -= HandleToolChanged;
            }
        }

        private void HandleNavStateChanged(NavigationState oldState, NavigationState newState)
        {
            UpdateUI(newState, GameStateManager.Instance.InteractionState);
        }

        private void HandleInteractionStateChanged(InteractionState oldState, InteractionState newState)
        {
            UpdateUI(GameStateManager.Instance.NavigationState, newState);
        }

        private void HandleInspectionTargetChanged(ZoomInteractable target)
        {
            if (target != null && target.CustomUIPrefab != null)
            {
                ActivateCustomUIPanel(target);
            }
            else
            {
                DeactivateCustomUIPanel();
            }
        }

        private void RefreshUI()
        {
            try
            {
                NavigationState nav = GameStateManager.Instance != null ? GameStateManager.Instance.NavigationState : NavigationState.RoomView;
                InteractionState inter = GameStateManager.Instance != null ? GameStateManager.Instance.InteractionState : InteractionState.Idle;
                UpdateUI(nav, inter);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[GameUIController] Exception in RefreshUI: {e}");
            }
        }

        private void UpdateUI(NavigationState navState, InteractionState intState)
        {
            if (_caseFileIsOpen)
            {
                if (_forwardButton != null) _forwardButton.gameObject.SetActive(false);
                if (_backwardButton != null) _backwardButton.gameObject.SetActive(false);
                if (_exitInspectButton != null) _exitInspectButton.gameObject.SetActive(false);
                if (_trayToggleButton != null) _trayToggleButton.SetActive(false);
                if (_caseFileButton != null) _caseFileButton.SetActive(false);
                return;
            }

            // Navigation buttons are visible only in RoomView AND Idle
            bool canNavigate = (navState == NavigationState.RoomView && intState == InteractionState.Idle);
            if (_forwardButton != null) _forwardButton.gameObject.SetActive(canNavigate);
            if (_backwardButton != null) _backwardButton.gameObject.SetActive(canNavigate);

            // Exit button is visible when inspecting OR when in a subroom
            bool isInspecting = (intState == InteractionState.InspectingObject);
            bool isSubRoom = (navState == NavigationState.SubRoomView);
            
            if (_exitInspectButton != null) 
            {
                _exitInspectButton.gameObject.SetActive(isInspecting || isSubRoom);
            }

            // Tray toggle button and Case File button visibility
            if (_trayIsOpen)
            {
                if (_trayToggleButton != null) _trayToggleButton.SetActive(false);
                if (_caseFileButton != null) _caseFileButton.SetActive(false);
            }
            else
            {
                if (_trayToggleButton != null) _trayToggleButton.SetActive(true);
                if (_caseFileButton != null) _caseFileButton.SetActive(true);
            }

            // Handle Custom Inspection UI
            if (isInspecting)
            {
                var target = InspectionController.Instance?.CurrentTarget;
                if (target != null && target.CustomUIPrefab != null)
                {
                    ActivateCustomUIPanel(target);
                }
            }
            else
            {
                DeactivateCustomUIPanel();
            }
        }

        private void ActivateCustomUIPanel(ZoomInteractable target)
        {
            DeactivateCustomUIPanel(); // Ensure previous is closed just in case

            GameObject prefab = target.CustomUIPrefab;
            if (prefab == null) return;

            if (!_uiPool.TryGetValue(prefab, out GameObject panelInstance) || panelInstance == null)
            {
                // Instantiate new and add to pool
                Transform parent = _customUIParent != null ? _customUIParent : transform;
                panelInstance = Instantiate(prefab, parent);
                _uiPool[prefab] = panelInstance;
            }

            panelInstance.SetActive(true);
            _activeCustomUIPanel = panelInstance;

            // Initialize it
            var inspectPanel = panelInstance.GetComponent<InspectionUIPanel>();
            if (inspectPanel != null)
            {
                inspectPanel.Initialize(target);
            }
        }

        private void DeactivateCustomUIPanel()
        {
            if (_activeCustomUIPanel != null)
            {
                _activeCustomUIPanel.SetActive(false);
                _activeCustomUIPanel = null;
            }
        }

        // ── Button Callbacks ──────────────────────────────────────────────────

        private void OnForwardClicked()
        {
            Debug.Log($"[GameUIController] Forward button clicked. Button object: {(_forwardButton != null ? _forwardButton.gameObject.name : "null")}");

            NSC.Room.RoomManager.Instance?.LoadNextRoom();
        }

        private void OnBackwardClicked()
        {
            Debug.Log($"[GameUIController] Backward button clicked. Button object: {(_backwardButton != null ? _backwardButton.gameObject.name : "null")}");

            NSC.Room.RoomManager.Instance?.LoadPreviousRoom();
        }

        private void OnExitInspectClicked()
        {
            Debug.Log($"[GameUIController] Exit inspect button clicked. Button object: {(_exitInspectButton != null ? _exitInspectButton.gameObject.name : "null")}");

            bool hasInspectionTarget = InspectionController.Instance != null 
                && InspectionController.Instance.CurrentTarget != null;

            // If we are actually zoomed into something, exit that first
            if (hasInspectionTarget)
            {
                InspectionController.Instance.ExitInspection();
                return;
            }

            // Nothing is zoomed into — if we are in a subroom, exit the subroom
            if (GameStateManager.Instance.NavigationState == NavigationState.SubRoomView)
            {
                if (NSC.OrganInvestigation.OrganInvestigationManager.Instance != null
                    && NSC.OrganInvestigation.OrganInvestigationManager.Instance.TryHandleSubRoomExit())
                {
                    return;
                }

                NSC.Room.RoomManager.Instance?.ExitSubRoom();
            }
        }

        // ── Tool Tray ─────────────────────────────────────────────────────────

        private void HandleToolChanged(ToolType previous, ToolType next)
        {
            // Auto-close the tray when a tool is equipped
            if (next != ToolType.None && _trayIsOpen)
                CloseTray();
        }

        /// <summary>Opens the tray. Wire to the tray toggle button's OnClick().</summary>
        public void OpenTray()
        {
            Debug.Log($"[GameUIController] OpenTray called. _trayIsOpen: {_trayIsOpen}, _caseFileIsOpen: {_caseFileIsOpen}");

            if (_trayIsOpen) return;

            // Auto-close case file if it's open
            if (_caseFileIsOpen) CloseCaseFile();

            _trayIsOpen = true;
            RefreshUI();
            if (_trayPanel != null) _trayPanel.gameObject.SetActive(true);
            if (_outsideClickOverlay != null) _outsideClickOverlay.SetActive(true);
            SlideTrayTo(_trayShownY);
        }

        /// <summary>Closes the tray. Wire to the outside overlay's OnClick().</summary>
        public void CloseTray()
        {
            Debug.Log($"[GameUIController] CloseTray called. _trayIsOpen: {_trayIsOpen}");
            if (!_trayIsOpen) return;
            _trayIsOpen = false;
            RefreshUI();

            // Only deactivate the overlay if the case file is also closed
            if (!_caseFileIsOpen && _outsideClickOverlay != null)
            {
                _outsideClickOverlay.SetActive(false);
            }

            SlideTrayTo(_trayHiddenY);
        }

        private void SlideTrayTo(float targetY)
        {
            Debug.Log($"[GameUIController] SlideTrayTo called with targetY: {targetY}. _trayPanel: {(_trayPanel != null ? _trayPanel.name : "null")}");
            if (_traySlideCoroutine != null) StopCoroutine(_traySlideCoroutine);
            _traySlideCoroutine = StartCoroutine(TraySlideCoroutine(targetY));
        }

        private IEnumerator TraySlideCoroutine(float targetY)
        {
            if (_trayPanel == null)
            {
                Debug.LogError("[GameUIController] TraySlideCoroutine aborted: _trayPanel is null!");
                yield break;
            }
            float startY = _trayPanel.anchoredPosition.y;
            float elapsed = 0f;
            Debug.Log($"[GameUIController] TraySlideCoroutine started. startY: {startY}, targetY: {targetY}, duration: {_traySlideDuration}");

            while (elapsed < _traySlideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = _traySlideCurve.Evaluate(Mathf.Clamp01(elapsed / _traySlideDuration));
                SetTrayY(Mathf.Lerp(startY, targetY, t));
                yield return null;
            }

            SetTrayY(targetY);
            if (!_trayIsOpen)
            {
                _trayPanel.gameObject.SetActive(false);
            }
            Debug.Log($"[GameUIController] TraySlideCoroutine finished. Final Y: {_trayPanel.anchoredPosition.y}");
        }

        private void SetTrayY(float y)
        {
            if (_trayPanel == null) return;
            Vector2 pos = _trayPanel.anchoredPosition;
            pos.y = y;
            _trayPanel.anchoredPosition = pos;
        }

        // ── Case File ──────────────────────────────────────────────────────────

        /// <summary>Opens the case file. Wire to the case file button's OnClick().</summary>
        public void OpenCaseFile()
        {
            Debug.Log($"[GameUIController] OpenCaseFile called. _caseFileIsOpen: {_caseFileIsOpen}, _trayIsOpen: {_trayIsOpen}");

            if (_caseFileIsOpen) return;

            // Auto-close tool tray if it's open
            if (_trayIsOpen) CloseTray();

            _caseFileIsOpen = true;
            RefreshUI();
            if (_caseFilePanel != null) _caseFilePanel.gameObject.SetActive(true);
            if (_outsideClickOverlay != null) _outsideClickOverlay.SetActive(true);

            SlideCaseFileTo(_caseFileShownPos);
        }

        /// <summary>Closes the case file. Wire to the outside overlay's OnClick().</summary>
        public void CloseCaseFile()
        {
            Debug.Log($"[GameUIController] CloseCaseFile called. _caseFileIsOpen: {_caseFileIsOpen}");
            if (!_caseFileIsOpen) return;
            _caseFileIsOpen = false;
            RefreshUI();

            // Only deactivate the overlay if the tray is also closed
            if (!_trayIsOpen && _outsideClickOverlay != null)
            {
                _outsideClickOverlay.SetActive(false);
            }

            SlideCaseFileTo(_caseFileHiddenPos);
        }

        /// <summary>Closes any open overlay UI panels (tray, case file). Wire to the outside overlay's OnClick() as a fallback.</summary>
        public void CloseAllOverlays()
        {
            CloseTray();
            CloseCaseFile();
        }


        private void SlideCaseFileTo(Vector2 targetPos)
        {
            Debug.Log($"[GameUIController] SlideCaseFileTo called with targetPos: {targetPos}. _caseFilePanel: {(_caseFilePanel != null ? _caseFilePanel.name : "null")}");
            if (_caseFileSlideCoroutine != null) StopCoroutine(_caseFileSlideCoroutine);
            _caseFileSlideCoroutine = StartCoroutine(CaseFileSlideCoroutine(targetPos));
        }

        private IEnumerator CaseFileSlideCoroutine(Vector2 targetPos)
        {
            if (_caseFilePanel == null)
            {
                Debug.LogError("[GameUIController] CaseFileSlideCoroutine aborted: _caseFilePanel is null!");
                yield break;
            }

            Vector2 startPos = _caseFilePanel.anchoredPosition;
            float elapsed = 0f;
            Debug.Log($"[GameUIController] CaseFileSlideCoroutine started. startPos: {startPos}, targetPos: {targetPos}, duration: {_caseFileSlideDuration}");

            while (elapsed < _caseFileSlideDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = _caseFileSlideCurve.Evaluate(Mathf.Clamp01(elapsed / _caseFileSlideDuration));
                SetCaseFilePosition(Vector2.Lerp(startPos, targetPos, t));
                yield return null;
            }

            SetCaseFilePosition(targetPos);
            if (!_caseFileIsOpen)
            {
                _caseFilePanel.gameObject.SetActive(false);
            }
            Debug.Log($"[GameUIController] CaseFileSlideCoroutine finished. Final Pos: {_caseFilePanel.anchoredPosition}");
        }

        private void SetCaseFilePosition(Vector2 pos)
        {
            if (_caseFilePanel == null) return;
            _caseFilePanel.anchoredPosition = pos;
        }

        private Vector2 CalculateHiddenPosition(RectTransform panel, Vector2 shownPos, SlideDirection direction)
        {
            Vector2 hiddenPos = shownPos;
            switch (direction)
            {
                case SlideDirection.Left:
                    hiddenPos.x = shownPos.x - panel.rect.width;
                    break;
                case SlideDirection.Right:
                    hiddenPos.x = shownPos.x + panel.rect.width;
                    break;
                case SlideDirection.Top:
                    hiddenPos.y = shownPos.y + panel.rect.height;
                    break;
                case SlideDirection.Bottom:
                    hiddenPos.y = shownPos.y - panel.rect.height;
                    break;
            }
            return hiddenPos;
        }
    }
}
