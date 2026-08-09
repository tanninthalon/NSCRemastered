using UnityEngine;
using UnityEngine.EventSystems;

namespace NSC.UI
{
    public class UIDragProxy : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private UIDragHandle _targetDragHandle;

        public void Configure(UIDragHandle targetDragHandle)
        {
            _targetDragHandle = targetDragHandle;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _targetDragHandle?.BeginDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _targetDragHandle?.ContinueDrag(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            _targetDragHandle?.EndDrag(eventData);
        }
    }
}
