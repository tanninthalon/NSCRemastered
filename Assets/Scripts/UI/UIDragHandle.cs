using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NSC.UI
{
    public class UIDragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private RectTransform _targetRect;
        [SerializeField] private Canvas _targetCanvas;
        [SerializeField] private bool _ignoreDragWhenStartedOverScrollRect = true;

        private Vector2 _pointerOffset;
        private bool _dragAllowed;

        private void Awake()
        {
            if (_targetRect == null)
                _targetRect = transform as RectTransform;

            if (_targetCanvas == null)
                _targetCanvas = GetComponentInParent<Canvas>();
        }

        public void Configure(RectTransform targetRect, Canvas targetCanvas)
        {
            _targetRect = targetRect;
            _targetCanvas = targetCanvas;
        }

        public void SetIgnoreDragWhenStartedOverScrollRect(bool ignore)
        {
            _ignoreDragWhenStartedOverScrollRect = ignore;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            BeginDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            ContinueDrag(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            EndDrag(eventData);
        }

        public void BeginDrag(PointerEventData eventData)
        {
            if (_targetRect == null || _targetCanvas == null)
            {
                _dragAllowed = false;
                return;
            }

            if (_ignoreDragWhenStartedOverScrollRect && StartedInsideNestedScrollRect(eventData))
            {
                _dragAllowed = false;
                return;
            }

            RectTransform canvasRect = _targetCanvas.transform as RectTransform;
            if (canvasRect == null)
            {
                _dragAllowed = false;
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPointerPosition);

            _pointerOffset = _targetRect.anchoredPosition - localPointerPosition;
            _dragAllowed = true;
        }

        public void ContinueDrag(PointerEventData eventData)
        {
            if (!_dragAllowed || _targetRect == null || _targetCanvas == null)
                return;

            RectTransform canvasRect = _targetCanvas.transform as RectTransform;
            if (canvasRect == null)
                return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPointerPosition))
            {
                _targetRect.anchoredPosition = localPointerPosition + _pointerOffset;
            }
        }

        public void EndDrag(PointerEventData eventData)
        {
            _dragAllowed = false;
        }

        private bool StartedInsideNestedScrollRect(PointerEventData eventData)
        {
            if (eventData.pointerPressRaycast.gameObject == null)
                return false;

            ScrollRect scrollRect = eventData.pointerPressRaycast.gameObject.GetComponentInParent<ScrollRect>();
            if (scrollRect == null)
                return false;

            return _targetRect == null || scrollRect.transform != _targetRect;
        }
    }
}
