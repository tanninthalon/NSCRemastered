using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NSC.UI
{
    [RequireComponent(typeof(ScrollRect))]
    public class MouseWheelOnlyScroll : MonoBehaviour, IScrollHandler
    {
        [SerializeField] private ScrollRect _scrollRect;

        private void Awake()
        {
            if (_scrollRect == null)
                _scrollRect = GetComponent<ScrollRect>();

            if (_scrollRect != null)
                _scrollRect.enabled = false;
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (_scrollRect == null || !_scrollRect.gameObject.activeInHierarchy)
                return;

            if (_scrollRect.vertical && Mathf.Abs(eventData.scrollDelta.y) > 0.001f)
            {
                float delta = eventData.scrollDelta.y * _scrollRect.scrollSensitivity * 0.01f;
                _scrollRect.verticalNormalizedPosition = Mathf.Clamp01(_scrollRect.verticalNormalizedPosition + delta);
            }

            if (_scrollRect.horizontal && Mathf.Abs(eventData.scrollDelta.x) > 0.001f)
            {
                float delta = eventData.scrollDelta.x * _scrollRect.scrollSensitivity * 0.01f;
                _scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(_scrollRect.horizontalNormalizedPosition + delta);
            }
        }
    }
}
