using UnityEngine;
using TMPro;

namespace NSC.UI.Report
{
    /// <summary>
    /// Placed on each dynamically-created Chrome-style tab button.
    /// Calls back to ReportPaperController when clicked.
    /// </summary>
    [RequireComponent(typeof(UnityEngine.UI.Button))]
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

        public void Initialize(string organID, ReportPaperController controller)
        {
            OrganID     = organID;
            _controller = controller;

            if (_label != null)
                _label.text = organID;

            RefreshLayout();
            GetComponent<UnityEngine.UI.Button>().onClick.AddListener(OnClicked);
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
        }

        public void RefreshLayout()
        {
            ApplyLabelPadding();
            ApplyButtonSize();
        }

        private void ApplyLabelPadding()
        {
            if (_labelRect == null)
                return;

            _labelRect.offsetMin = new Vector2(_leftPadding, _bottomPadding);
            _labelRect.offsetMax = new Vector2(-_rightPadding, -_topPadding);
        }

        private void ApplyButtonSize()
        {
            if (_buttonRect == null || _label == null)
                return;

            _label.ForceMeshUpdate();
            Vector2 preferred = _label.GetPreferredValues(_label.text ?? string.Empty);

            float buttonWidth = Mathf.Max(_minimumWidth, preferred.x + _leftPadding + _rightPadding);
            float buttonHeight = Mathf.Max(_minimumHeight, preferred.y + _topPadding + _bottomPadding);

            _buttonRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, buttonWidth);
            _buttonRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, buttonHeight);
        }
    }
}
