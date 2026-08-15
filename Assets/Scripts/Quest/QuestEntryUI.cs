using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NSC.Quest
{
    /// <summary>
    /// Attach this to the Quest Entry prefab.
    /// One instance per quest row in the scroll list.
    /// Supports collapsing and expanding child sub-quest rows with a Toggle.
    /// </summary>
    public class QuestEntryUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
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

        [Header("Guidance")]
        [Tooltip("Shows the quest's guidance text near the cursor while hovering this row.")]
        [SerializeField] private bool _showGuidanceOnHover = true;

        [Tooltip("Shows the quest's guidance text longer when this row is clicked.")]
        [SerializeField] private bool _showGuidanceOnClick = true;

        [Tooltip("Delay before hover guidance appears. This keeps quick mouse passes from flashing popups.")]
        [SerializeField] private float _hoverGuidanceDelay = 0.35f;

        [Tooltip("How long click guidance stays visible.")]
        [SerializeField] private float _clickGuidanceDuration = 5f;

        [Header("Guidance Visual")]
        [SerializeField] private Vector2 _guidanceBubbleSize = new Vector2(360f, 118f);
        [SerializeField] private Color _guidanceBackgroundColor = new Color(0.08f, 0.095f, 0.095f, 0.92f);
        [SerializeField] private Color _guidanceAccentColor = new Color(0.78f, 0.90f, 0.86f, 1f);
        [SerializeField] private Color _guidanceLabelColor = new Color(0.84f, 0.96f, 0.92f, 1f);
        [SerializeField] private Color _guidanceBodyColor = new Color(0.91f, 0.95f, 0.93f, 1f);

        private QuestSO _quest;
        private RectTransform _questPanelRect;
        private RectTransform _rowRect;
        private RectTransform _descriptionRect;
        private LayoutElement _layoutElement;
        private int _depth;
        private bool _isRefreshingLayout;
        private Vector2 _baseIndentOffsetMin;
        private bool _hasCachedIndentOffset;
        private bool _isPointerOver;
        private bool _isClickGuidancePinned;
        private Coroutine _hoverGuidanceRoutine;
        private Coroutine _clickPinRoutine;

        // Direct children only. Each child manages visibility of its own descendants.
        private readonly List<QuestEntryUI> _directChildren = new List<QuestEntryUI>();

        /// <summary>Called by QuestBoxUI when creating this row.</summary>
        public void Initialize(QuestSO quest, int depth)
        {
            _quest = quest;
            _depth = depth;
            _rowRect = GetComponent<RectTransform>();
            QuestBoxUI questBox = GetComponentInParent<QuestBoxUI>();
            _questPanelRect = questBox != null ? questBox.transform as RectTransform : null;
            _descriptionRect = _descriptionText != null ? _descriptionText.rectTransform : null;
            _layoutElement = GetComponent<LayoutElement>();
            if (_layoutElement == null)
                _layoutElement = gameObject.AddComponent<LayoutElement>();

            EnsurePointerTarget();
            ApplyReadableStyle();

            if (_descriptionText != null)
                _descriptionText.text = GetVisibleQuestText(quest);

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

            StopGuidanceRoutines();
            QuestHintBubble.Shared.ClearOwner(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _isPointerOver = true;
            _isClickGuidancePinned = false;

            if (_showGuidanceOnHover)
                StartHoverGuidance();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPointerOver = false;
            StopHoverGuidance();

            if (_showGuidanceOnHover && !_isClickGuidancePinned)
                QuestHintBubble.Shared.Hide(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_showGuidanceOnClick || eventData.button != PointerEventData.InputButton.Left)
                return;

            if (IsToggleClick(eventData))
                return;

            StopHoverGuidance();
            _isClickGuidancePinned = true;
            ShowGuidance("CASE NOTE", includeObjective: true);
            StartClickPinTimer();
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
                _descriptionText.fontStyle = isDone ? FontStyles.Strikethrough : GetPendingFontStyle();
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
            offsetMin.x = _baseIndentOffsetMin.x + (_depth * GetIndentPerLevel());
            target.offsetMin = offsetMin;
        }

        private void ApplyReadableStyle()
        {
            if (_descriptionText == null)
                return;

            _descriptionText.gameObject.SetActive(true);
            _descriptionText.enabled = true;
            _descriptionText.canvasRenderer.SetAlpha(1f);
            _descriptionText.raycastTarget = false;
            _descriptionText.maskable = true;

            _pendingTextColor = _depth == 0
                ? new Color(0.96f, 0.98f, 0.96f, 1f)
                : new Color(0.84f, 0.92f, 0.89f, 1f);
            _doneTextColor = new Color(0.62f, 0.74f, 0.73f, 0.88f);

            _descriptionText.fontSize = _depth == 0 ? 20f : 17f;
            _descriptionText.fontStyle = GetPendingFontStyle();
            _descriptionText.alignment = TextAlignmentOptions.MidlineLeft;
            _descriptionText.lineSpacing = 2f;
            _descriptionText.enableAutoSizing = false;
            _descriptionText.overflowMode = TextOverflowModes.Ellipsis;
        }

        private static string GetVisibleQuestText(QuestSO quest)
        {
            if (quest == null)
                return "Missing quest";

            if (!string.IsNullOrWhiteSpace(quest.DisplayText))
                return quest.DisplayText.Trim();

            if (!string.IsNullOrWhiteSpace(quest.Description))
                return quest.Description.Trim();

            if (!string.IsNullOrWhiteSpace(quest.QuestID))
                return quest.QuestID.Trim();

            return "Untitled task";
        }

        private float GetIndentPerLevel()
        {
            return Mathf.Clamp(_indentPerLevel, 24f, 34f);
        }

        private float GetMinimumRowHeight()
        {
            return Mathf.Max(_minimumRowHeight, _depth == 0 ? 32f : 28f);
        }

        private float GetVerticalPadding()
        {
            return Mathf.Max(_verticalPadding, 9f);
        }

        private FontStyles GetPendingFontStyle()
        {
            return _depth == 0 ? FontStyles.Bold : FontStyles.Normal;
        }

        private void EnsurePointerTarget()
        {
            Graphic graphic = GetComponent<Graphic>();
            if (graphic == null)
            {
                Image image = gameObject.AddComponent<Image>();
                image.color = new Color(1f, 1f, 1f, 0f);
                graphic = image;
            }

            graphic.raycastTarget = true;
        }

        private void StartHoverGuidance()
        {
            StopHoverGuidance();
            _hoverGuidanceRoutine = StartCoroutine(ShowHoverGuidanceAfterDelay());
        }

        private IEnumerator ShowHoverGuidanceAfterDelay()
        {
            if (_hoverGuidanceDelay > 0f)
                yield return new WaitForSecondsRealtime(_hoverGuidanceDelay);

            _hoverGuidanceRoutine = null;

            if (_isPointerOver && !_isClickGuidancePinned)
                ShowGuidance("NEXT STEP", includeObjective: false);
        }

        private void StopHoverGuidance()
        {
            if (_hoverGuidanceRoutine == null)
                return;

            StopCoroutine(_hoverGuidanceRoutine);
            _hoverGuidanceRoutine = null;
        }

        private void StopGuidanceRoutines()
        {
            StopHoverGuidance();

            if (_clickPinRoutine != null)
            {
                StopCoroutine(_clickPinRoutine);
                _clickPinRoutine = null;
            }
        }

        private void StartClickPinTimer()
        {
            if (_clickPinRoutine != null)
                StopCoroutine(_clickPinRoutine);

            if (_clickGuidanceDuration > 0f)
                _clickPinRoutine = StartCoroutine(ClearClickPinAfterDelay(_clickGuidanceDuration));
        }

        private IEnumerator ClearClickPinAfterDelay(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            _isClickGuidancePinned = false;
            _clickPinRoutine = null;

            if (!_isPointerOver)
                QuestHintBubble.Shared.Hide(this);
        }

        private bool IsToggleClick(PointerEventData eventData)
        {
            if (_expandToggle == null || eventData == null || eventData.pointerPress == null)
                return false;

            Transform pressed = eventData.pointerPress.transform;
            return pressed == _expandToggle.transform || pressed.IsChildOf(_expandToggle.transform);
        }

        private void ShowGuidance(string label, bool includeObjective)
        {
            if (_quest == null || _quest.State == QuestState.Done)
                return;

            string guidanceText = GetCleanGuidanceText();
            if (string.IsNullOrEmpty(guidanceText))
                return;

            QuestHintBubble.Shared.Show(
                this,
                _rowRect,
                _questPanelRect,
                label,
                BuildGuidanceBody(guidanceText, includeObjective),
                _guidanceBubbleSize,
                _guidanceBackgroundColor,
                _guidanceAccentColor,
                _guidanceLabelColor,
                _guidanceBodyColor);
        }

        private string GetCleanGuidanceText()
        {
            if (_quest == null)
                return null;

            string guidanceText = NormalizeGuidanceLine(_quest.GuidanceText);
            string displayText = NormalizeGuidanceLine(_quest.DisplayText);

            return string.Equals(guidanceText, displayText) ? null : guidanceText;
        }

        private string BuildGuidanceBody(string guidanceText, bool includeObjective)
        {
            string objective = NormalizeGuidanceLine(_quest.DisplayText);

            if (includeObjective && !string.IsNullOrEmpty(objective))
                return $"<color=#D2E5E0><size=80%>OBJECTIVE</size></color>\n<b>{objective}</b>\n\n<color=#D2E5E0><size=80%>GUIDE</size></color>\n{guidanceText}";

            return guidanceText;
        }

        private static string NormalizeGuidanceLine(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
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

            float rowHeight = Mathf.Max(GetMinimumRowHeight(), textHeight + GetVerticalPadding());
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
