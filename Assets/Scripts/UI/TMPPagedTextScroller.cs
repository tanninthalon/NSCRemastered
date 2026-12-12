using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NSC.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TMPPagedTextScroller : MonoBehaviour, IScrollHandler
    {
        private TextMeshProUGUI _text;

        private void Awake()
        {
            _text = GetComponent<TextMeshProUGUI>();
            _text.overflowMode = TextOverflowModes.Page;
            _text.pageToDisplay = 1;
        }

        private void OnEnable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(HandleTextChanged);
            ResetToFirstPage();
        }

        private void OnDisable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(HandleTextChanged);
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (_text == null || Mathf.Abs(eventData.scrollDelta.y) < 0.001f)
                return;

            _text.ForceMeshUpdate();
            int pageCount = Mathf.Max(1, _text.textInfo.pageCount);
            int direction = eventData.scrollDelta.y < 0f ? 1 : -1;
            int nextPage = Mathf.Clamp(_text.pageToDisplay + direction, 1, pageCount);

            if (nextPage == _text.pageToDisplay)
                return;

            _text.pageToDisplay = nextPage;
            eventData.Use();
        }

        public void ResetToFirstPage()
        {
            if (_text == null)
                _text = GetComponent<TextMeshProUGUI>();

            if (_text.pageToDisplay != 1)
                _text.pageToDisplay = 1;
        }

        private void HandleTextChanged(Object changedObject)
        {
            if (changedObject == _text)
                ResetToFirstPage();
        }
    }
}
