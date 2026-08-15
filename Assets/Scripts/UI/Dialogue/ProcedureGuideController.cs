using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NSC.UI.Dialogue
{
    /// <summary>
    /// Compact operating-room procedure HUD used by DialogueSequencer.
    /// The view is created at runtime so existing scenes do not need a new prefab.
    /// </summary>
    internal sealed class ProcedureGuideController : MonoBehaviour
    {
        private const float PreferredWidth = 460f;
        private const float Height = 128f;
        private const float LeftInset = 64f;
        // ReportUpdateToast occupies y 58..136. Keep this lane clear even while hidden.
        private const float CompletionToastReservedTop = 190f;
        private const float TransitionDuration = 0.18f;

        private RectTransform _rect;
        private RectTransform _canvasRect;
        private static Sprite _roundedPanelSprite;
        private RectTransform _animatedRoot;
        private CanvasGroup _canvasGroup;
        private TextMeshProUGUI _eyebrowText;
        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _instructionText;
        private TextMeshProUGUI _statusText;
        private Image _statusDot;
        private Coroutine _transitionRoutine;
        private Coroutine _pulseRoutine;

        public static ProcedureGuideController Create(Canvas canvas)
        {
            if (canvas == null)
                return null;

            GameObject root = new GameObject(
                "Procedure Guide",
                typeof(RectTransform),
                typeof(CanvasGroup));
            root.transform.SetParent(canvas.transform, false);

            ProcedureGuideController controller = root.AddComponent<ProcedureGuideController>();
            controller.BuildView();
            root.SetActive(false);
            return controller;
        }

        public static Canvas FindBestCanvas()
        {
            Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude);
            Canvas fallback = null;

            for (int i = 0; i < canvases.Length; i++)
            {
                Canvas canvas = canvases[i];
                if (canvas == null || !canvas.isActiveAndEnabled)
                    continue;

                if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                    return canvas;

                if (fallback == null)
                    fallback = canvas;
            }

            return fallback;
        }

        public void Show(string eyebrow, string title, string instruction, string status)
        {
            _eyebrowText.text = string.IsNullOrWhiteSpace(eyebrow) ? "CASE PROCEDURE" : eyebrow;
            _titleText.text = string.IsNullOrWhiteSpace(title) ? "Current procedure" : title;
            _instructionText.text = instruction ?? string.Empty;
            _statusText.text = string.IsNullOrWhiteSpace(status) ? "Follow the active case task" : status;

            gameObject.SetActive(true);
            UpdateSafeLayout();
            transform.SetAsLastSibling();

            if (_transitionRoutine != null)
                StopCoroutine(_transitionRoutine);

            _transitionRoutine = StartCoroutine(AnimateVisible(true));

            if (_pulseRoutine != null)
                StopCoroutine(_pulseRoutine);

            _pulseRoutine = StartCoroutine(PulseStatusDot());
        }

        public void Hide(bool immediate = false)
        {
            if (!gameObject.activeSelf)
                return;

            if (_transitionRoutine != null)
                StopCoroutine(_transitionRoutine);

            if (immediate)
            {
                _canvasGroup.alpha = 0f;
                gameObject.SetActive(false);
                return;
            }

            _transitionRoutine = StartCoroutine(AnimateVisible(false));
        }

        private void BuildView()
        {
            _rect = transform as RectTransform;
            _canvasRect = _rect.parent as RectTransform;
            _rect.anchorMin = new Vector2(0f, 1f);
            _rect.anchorMax = new Vector2(0f, 1f);
            _rect.pivot = new Vector2(0f, 1f);
            _rect.anchoredPosition = new Vector2(LeftInset, -CompletionToastReservedTop);
            _rect.sizeDelta = new Vector2(PreferredWidth, Height);

            _canvasGroup = GetComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;

            _animatedRoot = CreateRect("Animated Root", _rect);
            Stretch(_animatedRoot);

            Image shadow = CreateImage("Shadow", _animatedRoot);
            ApplyRoundedShape(shadow);
            shadow.color = new Color(0.015f, 0.018f, 0.02f, 0.14f);
            shadow.rectTransform.offsetMin = new Vector2(1f, -3f);
            shadow.rectTransform.offsetMax = new Vector2(1f, -3f);

            Image frame = CreateImage("Soft Border", _animatedRoot);
            ApplyRoundedShape(frame);
            frame.color = new Color(0.58f, 0.68f, 0.68f, 0.26f);

            Image background = CreateImage("Background", _animatedRoot);
            ApplyRoundedShape(background);
            background.rectTransform.offsetMin = new Vector2(1.5f, 1.5f);
            background.rectTransform.offsetMax = new Vector2(-1.5f, -1.5f);
            background.color = new Color(0.13f, 0.14f, 0.145f, 0.91f);

            Image accent = CreateImage("Procedure Accent", _animatedRoot);
            accent.rectTransform.anchorMin = new Vector2(0f, 0f);
            accent.rectTransform.anchorMax = new Vector2(0f, 1f);
            accent.rectTransform.pivot = new Vector2(0f, 0.5f);
            accent.rectTransform.anchoredPosition = new Vector2(12f, 0f);
            accent.rectTransform.sizeDelta = new Vector2(3f, -28f);
            accent.color = new Color(0.57f, 0.78f, 0.78f, 0.78f);

            RectTransform content = CreateRect("Content", _animatedRoot);
            content.anchorMin = Vector2.zero;
            content.anchorMax = Vector2.one;
            content.offsetMin = new Vector2(27f, 12f);
            content.offsetMax = new Vector2(-18f, -12f);

            _eyebrowText = CreateText("Procedure Label", content, 10.5f, FontStyles.Bold);
            SetRect(_eyebrowText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(0f, 16f));
            _eyebrowText.characterSpacing = 1.8f;
            _eyebrowText.color = new Color(0.62f, 0.80f, 0.80f, 0.95f);

            _titleText = CreateText("Procedure Title", content, 20f, FontStyles.Bold);
            SetRect(_titleText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, -15f), new Vector2(0f, 27f));
            _titleText.color = new Color(0.94f, 0.97f, 0.96f, 1f);
            _titleText.overflowMode = TextOverflowModes.Ellipsis;

            _instructionText = CreateText("Instruction", content, 14.5f, FontStyles.Normal);
            SetRect(_instructionText.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f), new Vector2(0f, -42f), new Vector2(0f, 30f));
            _instructionText.color = new Color(0.82f, 0.84f, 0.83f, 0.96f);
            _instructionText.textWrappingMode = TextWrappingModes.Normal;
            _instructionText.overflowMode = TextOverflowModes.Ellipsis;

            Image statusBackground = CreateImage("Next Action Background", content);
            ApplyRoundedShape(statusBackground);
            SetRect(statusBackground.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(0f, 24f));
            statusBackground.color = new Color(0.04f, 0.075f, 0.078f, 0.48f);

            _statusDot = CreateImage("Status Dot", content);
            SetRect(_statusDot.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0.5f), new Vector2(9f, 12f), new Vector2(7f, 7f));
            _statusDot.color = new Color(0.58f, 0.82f, 0.80f, 1f);

            _statusText = CreateText("Status", content, 12f, FontStyles.Bold);
            SetRect(_statusText.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(21f, 1f), new Vector2(-25f, 22f));
            _statusText.characterSpacing = 0.4f;
            _statusText.color = new Color(0.66f, 0.82f, 0.80f, 1f);

            UpdateSafeLayout();
        }

        private void UpdateSafeLayout()
        {
            if (_rect == null || _canvasRect == null)
                return;

            float canvasWidth = _canvasRect.rect.width;
            float canvasHeight = _canvasRect.rect.height;
            if (canvasWidth <= 0f || canvasHeight <= 0f)
                return;

            float width = Mathf.Min(PreferredWidth, Mathf.Max(300f, canvasWidth - (LeftInset * 2f)));
            _rect.sizeDelta = new Vector2(width, Height);
            _rect.anchoredPosition = new Vector2(LeftInset, -CompletionToastReservedTop);
        }

        private static void ApplyRoundedShape(Image image)
        {
            image.sprite = GetRoundedPanelSprite();
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f;
        }

        private static Sprite GetRoundedPanelSprite()
        {
            if (_roundedPanelSprite != null)
                return _roundedPanelSprite;

            const int textureSize = 32;
            const float radius = 8f;
            var texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false)
            {
                name = "Procedure Guide Rounded Shape",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };

            var pixels = new Color[textureSize * textureSize];
            Vector2 center = Vector2.one * (textureSize * 0.5f);
            Vector2 innerHalfSize = Vector2.one * ((textureSize * 0.5f) - radius);

            for (int y = 0; y < textureSize; y++)
            {
                for (int x = 0; x < textureSize; x++)
                {
                    Vector2 point = new Vector2(x + 0.5f, y + 0.5f);
                    Vector2 q = new Vector2(
                        Mathf.Abs(point.x - center.x) - innerHalfSize.x,
                        Mathf.Abs(point.y - center.y) - innerHalfSize.y);
                    Vector2 outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f));
                    float signedDistance = outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
                    float alpha = Mathf.Clamp01(0.5f - signedDistance);
                    pixels[(y * textureSize) + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply(false, true);

            _roundedPanelSprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, textureSize, textureSize),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
            _roundedPanelSprite.name = "Procedure Guide Rounded Sprite";
            _roundedPanelSprite.hideFlags = HideFlags.HideAndDontSave;
            return _roundedPanelSprite;
        }

        private IEnumerator AnimateVisible(bool visible)
        {
            float startAlpha = _canvasGroup.alpha;
            float endAlpha = visible ? 1f : 0f;
            Vector2 startPosition = _animatedRoot.anchoredPosition;
            Vector2 endPosition = visible ? Vector2.zero : new Vector2(0f, -8f);
            if (visible && startAlpha <= 0.01f)
                startPosition = new Vector2(0f, -10f);

            float elapsed = 0f;
            while (elapsed < TransitionDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / TransitionDuration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, eased);
                _animatedRoot.anchoredPosition = Vector2.Lerp(startPosition, endPosition, eased);
                yield return null;
            }

            _canvasGroup.alpha = endAlpha;
            _animatedRoot.anchoredPosition = endPosition;
            _transitionRoutine = null;

            if (!visible)
                gameObject.SetActive(false);
        }

        private IEnumerator PulseStatusDot()
        {
            while (gameObject.activeSelf)
            {
                float phase = Mathf.PingPong(Time.unscaledTime * 1.5f, 1f);
                float scale = Mathf.Lerp(0.78f, 1.08f, phase);
                _statusDot.rectTransform.localScale = Vector3.one * scale;
                Color color = _statusDot.color;
                color.a = Mathf.Lerp(0.55f, 1f, phase);
                _statusDot.color = color;
                yield return null;
            }

            _pulseRoutine = null;
        }

        private static RectTransform CreateRect(string name, RectTransform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static Image CreateImage(string name, RectTransform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.raycastTarget = false;
            Stretch(image.rectTransform);
            return image;
        }

        private static TextMeshProUGUI CreateText(string name, RectTransform parent, float size, FontStyles style)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
