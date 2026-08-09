using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NSC.UI.Report
{
    public class InterpretationOptionButton : MonoBehaviour, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private float _dragThreshold = 8f;

        private Action<InterpretationDefinitionSO> _onClick;
        private InterpretationDefinitionSO _interpretation;
        private NSC.UI.UIDragHandle _dragHandle;
        private Vector2 _pressPosition;
        private bool _wasDragged;

        public void SetDragHandle(NSC.UI.UIDragHandle dragHandle)
        {
            _dragHandle = dragHandle;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _pressPosition = eventData.position;
            _wasDragged = false;
        }

        public void Bind(
            InterpretationDefinitionSO interpretation,
            bool isSelected,
            Action<InterpretationDefinitionSO> onClick,
            Color selectedColor,
            Color normalColor)
        {
            _interpretation = interpretation;
            _onClick = onClick;

            if (_label != null)
            {
                _label.text = interpretation != null ? interpretation.GetResolvedTitle() : string.Empty;
                _label.color = isSelected ? selectedColor : normalColor;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_wasDragged || eventData.button != PointerEventData.InputButton.Left)
                return;

            if (_interpretation != null && _onClick != null)
                _onClick.Invoke(_interpretation);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _dragHandle?.BeginDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (!_wasDragged)
            {
                _wasDragged = Vector2.Distance(eventData.position, _pressPosition) >= _dragThreshold;
            }

            _dragHandle?.ContinueDrag(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _dragHandle?.EndDrag(eventData);
        }
    }
}
