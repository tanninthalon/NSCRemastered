using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NSC.Quest
{
    /// <summary>
    /// Attach this to the Quest Entry prefab.
    /// One instance per quest row in the scroll list.
    /// Supports collapsing and expanding child sub-quest rows with a Toggle.
    /// </summary>
    public class QuestEntryUI : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] private TextMeshProUGUI _descriptionText;

        [Tooltip("Optional rect to indent. If left empty, the description text rect is used.")]
        [SerializeField] private RectTransform _indentTarget;

        [Header("Done State")]
        [Tooltip("Text color when the quest is finished.")]
        [SerializeField] private Color _doneTextColor = new Color(0.65f, 0.65f, 0.65f, 1f);

        [Tooltip("Text color when the quest is unfinished.")]
        [SerializeField] private Color _pendingTextColor = Color.white;

        [Header("Expand / Collapse")]
        [Tooltip("The toggle that controls whether child quests are visible. Leave null if this entry has no sub-quests.")]
        [SerializeField] private Toggle _expandToggle;

        [Tooltip("An arrow or chevron that rotates to show expanded vs collapsed state.")]
        [SerializeField] private RectTransform _arrowIcon;

        [Tooltip("Optional image used for the toggle icon. If assigned, leaf quests can swap to a different sprite.")]
        [SerializeField] private Image _toggleIconImage;

        [Tooltip("Sprite shown for quests that have child quests.")]
        [SerializeField] private Sprite _parentQuestSprite;

        [Tooltip("Sprite shown for quests that do not have child quests.")]
        [SerializeField] private Sprite _leafQuestSprite;

        [Tooltip("Rotation when expanded (pointing down).")]
        [SerializeField] private Vector3 _expandedArrowRotation = new Vector3(0, 0, 0);

        [Tooltip("Rotation when collapsed (pointing right).")]
        [SerializeField] private Vector3 _collapsedArrowRotation = new Vector3(0, 0, 90);

        [Header("Indentation")]
        [Tooltip("Pixels of left padding added per depth level.")]
        [SerializeField] private float _indentPerLevel = 24f;

        [Header("Dynamic Sizing")]
        [Tooltip("Extra top and bottom padding included in the row height.")]
        [SerializeField] private float _verticalPadding = 12f;

        [Tooltip("Minimum height for a row even when the quest text is short.")]
        [SerializeField] private float _minimumRowHeight = 36f;

        private QuestSO _quest;
        private RectTransform _rowRect;
        private RectTransform _descriptionRect;
        private LayoutElement _layoutElement;
        private int _depth;
        private bool _isRefreshingLayout;
        private Vector2 _baseIndentOffsetMin;
        private bool _hasCachedIndentOffset;

        // Direct children only. Each child manages visibility of its own descendants.
        private readonly List<QuestEntryUI> _directChildren = new List<QuestEntryUI>();

        /// <summary>Called by QuestBoxUI when creating this row.</summary>
        public void Initialize(QuestSO quest, int depth)
        {
            _quest = quest;
            _depth = depth;
            _rowRect = GetComponent<RectTransform>();
            _descriptionRect = _descriptionText != null ? _descriptionText.rectTransform : null;
            _layoutElement = GetComponent<LayoutElement>();
            if (_layoutElement == null)
                _layoutElement = gameObject.AddComponent<LayoutElement>();

            if (_descriptionText != null)
                _descriptionText.text = quest.Description;

            ApplyIndentation();

            bool hasChildren = quest.SubQuests != null && quest.SubQuests.Count > 0;

            if (_arrowIcon != null)
                _arrowIcon.gameObject.SetActive(true);

            if (_expandToggle != null)
            {
                _expandToggle.onValueChanged.RemoveListener(HandleExpandedChanged);
                _expandToggle.onValueChanged.AddListener(HandleExpandedChanged);
                _expandToggle.gameObject.SetActive(true);
                _expandToggle.interactable = hasChildren;
                _expandToggle.isOn = false;
            }

            if (_toggleIconImage != null)
            {
                if (hasChildren && _parentQuestSprite != null)
                    _toggleIconImage.sprite = _parentQuestSprite;
                else if (!hasChildren && _leafQuestSprite != null)
                    _toggleIconImage.sprite = _leafQuestSprite;
            }

            Refresh();
            ApplyExpandedState(_expandToggle == null || _expandToggle.isOn);
            RefreshLayout();
        }

        /// <summary>Called by QuestBoxUI to link a direct child row to this parent.</summary>
        public void AddDirectChild(QuestEntryUI child)
        {
            if (child == null) return;

            _directChildren.Add(child);

            bool shouldShowChild = _expandToggle == null || _expandToggle.isOn;
            child.gameObject.SetActive(shouldShowChild);
        }

        private void OnDestroy()
        {
            if (_expandToggle != null)
                _expandToggle.onValueChanged.RemoveListener(HandleExpandedChanged);
        }

        private void OnRectTransformDimensionsChange()
        {
            RefreshLayout();
        }

        private void HandleExpandedChanged(bool isExpanded)
        {
            ApplyExpandedState(isExpanded);
        }

        private void ApplyExpandedState(bool isExpanded)
        {
            bool hasChildren = _directChildren.Count > 0;

            if (_arrowIcon != null)
                _arrowIcon.localEulerAngles = hasChildren && isExpanded ? _expandedArrowRotation : _collapsedArrowRotation;

            foreach (var child in _directChildren)
            {
                if (child != null)
                    child.gameObject.SetActive(isExpanded);
            }

            ForceRebuildLayoutChain();
        }

        /// <summary>Updates quest visuals to match current quest state.</summary>
        public void Refresh()
        {
            if (_quest == null) return;

            bool isDone = _quest.State == QuestState.Done;
            if (_descriptionText != null)
            {
                _descriptionText.color = isDone ? _doneTextColor : _pendingTextColor;
                _descriptionText.fontStyle = isDone ? FontStyles.Strikethrough : FontStyles.Normal;
            }

            RefreshLayout();
        }

        private void ApplyIndentation()
        {
            RectTransform target = _indentTarget != null ? _indentTarget : _descriptionRect;
            if (target == null) return;

            if (!_hasCachedIndentOffset)
            {
                _baseIndentOffsetMin = target.offsetMin;
                _hasCachedIndentOffset = true;
            }

            Vector2 offsetMin = _baseIndentOffsetMin;
            offsetMin.x = _baseIndentOffsetMin.x + (_depth * _indentPerLevel);
            target.offsetMin = offsetMin;
        }

        private void RefreshLayout()
        {
            if (_isRefreshingLayout || _descriptionText == null || _descriptionRect == null || _rowRect == null)
                return;

            _isRefreshingLayout = true;

            LayoutRebuilder.ForceRebuildLayoutImmediate(_rowRect);

            float availableWidth = _descriptionRect.rect.width;
            if (availableWidth <= 0f)
                availableWidth = _descriptionText.preferredWidth;

            _descriptionText.ForceMeshUpdate();

            Vector2 preferred = availableWidth > 0f
                ? _descriptionText.GetPreferredValues(_descriptionText.text, availableWidth, 0f)
                : _descriptionText.GetPreferredValues();

            float textHeight = preferred.y;
            if (_descriptionText.textInfo != null && _descriptionText.textInfo.lineCount > 1)
            {
                float renderedHeight = _descriptionText.textBounds.size.y + _descriptionText.margin.y + _descriptionText.margin.w;
                textHeight = Mathf.Max(textHeight, renderedHeight);
            }

            _descriptionRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, textHeight);

            float rowHeight = Mathf.Max(_minimumRowHeight, textHeight + _verticalPadding);
            _rowRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, rowHeight);

            if (_layoutElement != null)
            {
                _layoutElement.minHeight = rowHeight;
                _layoutElement.preferredHeight = rowHeight;
                _layoutElement.flexibleHeight = 0f;
            }

            ForceRebuildLayoutChain();
            _isRefreshingLayout = false;
        }

        private void ForceRebuildLayoutChain()
        {
            if (_rowRect == null)
                return;

            RectTransform current = _rowRect;
            while (current != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(current);
                current = current.parent as RectTransform;
            }
        }
    }
}
