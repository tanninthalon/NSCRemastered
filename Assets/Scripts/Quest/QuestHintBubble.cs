using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NSC.Quest
{
    internal sealed class QuestHintBubble
    {
        public static readonly QuestHintBubble Shared = new QuestHintBubble();

        private QuestEntryUI _owner;
        private Canvas _canvas;
        private GameObject _root;
        private RectTransform _rect;
        private Image _background;
        private Image _accent;
        private TextMeshProUGUI _labelText;
        private TextMeshProUGUI _bodyText;
        private CanvasGroup _canvasGroup;

        public void Show(
            QuestEntryUI owner,
            RectTransform rowRect,
            RectTransform panelRect,
            string label,
            string body,
            Vector2 size,
            Color backgroundColor,
            Color accentColor,
            Color labelColor,
            Color bodyColor)
        {
            if (owner == null || rowRect == null || string.IsNullOrWhiteSpace(body))
                return;

            Canvas canvas = rowRect.GetComponentInParent<Canvas>();
            if (canvas == null)
                return;

            EnsureView(canvas);

            _owner = owner;
            _rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
            _rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);

            _background.color = backgroundColor;
            _accent.color = accentColor;
            _labelText.color = labelColor;
            _bodyText.color = bodyColor;
            _labelText.text = label;
            _bodyText.text = body;

            PositionNearPanel(rowRect, panelRect, size);

            _root.transform.SetAsLastSibling();
            _root.SetActive(true);
            _canvasGroup.alpha = 1f;
        }

        public void Hide(QuestEntryUI owner)
        {
            if (_owner != owner || _root == null)
                return;

            _root.SetActive(false);
            _owner = null;
        }

        public void ClearOwner(QuestEntryUI owner)
        {
            if (_owner == owner)
                Hide(owner);
        }

        private void EnsureView(Canvas canvas)
        {
            if (_root != null && _canvas == canvas)
                return;

            if (_root != null)
                Object.Destroy(_root);

            _canvas = canvas;

            _root = new GameObject("Quest Hint Bubble", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
            _root.transform.SetParent(canvas.transform, false);
            _root.SetActive(false);

            _rect = _root.GetComponent<RectTransform>();
            _rect.anchorMin = new Vector2(0.5f, 0.5f);
            _rect.anchorMax = new Vector2(0.5f, 0.5f);
            _rect.pivot = new Vector2(1f, 1f);

            _background = _root.GetComponent<Image>();
            _background.raycastTarget = false;

            _canvasGroup = _root.GetComponent<CanvasGroup>();
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.interactable = false;

            Shadow shadow = _root.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.38f);
            shadow.effectDistance = new Vector2(0f, -3f);

            _accent = CreateImage("Accent", _rect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f));
            _accent.rectTransform.sizeDelta = new Vector2(0f, 3f);
            _accent.raycastTarget = false;

            RectTransform content = CreateRect("Content", _rect);
            content.anchorMin = Vector2.zero;
            content.anchorMax = Vector2.one;
            content.offsetMin = new Vector2(16f, 12f);
            content.offsetMax = new Vector2(-16f, -12f);

            VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5f;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            _labelText = CreateText("Label", content, 12f, FontStyles.Bold);
            _labelText.textWrappingMode = TextWrappingModes.NoWrap;
            LayoutElement labelLayout = _labelText.gameObject.AddComponent<LayoutElement>();
            labelLayout.minHeight = 16f;
            labelLayout.preferredHeight = 16f;

            _bodyText = CreateText("Body", content, 17f, FontStyles.Normal);
            _bodyText.textWrappingMode = TextWrappingModes.Normal;
            _bodyText.overflowMode = TextOverflowModes.Ellipsis;
            _bodyText.lineSpacing = 3f;
        }

        private void PositionNearPanel(RectTransform rowRect, RectTransform panelRect, Vector2 size)
        {
            RectTransform canvasRect = _canvas.transform as RectTransform;
            if (canvasRect == null)
                return;

            UnityEngine.Camera camera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
            RectTransform anchorRect = panelRect != null ? panelRect : rowRect;
            Vector3[] corners = new Vector3[4];
            anchorRect.GetWorldCorners(corners);

            Vector2 localPoint;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(camera, corners[1]);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, camera, out localPoint);

            Rect canvasBounds = canvasRect.rect;
            float x = localPoint.x - 14f;
            float y = localPoint.y - 14f;

            x = Mathf.Clamp(x, canvasBounds.xMin + size.x + 8f, canvasBounds.xMax - 8f);
            y = Mathf.Clamp(y, canvasBounds.yMin + size.y + 8f, canvasBounds.yMax - 8f);

            _rect.anchoredPosition = new Vector2(x, y);
        }

        private static Image CreateImage(string name, RectTransform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;

            return go.GetComponent<Image>();
        }

        private static RectTransform CreateRect(string name, RectTransform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        private static TextMeshProUGUI CreateText(string name, RectTransform parent, float fontSize, FontStyles fontStyle)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);

            TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.fontStyle = fontStyle;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.richText = true;
            text.raycastTarget = false;
            return text;
        }
    }
}
