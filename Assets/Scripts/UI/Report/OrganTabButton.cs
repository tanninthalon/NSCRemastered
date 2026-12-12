using UnityEngine;
using TMPro;

namespace NSC.UI.Report
{
    /// <summary>
    /// Placed on each dynamically-created Chrome-style tab button.
    /// Calls back to ReportPaperController when clicked.
    /// </summary>
    [RequireComponent(typeof(UnityEngine.UI.Button))]
    [RequireComponent(typeof(UnityEngine.UI.LayoutElement))]
    public class OrganTabButton : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [Header("Label Padding")]
        [SerializeField] private RectTransform _labelRect;
        [SerializeField] private float _leftPadding = 10f;
        [SerializeField] private float _rightPadding = 10f;
        [SerializeField] private float _topPadding = 10f;
        [SerializeField] private float _bottomPadding = 10f;
        [Header("Auto Size")]
        [SerializeField] private RectTransform _buttonRect;
        [SerializeField] private UnityEngine.UI.LayoutElement _layoutElement;
        [SerializeField] private float _minimumWidth = 0f;
        [SerializeField] private float _minimumHeight = 0f;

        public string OrganID { get; private set; }

        private ReportPaperController _controller;

        private void Awake()
        {
            CacheReferences();
            RefreshLayout();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            CacheReferences();
            RefreshLayout();
        }
#endif

        public void Initialize(string organID, string displayName, ReportPaperController controller)
        {
            OrganID     = organID;
            _controller = controller;

            if (_label != null)
            {
                bool isRawID = string.IsNullOrWhiteSpace(displayName)
                    || string.Equals(displayName, organID, System.StringComparison.OrdinalIgnoreCase);
                _label.text = isRawID ? HumanizeID(organID) : displayName;
            }

            RefreshLayout();
            GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OnClicked);

            if (transform.parent is RectTransform parentRect)
                UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
        }

        private void OnClicked()
        {
            _controller?.ShowPage(OrganID);
        }

        private void CacheReferences()
        {
            if (_label == null)
                _label = GetComponentInChildren<TextMeshProUGUI>();

            if (_labelRect == null && _label != null)
                _labelRect = _label.rectTransform;

            if (_buttonRect == null)
                _buttonRect = transform as RectTransform;

            if (_layoutElement == null)
                _layoutElement = GetComponent<UnityEngine.UI.LayoutElement>();
        }

        public void RefreshLayout()
        {
            ApplyButtonSize();
            ApplyLabelPadding();
        }

        private void ApplyLabelPadding()
        {
            if (_labelRect == null)
                return;

            if (IsLabelQuarterTurned())
            {
                _labelRect.anchorMin = new Vector2(0.5f, 0.5f);
                _labelRect.anchorMax = new Vector2(0.5f, 0.5f);
                _labelRect.anchoredPosition = Vector2.zero;

                float localWidth = Mathf.Max(0f, _buttonRect.rect.height - _topPadding - _bottomPadding);
                float localHeight = Mathf.Max(0f, _buttonRect.rect.width - _leftPadding - _rightPadding);
                _labelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, localWidth);
                _labelRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, localHeight);
                return;
            }

            _labelRect.anchorMin = Vector2.zero;
            _labelRect.anchorMax = Vector2.one;
            _labelRect.offsetMin = new Vector2(_leftPadding, _bottomPadding);
            _labelRect.offsetMax = new Vector2(-_rightPadding, -_topPadding);
        }

        private void ApplyButtonSize()
        {
            if (_buttonRect == null || _label == null)
                return;

            _label.ForceMeshUpdate();
            Vector2 preferred = _label.GetPreferredValues(_label.text ?? string.Empty);

            bool isQuarterTurn = IsLabelQuarterTurned();
            float visualWidth = isQuarterTurn ? preferred.y : preferred.x;
            float visualHeight = isQuarterTurn ? preferred.x : preferred.y;

            float buttonWidth = Mathf.Max(_minimumWidth, visualWidth + _leftPadding + _rightPadding);
            float buttonHeight = Mathf.Max(_minimumHeight, visualHeight + _topPadding + _bottomPadding);

            _buttonRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, buttonWidth);
            _buttonRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, buttonHeight);

            if (_layoutElement != null)
            {
                _layoutElement.minWidth = buttonWidth;
                _layoutElement.preferredWidth = buttonWidth;
                _layoutElement.minHeight = buttonHeight;
                _layoutElement.preferredHeight = buttonHeight;
                _layoutElement.flexibleWidth = 0f;
                _layoutElement.flexibleHeight = 0f;
            }
        }

        private bool IsLabelQuarterTurned()
        {
            if (_labelRect == null)
                return false;

            float labelRotation = Mathf.Abs(Mathf.DeltaAngle(0f, _labelRect.localEulerAngles.z));
            return Mathf.Abs(labelRotation - 90f) < 0.1f;
        }

        private static string HumanizeID(string organID)
        {
            if (string.IsNullOrWhiteSpace(organID))
                return string.Empty;

            string[] words = organID.Replace('-', '_').Split('_');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length == 0)
                    continue;

                words[i] = char.ToUpperInvariant(words[i][0]) + words[i].Substring(1);
            }

            return string.Join(" ", words);
        }
    }
}
