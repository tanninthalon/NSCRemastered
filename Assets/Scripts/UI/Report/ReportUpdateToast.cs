using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NSC.UI.Report
{
    /// <summary>
    /// Clean operating-room themed toast for "report updated" feedback.
    /// Built in code so old room prefabs can keep their serialized cue text.
    /// </summary>
    internal sealed class ReportUpdateToast : MonoBehaviour
    {
        private const float Width = 390f;
        private const float Height = 78f;
        private const float ShowDuration = 0.18f;
        private const float HoldDuration = 2.6f;
        private const float HideDuration = 0.24f;

        private static ReportUpdateToast _instance;

        private RectTransform _rect;
        private RectTransform _animatedRoot;
        private CanvasGroup _canvasGroup;
        private Image _accent;
        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _bodyText;
        private TMP_FontAsset _handwrittenFont;
        private TMP_FontAsset _labelFont;
        private Coroutine _routine;

        public static bool IsReportUpdateCue(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string normalized = text.Trim().TrimEnd('.').ToLowerInvariant();
            return normalized == "the report has been updated"
                || normalized == "report updated"
                || normalized == "updated report";
        }

        public static void Show()
        {
            Canvas canvas = FindBestCanvas();
            if (canvas == null)
                return;

            ReportUpdateToast toast = EnsureInstance(canvas);
            toast.Play("MARKS AND WOUNDS", "1. New finding saved to case notes.");
        }

        private static ReportUpdateToast EnsureInstance(Canvas canvas)
        {
            if (_instance != null && _instance.transform.IsChildOf(canvas.transform))
                return _instance;

            if (_instance != null)
                Destroy(_instance.gameObject);

            GameObject root = new GameObject("Report Update Toast", typeof(RectTransform), typeof(CanvasGroup));
            root.transform.SetParent(canvas.transform, false);
            _instance = root.AddComponent<ReportUpdateToast>();
            _instance.BuildView();
            root.SetActive(false);
            return _instance;
        }

        private static Canvas FindBestCanvas()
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

        private void BuildView()
        {
            _rect = transform as RectTransform;
            _rect.anchorMin = new Vector2(0f, 1f);
            _rect.anchorMax = new Vector2(0f, 1f);
            _rect.pivot = new Vector2(0f, 1f);
            _rect.anchoredPosition = new Vector2(50f, -58f);
            _rect.sizeDelta = new Vector2(Width, Height);

            _canvasGroup = GetComponent<CanvasGroup>();
            _canvasGroup.alpha = 0f;
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;

            _animatedRoot = CreateRect("Animated Root", _rect);
            Stretch(_animatedRoot);
            _animatedRoot.localEulerAngles = new Vector3(0f, 0f, -0.6f);

            LoadFontAssets();

            Image background = CreateImage("Background", _animatedRoot);
            background.color = new Color(0.96f, 0.94f, 0.86f, 0.96f);
            background.raycastTarget = false;

            Shadow shadow = background.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.02f, 0.02f, 0.018f, 0.36f);
            shadow.effectDistance = new Vector2(3f, -3f);

            Outline outline = background.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.18f, 0.17f, 0.15f, 0.32f);
            outline.effectDistance = new Vector2(1f, 1f);

            CreatePaperLine("Top Rule", _animatedRoot, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(0f, 1.6f), new Color(0.12f, 0.12f, 0.11f, 0.56f));
            CreatePaperLine("Bottom Rule", _animatedRoot, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 15f), new Vector2(0f, 1.25f), new Color(0.20f, 0.30f, 0.58f, 0.22f));

            _accent = CreateImage("Accent", _animatedRoot);
            RectTransform accentRect = _accent.rectTransform;
            accentRect.anchorMin = new Vector2(0f, 0f);
            accentRect.anchorMax = new Vector2(0f, 1f);
            accentRect.pivot = new Vector2(0f, 0.5f);
            accentRect.anchoredPosition = new Vector2(36f, 0f);
            accentRect.sizeDelta = new Vector2(2.4f, -10f);
            _accent.color = new Color(0.58f, 0.14f, 0.13f, 0.46f);
            _accent.raycastTarget = false;

            RectTransform stampRect = CreateRect("Updated Stamp", _animatedRoot);
            stampRect.anchorMin = new Vector2(1f, 1f);
            stampRect.anchorMax = new Vector2(1f, 1f);
            stampRect.pivot = new Vector2(1f, 1f);
            stampRect.anchoredPosition = new Vector2(-12f, -7f);
            stampRect.sizeDelta = new Vector2(84f, 24f);
            stampRect.localEulerAngles = new Vector3(0f, 0f, 3.5f);

            Image stampBackground = stampRect.gameObject.AddComponent<Image>();
            stampBackground.color = new Color(0.18f, 0.23f, 0.46f, 0.11f);
            stampBackground.raycastTarget = false;

            Outline stampOutline = stampRect.gameObject.AddComponent<Outline>();
            stampOutline.effectColor = new Color(0.16f, 0.20f, 0.44f, 0.38f);
            stampOutline.effectDistance = new Vector2(1f, 1f);

            TextMeshProUGUI stampText = CreateText("Stamp Text", stampRect, 12f, FontStyles.Bold);
            stampText.font = _labelFont != null ? _labelFont : stampText.font;
            stampText.text = "UPDATED";
            stampText.characterSpacing = 2f;
            stampText.alignment = TextAlignmentOptions.Center;
            stampText.color = new Color(0.12f, 0.18f, 0.50f, 0.84f);
            Stretch(stampText.rectTransform);

            RectTransform textArea = CreateRect("Text Area", _animatedRoot);
            textArea.anchorMin = new Vector2(0f, 0f);
            textArea.anchorMax = new Vector2(1f, 1f);
            textArea.offsetMin = new Vector2(48f, 7f);
            textArea.offsetMax = new Vector2(-14f, -7f);

            VerticalLayoutGroup layout = textArea.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 0f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            _titleText = CreateText("Title", textArea, 11f, FontStyles.Bold);
            _titleText.font = _labelFont != null ? _labelFont : _titleText.font;
            _titleText.textWrappingMode = TextWrappingModes.NoWrap;
            _titleText.characterSpacing = 2.5f;
            _titleText.color = new Color(0.08f, 0.08f, 0.075f, 0.94f);
            LayoutElement titleLayout = _titleText.gameObject.AddComponent<LayoutElement>();
            titleLayout.minHeight = 19f;
            titleLayout.preferredHeight = 19f;

            _bodyText = CreateText("Body", textArea, 26f, FontStyles.Bold);
            _bodyText.font = _handwrittenFont != null ? _handwrittenFont : _bodyText.font;
            _bodyText.textWrappingMode = TextWrappingModes.NoWrap;
            _bodyText.overflowMode = TextOverflowModes.Ellipsis;
            _bodyText.characterSpacing = 0.6f;
            _bodyText.color = new Color(0.03f, 0.12f, 0.46f, 1f);
            LayoutElement bodyLayout = _bodyText.gameObject.AddComponent<LayoutElement>();
            bodyLayout.minHeight = 42f;
            bodyLayout.preferredHeight = 42f;
        }

        private void Play(string title, string body)
        {
            _titleText.text = title;
            _bodyText.text = body;

            if (_routine != null)
                StopCoroutine(_routine);

            gameObject.SetActive(true);
            _routine = StartCoroutine(PlayRoutine());
        }

        private IEnumerator PlayRoutine()
        {
            yield return Animate(new Vector2(-10f, -4f), Vector2.zero, 0f, 1f, ShowDuration);
            yield return PulseAccent();
            yield return new WaitForSecondsRealtime(HoldDuration);
            yield return Animate(Vector2.zero, new Vector2(-8f, -2f), 1f, 0f, HideDuration);

            _routine = null;
            gameObject.SetActive(false);
        }

        private IEnumerator PulseAccent()
        {
            Color baseColor = new Color(0.58f, 0.14f, 0.13f, 0.46f);
            Color pulseColor = new Color(0.08f, 0.16f, 0.50f, 0.56f);
            float elapsed = 0f;
            const float duration = 0.32f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                _accent.color = Color.Lerp(pulseColor, baseColor, t);
                yield return null;
            }

            _accent.color = baseColor;
        }

        private void LoadFontAssets()
        {
#if UNITY_EDITOR
            _handwrittenFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Caveat-SemiBold SDF.asset");
            _labelFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/big_noodle_titling SDF.asset");
#endif
        }

        private IEnumerator Animate(Vector2 startOffset, Vector2 endOffset, float startAlpha, float endAlpha, float duration)
        {
            float elapsed = 0f;
            duration = Mathf.Max(0.01f, duration);
            _animatedRoot.anchoredPosition = startOffset;
            _canvasGroup.alpha = startAlpha;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);

                _animatedRoot.anchoredPosition = Vector2.Lerp(startOffset, endOffset, eased);
                _canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, eased);
                yield return null;
            }

            _animatedRoot.anchoredPosition = endOffset;
            _canvasGroup.alpha = endAlpha;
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
            RectTransform rect = go.GetComponent<RectTransform>();
            Stretch(rect);
            return go.GetComponent<Image>();
        }

        private static TextMeshProUGUI CreateText(string name, RectTransform parent, float fontSize, FontStyles fontStyle)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.raycastTarget = false;
            return text;
        }

        private static Image CreatePaperLine(
            string name,
            RectTransform parent,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 pivot,
            Vector2 anchoredPosition,
            Vector2 sizeDelta,
            Color color)
        {
            RectTransform rect = CreateRect(name, parent);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = sizeDelta;

            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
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
