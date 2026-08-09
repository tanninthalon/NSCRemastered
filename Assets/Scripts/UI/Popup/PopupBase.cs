using UnityEngine;
using System;

namespace NSC.UI.Popup
{
    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        public PopupManager Manager { get; private set; }
        public PopupPlacement Placement { get; private set; }
        public bool IsVisible { get; private set; }
        public event Action<PopupBase> Hidden;

        private bool _destroyOnHide;

        protected CanvasGroup CanvasGroup => _canvasGroup;

        protected virtual void Awake()
        {
            if (_canvasGroup == null)
                _canvasGroup = GetComponent<CanvasGroup>();

            if (_canvasGroup == null)
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        internal void InternalShow(
            PopupManager manager,
            PopupPlacement placement,
            Transform parent,
            bool destroyOnHide,
            Vector2? anchoredPositionOverride)
        {
            Manager = manager;
            Placement = placement;
            _destroyOnHide = destroyOnHide;

            transform.SetParent(parent, false);

            if (anchoredPositionOverride.HasValue && transform is RectTransform rectTransform)
                rectTransform.anchoredPosition = anchoredPositionOverride.Value;

            gameObject.SetActive(true);

            if (_canvasGroup != null)
                _canvasGroup.alpha = 1f;

            IsVisible = true;
            OnPopupShown();
        }

        internal void InternalHide(bool immediate)
        {
            if (!IsVisible)
                return;

            OnPopupHideRequested(immediate);
        }

        protected void CompleteHide()
        {
            if (!IsVisible)
                return;

            IsVisible = false;
            OnPopupHidden();
            Hidden?.Invoke(this);
            Manager?.NotifyPopupHidden(this, _destroyOnHide);
        }

        protected void RequestClose(bool immediate = false)
        {
            Manager?.ClosePopup(this, immediate);
        }

        protected virtual void OnPopupShown() { }

        protected virtual void OnPopupHideRequested(bool immediate)
        {
            CompleteHide();
        }

        protected virtual void OnPopupHidden() { }
    }
}
