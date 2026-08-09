using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NSC.UI.Popup
{
    [Serializable]
    public class PopupStylePreset
    {
        public PopupKind Kind;
        public Color BackgroundColor = Color.white;
        public Color AccentColor = Color.black;
        public Color TitleColor = Color.black;
        public Color BodyColor = Color.black;
    }

    public class PopupView : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private Image _backgroundImage;
        [SerializeField] private Image _accentImage;
        [SerializeField] private Image _iconImage;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _bodyText;

        [Header("Styles")]
        [SerializeField] private PopupStylePreset[] _stylePresets;

        public IEnumerator Play(PopupRequest request, float animationDuration, Vector2 hiddenOffset, AnimationCurve curve)
        {
            ApplyRequest(request);
            gameObject.SetActive(true);

            if (_rectTransform != null)
            {
                Vector2 shownPosition = _rectTransform.anchoredPosition;
                Vector2 hiddenPosition = shownPosition + hiddenOffset;
                yield return Animate(hiddenPosition, shownPosition, 0f, 1f, animationDuration, curve);

                float duration = request != null ? request.Duration : 2.5f;
                if (duration > 0f)
                    yield return new WaitForSecondsRealtime(duration);

                yield return Animate(shownPosition, hiddenPosition, 1f, 0f, animationDuration, curve);
            }
            else if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
                float duration = request != null ? request.Duration : 2.5f;
                if (duration > 0f)
                    yield return new WaitForSecondsRealtime(duration);
                _canvasGroup.alpha = 0f;
            }

            gameObject.SetActive(false);
        }

        private void ApplyRequest(PopupRequest request)
        {
            PopupStylePreset style = FindStyle(request != null ? request.Kind : PopupKind.Neutral);

            if (_backgroundImage != null)
                _backgroundImage.color = style != null ? style.BackgroundColor : Color.white;

            if (_accentImage != null)
                _accentImage.color = style != null ? style.AccentColor : Color.black;

            if (_titleText != null)
            {
                _titleText.text = request != null ? request.Title ?? string.Empty : string.Empty;
                _titleText.color = style != null ? style.TitleColor : Color.black;
            }

            if (_bodyText != null)
            {
                _bodyText.text = request != null ? request.Body ?? string.Empty : string.Empty;
                _bodyText.color = style != null ? style.BodyColor : Color.black;
            }

            if (_iconImage != null)
            {
                bool hasIcon = request != null && request.Icon != null;
                _iconImage.gameObject.SetActive(hasIcon);
                _iconImage.sprite = hasIcon ? request.Icon : null;
                _iconImage.color = style != null ? style.AccentColor : Color.black;
            }
        }

        private PopupStylePreset FindStyle(PopupKind kind)
        {
            if (_stylePresets == null)
                return null;

            for (int i = 0; i < _stylePresets.Length; i++)
            {
                if (_stylePresets[i] != null && _stylePresets[i].Kind == kind)
                    return _stylePresets[i];
            }

            return null;
        }

        private IEnumerator Animate(
            Vector2 startPos,
            Vector2 endPos,
            float startAlpha,
            float endAlpha,
            float duration,
            AnimationCurve curve)
        {
            if (_rectTransform == null || _canvasGroup == null)
                yield break;

            float elapsed = 0f;
            duration = Mathf.Max(0.01f, duration);

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = curve != null ? curve.Evaluate(t) : t;

                _rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, eased);
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, eased);
                yield return null;
            }

            _rectTransform.anchoredPosition = endPos;
            _canvasGroup.alpha = endAlpha;
        }
    }
}
