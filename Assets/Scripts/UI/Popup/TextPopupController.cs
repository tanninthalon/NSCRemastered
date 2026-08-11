using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NSC.UI.Popup
{
    public class TextPopupController : PopupBase
    {
        private enum TextPopupAnimationMode
        {
            MoveScaleFade = 0,
            FadeOnly = 1
        }

        [Header("UI")]
        [SerializeField] private RectTransform _animatedRoot;
        [SerializeField] private TextMeshProUGUI _bodyText;

        [Header("Animation")]
        [SerializeField] private TextPopupAnimationMode _animationMode = TextPopupAnimationMode.MoveScaleFade;
        [SerializeField] private float _showDuration = 0.16f;
        [SerializeField] private float _hideDuration = 0.16f;
        [SerializeField] private float _defaultHoldDuration = 1.8f;
        [SerializeField] private Vector2 _hiddenOffset = new Vector2(0f, -18f);
        [SerializeField] private float _hiddenScale = 0.94f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Coroutine _routine;
        private Vector2 _shownPosition;
        private bool _hasShownPosition;
        private float _holdDuration;
        private Vector3 _shownScale;
        private bool _hasShownScale;

        private bool _isDataPopup;
        private Action _onConfirm;
        private InputAction _pointerPressAction;
        private int _shownFrameCount = -1;

        /// <summary>
        /// Shows persistent measured data that stays on screen until the player clicks it
        /// (commits) or clicks anywhere else (dismisses without committing).
        /// </summary>
        public void ConfigureAsMeasuredData(string body, Action onConfirm)
        {
            _isDataPopup = true;
            _onConfirm = onConfirm;

            if (_bodyText != null)
                _bodyText.text = body ?? string.Empty;

            if (IsVisible)
                RestartAnimation();
        }

        public void Configure(string body, float duration = -1f, bool restartIfVisible = true)
        {
            if (_bodyText != null)
                _bodyText.text = body ?? string.Empty;

            _holdDuration = duration >= 0f ? duration : _defaultHoldDuration;

            if (IsVisible && restartIfVisible)
                RestartAnimation();
        }

        protected override void Awake()
        {
            base.Awake();
            _pointerPressAction = new InputAction(type: InputActionType.Button, binding: "<Pointer>/press");
        }

        private void OnEnable()
        {
            _pointerPressAction?.Enable();
        }

        private void OnDisable()
        {
            _pointerPressAction?.Disable();
        }

        private void OnDestroy()
        {
            if (_pointerPressAction != null)
            {
                _pointerPressAction.Dispose();
                _pointerPressAction = null;
            }
        }

        private void Update()
        {
            if (!_isDataPopup || _pointerPressAction == null)
                return;

            if (Time.frameCount == _shownFrameCount)
                return;

            if (!_pointerPressAction.WasPerformedThisFrame())
                return;

            if (IsPointerOverDataPopup())
                ConfirmData();
            else
                DismissData();
        }

        private void ConfirmData()
        {
            _isDataPopup = false;
            Action confirm = _onConfirm;
            _onConfirm = null;

            RequestClose();
            confirm?.Invoke();
        }

        private void DismissData()
        {
            _isDataPopup = false;
            _onConfirm = null;

            RequestClose();
        }

        private bool IsPointerOverDataPopup()
        {
            if (_animatedRoot == null)
                return false;

            if (Pointer.current == null)
                return false;

            Vector2 screenPosition = Pointer.current.position.ReadValue();

            Canvas canvas = GetComponentInParent<Canvas>();
            UnityEngine.Camera eventCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            return RectTransformUtility.RectangleContainsScreenPoint(_animatedRoot, screenPosition, eventCamera);
        }

        protected override void OnPopupShown()
        {
            if (_animatedRoot == null)
                _animatedRoot = transform as RectTransform;

            _shownFrameCount = Time.frameCount;
            if (_animatedRoot != null && !_hasShownPosition)
            {
                _shownPosition = _animatedRoot.anchoredPosition;
                _hasShownPosition = true;
            }

            if (_animatedRoot != null && !_hasShownScale)
            {
                _shownScale = _animatedRoot.localScale;
                _hasShownScale = true;
            }

            RestartAnimation();
        }

        protected override void OnPopupHideRequested(bool immediate)
        {
            if (_routine != null)
                StopCoroutine(_routine);

            if (immediate)
            {
                CompleteHide();
                return;
            }

            _routine = StartCoroutine(HideRoutine());
        }

        protected override void OnPopupHidden()
        {
            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }

            _isDataPopup = false;
            _onConfirm = null;

            if (_animatedRoot != null && _hasShownPosition)
                _animatedRoot.anchoredPosition = _shownPosition;

            if (_animatedRoot != null && _hasShownScale)
                _animatedRoot.localScale = _shownScale;
        }

        private IEnumerator PlayRoutine()
        {
            Vector2 shownPosition = _shownPosition;
            Vector2 hiddenPosition = _animationMode == TextPopupAnimationMode.FadeOnly
                ? shownPosition
                : shownPosition + _hiddenOffset;
            Vector3 shownScale = _shownScale;
            Vector3 hiddenScale = _animationMode == TextPopupAnimationMode.FadeOnly
                ? shownScale
                : HiddenScale();

            yield return Animate(
                hiddenPosition,
                shownPosition,
                0f,
                1f,
                hiddenScale,
                shownScale,
                _showDuration);

            if (_isDataPopup)
                yield break;

            if (_holdDuration > 0f)
                yield return new WaitForSecondsRealtime(_holdDuration);

            RequestClose();
        }

        private IEnumerator HideRoutine()
        {
            Vector2 shownPosition = _animatedRoot != null ? _animatedRoot.anchoredPosition : _shownPosition;
            Vector2 hiddenPosition = _animationMode == TextPopupAnimationMode.FadeOnly
                ? shownPosition
                : _shownPosition + _hiddenOffset;
            Vector3 shownScale = _animatedRoot != null ? _animatedRoot.localScale : _shownScale;
            Vector3 hiddenScale = _animationMode == TextPopupAnimationMode.FadeOnly
                ? shownScale
                : HiddenScale();

            yield return Animate(
                shownPosition,
                hiddenPosition,
                CanvasGroup != null ? CanvasGroup.alpha : 1f,
                0f,
                shownScale,
                hiddenScale,
                _hideDuration);
            CompleteHide();
        }

        private void RestartAnimation()
        {
            if (_routine != null)
                StopCoroutine(_routine);

            _routine = StartCoroutine(PlayRoutine());
        }

        private Vector3 HiddenScale()
        {
            Vector3 baseScale = _hasShownScale ? _shownScale : Vector3.one;
            return baseScale * _hiddenScale;
        }

        private IEnumerator Animate(
            Vector2 startPos,
            Vector2 endPos,
            float startAlpha,
            float endAlpha,
            Vector3 startScale,
            Vector3 endScale,
            float duration)
        {
            if (_animatedRoot == null || CanvasGroup == null)
                yield break;

            float elapsed = 0f;
            duration = Mathf.Max(0.01f, duration);

            _animatedRoot.anchoredPosition = startPos;
            _animatedRoot.localScale = startScale;
            CanvasGroup.alpha = startAlpha;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = _curve != null ? _curve.Evaluate(t) : t;

                _animatedRoot.anchoredPosition = Vector2.Lerp(startPos, endPos, eased);
                _animatedRoot.localScale = Vector3.Lerp(startScale, endScale, eased);
                CanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, eased);
                yield return null;
            }

            _animatedRoot.anchoredPosition = endPos;
            _animatedRoot.localScale = endScale;
            CanvasGroup.alpha = endAlpha;
        }
    }
}
