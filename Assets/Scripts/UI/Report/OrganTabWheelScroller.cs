using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NSC.UI.Report
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(VerticalLayoutGroup))]
    [RequireComponent(typeof(RectMask2D))]
    public class OrganTabWheelScroller : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private float _scrollSensitivity = 80f;

        private RectTransform _viewport;
        private VerticalLayoutGroup _layoutGroup;
        private int _baseTopPadding;
        private int _baseBottomPadding;
        private float _scrollOffset;

        private void Awake()
        {
            _viewport = transform as RectTransform;
            _layoutGroup = GetComponent<VerticalLayoutGroup>();
            _baseTopPadding = _layoutGroup.padding.top;
            _baseBottomPadding = _layoutGroup.padding.bottom;
        }

        private void OnEnable()
        {
            ResetScroll();
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (_viewport == null || _layoutGroup == null || Mathf.Abs(eventData.scrollDelta.y) < 0.001f)
                return;

            Canvas.ForceUpdateCanvases();
            _layoutGroup.CalculateLayoutInputVertical();

            float maxOffset = Mathf.Max(0f, _layoutGroup.preferredHeight - _viewport.rect.height);
            float nextOffset = Mathf.Clamp(
                _scrollOffset - eventData.scrollDelta.y * _scrollSensitivity,
                0f,
                maxOffset);

            if (Mathf.Approximately(nextOffset, _scrollOffset))
                return;

            _scrollOffset = nextOffset;
            ApplyScrollOffset();
            eventData.Use();
        }

        public void ResetScroll()
        {
            _scrollOffset = 0f;
            ApplyScrollOffset();
        }

        private void ApplyScrollOffset()
        {
            if (_viewport == null || _layoutGroup == null)
                return;

            int roundedOffset = Mathf.RoundToInt(_scrollOffset);
            _layoutGroup.padding.top = _baseTopPadding - roundedOffset;
            _layoutGroup.padding.bottom = _baseBottomPadding + roundedOffset;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_viewport);
        }
    }
}
