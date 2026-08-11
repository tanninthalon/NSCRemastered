using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using NSC.UI.Dialogue;

namespace NSC.UI.Popup
{
    public class PopupManager : MonoBehaviour
    {
        [Serializable]
        private class PlacementAnchor
        {
            public PopupPlacement Placement;
            public Transform Anchor;
        }

        public static PopupManager Instance { get; private set; }

        [Header("Placement")]
        [SerializeField] private Transform _defaultParent;
        [SerializeField] private List<PlacementAnchor> _placementAnchors = new List<PlacementAnchor>();

        [Header("Default Popups")]
        [SerializeField] private DialogueBoxController _defaultDialoguePrefab;
        [SerializeField] private TextPopupController _defaultTextPopupPrefab;
        [SerializeField] private TextPopupController _itemEquippedPopupPrefab;

        private readonly Dictionary<PopupPlacement, PopupBase> _activeByPlacement = new Dictionary<PopupPlacement, PopupBase>();
        private readonly HashSet<PopupBase> _activePopups = new HashSet<PopupBase>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public T ShowPopup<T>(T popupPrefab, PopupPlacement placement = PopupPlacement.Center, bool closeExistingInPlacement = true)
            where T : PopupBase
        {
            return CreateAndShowPopup(popupPrefab, null, placement, null, closeExistingInPlacement);
        }

        public T ShowPopup<T>(
            T popupPrefab,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true)
            where T : PopupBase
        {
            return CreateAndShowPopup(popupPrefab, null, placement, anchoredOffset, closeExistingInPlacement);
        }

        public T ShowPopupAt<T>(
            T popupPrefab,
            Vector2 anchoredPosition,
            bool closeExistingInPlacement = false)
            where T : PopupBase
        {
            return CreateAndShowPopup(popupPrefab, null, PopupPlacement.Custom, anchoredPosition, closeExistingInPlacement);
        }

        public T ShowExistingPopup<T>(T popupInstance, PopupPlacement placement = PopupPlacement.Center, bool closeExistingInPlacement = true)
            where T : PopupBase
        {
            if (popupInstance == null) return null;

            return ShowPopupInstance(popupInstance, placement, null, closeExistingInPlacement, destroyOnHide: false);
        }

        public T ShowExistingPopup<T>(
            T popupInstance,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true)
            where T : PopupBase
        {
            if (popupInstance == null) return null;

            return ShowPopupInstance(popupInstance, placement, anchoredOffset, closeExistingInPlacement, destroyOnHide: false);
        }

        public DialogueBoxController ShowDialogue(
            string formattedText,
            PopupPlacement placement = PopupPlacement.Center,
            bool closeExistingInPlacement = true)
        {
            if (_defaultDialoguePrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowDialogue was called, but Default Dialogue Prefab is not assigned.");
                return null;
            }

            return ShowDialogue(_defaultDialoguePrefab, formattedText, placement, closeExistingInPlacement);
        }

        public DialogueBoxController ShowDialogue(
            string formattedText,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true)
        {
            if (_defaultDialoguePrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowDialogue was called, but Default Dialogue Prefab is not assigned.");
                return null;
            }

            return ShowDialogue(_defaultDialoguePrefab, formattedText, placement, anchoredOffset, closeExistingInPlacement);
        }

        public DialogueBoxController ShowDialogueAt(
            string formattedText,
            Vector2 anchoredPosition,
            bool closeExistingInPlacement = false)
        {
            if (_defaultDialoguePrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowDialogueAt was called, but Default Dialogue Prefab is not assigned.");
                return null;
            }

            return ShowDialogueAt(_defaultDialoguePrefab, formattedText, anchoredPosition, closeExistingInPlacement);
        }

        public DialogueBoxController ShowDialogueAtCursor(
            string formattedText,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = false)
        {
            if (_defaultDialoguePrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowDialogueAtCursor was called, but Default Dialogue Prefab is not assigned.");
                return null;
            }

            return ShowDialogue(_defaultDialoguePrefab, formattedText, PopupPlacement.Cursor, anchoredOffset, closeExistingInPlacement);
        }

        public DialogueBoxController ShowDialogue(
            DialogueBoxController dialoguePrefab,
            string formattedText,
            PopupPlacement placement = PopupPlacement.Center,
            bool closeExistingInPlacement = true)
        {
            return CreateAndShowPopup(
                dialoguePrefab,
                instance => instance.SetDialogue(formattedText, restartIfVisible: false),
                placement,
                null,
                closeExistingInPlacement);
        }

        public DialogueBoxController ShowDialogue(
            DialogueBoxController dialoguePrefab,
            string formattedText,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true)
        {
            return CreateAndShowPopup(
                dialoguePrefab,
                instance => instance.SetDialogue(formattedText, restartIfVisible: false),
                placement,
                anchoredOffset,
                closeExistingInPlacement);
        }

        public DialogueBoxController ShowDialogueAt(
            DialogueBoxController dialoguePrefab,
            string formattedText,
            Vector2 anchoredPosition,
            bool closeExistingInPlacement = false)
        {
            return CreateAndShowPopup(
                dialoguePrefab,
                instance => instance.SetDialogue(formattedText, restartIfVisible: false),
                PopupPlacement.Custom,
                anchoredPosition,
                closeExistingInPlacement);
        }

        public TextPopupController ShowTextPopup(
            string bodyText,
            PopupPlacement placement = PopupPlacement.Center,
            bool closeExistingInPlacement = true,
            float duration = -1f)
        {
            if (_defaultTextPopupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowTextPopup was called, but Default Text Popup Prefab is not assigned.");
                return null;
            }

            return ShowTextPopup(_defaultTextPopupPrefab, bodyText, placement, closeExistingInPlacement, duration);
        }

        public TextPopupController ShowTextPopup(
            string bodyText,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true,
            float duration = -1f)
        {
            if (_defaultTextPopupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowTextPopup was called, but Default Text Popup Prefab is not assigned.");
                return null;
            }

            return ShowTextPopup(_defaultTextPopupPrefab, bodyText, placement, anchoredOffset, closeExistingInPlacement, duration);
        }

        public TextPopupController ShowTextPopupAt(
            string bodyText,
            Vector2 anchoredPosition,
            bool closeExistingInPlacement = false,
            float duration = -1f)
        {
            if (_defaultTextPopupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowTextPopupAt was called, but Default Text Popup Prefab is not assigned.");
                return null;
            }

            return ShowTextPopupAt(_defaultTextPopupPrefab, bodyText, anchoredPosition, closeExistingInPlacement, duration);
        }

        public TextPopupController ShowTextPopupAtCursor(
            string bodyText,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = false,
            float duration = -1f)
        {
            if (_defaultTextPopupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowTextPopupAtCursor was called, but Default Text Popup Prefab is not assigned.");
                return null;
            }

            return ShowTextPopup(_defaultTextPopupPrefab, bodyText, PopupPlacement.Cursor, anchoredOffset, closeExistingInPlacement, duration);
        }

        public TextPopupController ShowMeasuredDataPopup(
            string bodyText,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            Action onConfirm)
        {
            if (_defaultTextPopupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowMeasuredDataPopup was called, but Default Text Popup Prefab is not assigned.");
                return null;
            }

            return CreateAndShowPopup(
                _defaultTextPopupPrefab,
                instance => instance.ConfigureAsMeasuredData(bodyText, onConfirm),
                placement,
                anchoredOffset,
                closeExistingInPlacement: true);
        }

        public TextPopupController ShowMeasuredDataPopupAt(
            string bodyText,
            Vector2 anchoredPosition,
            Action onConfirm)
        {
            if (_defaultTextPopupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowMeasuredDataPopupAt was called, but Default Text Popup Prefab is not assigned.");
                return null;
            }

            return CreateAndShowPopup(
                _defaultTextPopupPrefab,
                instance => instance.ConfigureAsMeasuredData(bodyText, onConfirm),
                PopupPlacement.Custom,
                anchoredPosition,
                closeExistingInPlacement: true);
        }

        public TextPopupController ShowItemEquippedPopup(
            string itemName,
            PopupPlacement placement = PopupPlacement.BottomCenter,
            bool closeExistingInPlacement = true,
            float duration = -1f)
        {
            Debug.Log(
                $"[PopupManager] ShowItemEquippedPopup called for '{itemName}' " +
                $"at placement '{placement}' with default offset and duration {duration}.");

            TextPopupController popupPrefab = _itemEquippedPopupPrefab != null
                ? _itemEquippedPopupPrefab
                : _defaultTextPopupPrefab;

            if (popupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowItemEquippedPopup was called, but no item-equipped popup prefab or default text popup prefab is assigned.");
                return null;
            }

            return ShowTextPopup(popupPrefab, itemName, placement, closeExistingInPlacement, duration);
        }

        public TextPopupController ShowItemEquippedPopup(
            string itemName,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true,
            float duration = -1f)
        {
            Debug.Log(
                $"[PopupManager] ShowItemEquippedPopup called for '{itemName}' " +
                $"at placement '{placement}' with offset {anchoredOffset} and duration {duration}.");

            TextPopupController popupPrefab = _itemEquippedPopupPrefab != null
                ? _itemEquippedPopupPrefab
                : _defaultTextPopupPrefab;

            if (popupPrefab == null)
            {
                Debug.LogWarning("[PopupManager] ShowItemEquippedPopup was called, but no item-equipped popup prefab or default text popup prefab is assigned.");
                return null;
            }

            Debug.Log(
                $"[PopupManager] Using popup prefab '{popupPrefab.name}' for equipped item popup. " +
                $"closeExistingInPlacement={closeExistingInPlacement}.");

            return ShowTextPopup(popupPrefab, itemName, placement, anchoredOffset, closeExistingInPlacement, duration);
        }

        public TextPopupController ShowTextPopup(
            TextPopupController popupPrefab,
            string bodyText,
            PopupPlacement placement = PopupPlacement.Center,
            bool closeExistingInPlacement = true,
            float duration = -1f)
        {
            return CreateAndShowPopup(
                popupPrefab,
                instance => instance.Configure(bodyText, duration, restartIfVisible: false),
                placement,
                null,
                closeExistingInPlacement);
        }

        public TextPopupController ShowTextPopup(
            TextPopupController popupPrefab,
            string bodyText,
            PopupPlacement placement,
            Vector2 anchoredOffset,
            bool closeExistingInPlacement = true,
            float duration = -1f)
        {
            return CreateAndShowPopup(
                popupPrefab,
                instance => instance.Configure(bodyText, duration, restartIfVisible: false),
                placement,
                anchoredOffset,
                closeExistingInPlacement);
        }

        public TextPopupController ShowTextPopupAt(
            TextPopupController popupPrefab,
            string bodyText,
            Vector2 anchoredPosition,
            bool closeExistingInPlacement = false,
            float duration = -1f)
        {
            return CreateAndShowPopup(
                popupPrefab,
                instance => instance.Configure(bodyText, duration, restartIfVisible: false),
                PopupPlacement.Custom,
                anchoredPosition,
                closeExistingInPlacement);
        }

        public void ClosePopup(PopupBase popup, bool immediate = false)
        {
            if (popup == null)
                return;

            popup.InternalHide(immediate);
        }

        public void ClosePlacement(PopupPlacement placement, bool immediate = false)
        {
            if (_activeByPlacement.TryGetValue(placement, out PopupBase popup) && popup != null)
                popup.InternalHide(immediate);
        }

        public void CloseAll(bool immediate = false)
        {
            var active = new List<PopupBase>(_activePopups);
            foreach (PopupBase popup in active)
            {
                if (popup != null)
                    popup.InternalHide(immediate);
            }
        }

        internal void NotifyPopupHidden(PopupBase popup, bool destroyOnHide)
        {
            if (popup == null)
                return;

            _activePopups.Remove(popup);

            if (_activeByPlacement.TryGetValue(popup.Placement, out PopupBase activeInPlacement) && activeInPlacement == popup)
                _activeByPlacement.Remove(popup.Placement);

            if (destroyOnHide)
            {
                Destroy(popup.gameObject);
            }
            else
            {
                popup.gameObject.SetActive(false);
            }
        }

        private T ShowPopupInstance<T>(
            T popup,
            PopupPlacement placement,
            Vector2? anchoredPositionOverride,
            bool closeExistingInPlacement,
            bool destroyOnHide)
            where T : PopupBase
        {
            if (popup == null)
                return null;

            if (closeExistingInPlacement)
                ClosePlacement(placement, immediate: true);

            Transform parent = ResolveParent(placement);
            Vector2? resolvedAnchoredPosition = ResolveAnchoredPosition(placement, parent, anchoredPositionOverride);

            Debug.Log(
                $"[PopupManager] Showing popup instance '{popup.name}' in placement '{placement}'. " +
                $"Parent='{(parent != null ? parent.name : "null")}', " +
                $"RequestedPosition={(anchoredPositionOverride.HasValue ? anchoredPositionOverride.Value.ToString() : "none")}, " +
                $"ResolvedPosition={(resolvedAnchoredPosition.HasValue ? resolvedAnchoredPosition.Value.ToString() : "none")}.");

            _activeByPlacement[placement] = popup;
            _activePopups.Add(popup);
            popup.InternalShow(this, placement, parent, destroyOnHide, resolvedAnchoredPosition);
            return popup;
        }

        private T CreateAndShowPopup<T>(
            T popupPrefab,
            Action<T> configure,
            PopupPlacement placement,
            Vector2? anchoredPositionOverride,
            bool closeExistingInPlacement)
            where T : PopupBase
        {
            if (popupPrefab == null)
                return null;

            T instance = Instantiate(popupPrefab);
            configure?.Invoke(instance);
            return ShowPopupInstance(instance, placement, anchoredPositionOverride, closeExistingInPlacement, destroyOnHide: true);
        }

        private Transform ResolveParent(PopupPlacement placement)
        {
            for (int i = 0; i < _placementAnchors.Count; i++)
            {
                PlacementAnchor entry = _placementAnchors[i];
                if (entry != null && entry.Placement == placement && entry.Anchor != null)
                    return entry.Anchor;
            }

            return _defaultParent != null ? _defaultParent : transform;
        }

        private Vector2? ResolveAnchoredPosition(
            PopupPlacement placement,
            Transform parent,
            Vector2? anchoredPositionOverride)
        {
            if (placement != PopupPlacement.Cursor)
                return anchoredPositionOverride;

            Vector2 anchoredOffset = anchoredPositionOverride ?? Vector2.zero;

            RectTransform parentRect = parent as RectTransform;
            if (parentRect == null)
                return anchoredOffset;

            Vector2 screenPosition = ReadPointerScreenPosition();
            UnityEngine.Camera eventCamera = ResolveEventCamera(parentRect);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPosition, eventCamera, out Vector2 localPoint))
                return localPoint + anchoredOffset;

            return anchoredOffset;
        }

        private static Vector2 ReadPointerScreenPosition()
        {
            if (Pointer.current != null)
                return Pointer.current.position.ReadValue();

            return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        }

        private static UnityEngine.Camera ResolveEventCamera(RectTransform parentRect)
        {
            Canvas canvas = parentRect.GetComponentInParent<Canvas>();
            if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                return null;

            return canvas.worldCamera;
        }

        public bool TryGetPreviewWorldPosition(
            PopupPlacement placement,
            Vector2 anchoredPositionOverride,
            out Vector3 worldPosition)
        {
            Transform parent = ResolveParent(placement);
            if (parent == null)
            {
                worldPosition = Vector3.zero;
                return false;
            }

            RectTransform rectParent = parent as RectTransform;
            if (rectParent != null)
            {
                worldPosition = rectParent.TransformPoint(anchoredPositionOverride);
                return true;
            }

            worldPosition = parent.TransformPoint(new Vector3(anchoredPositionOverride.x, anchoredPositionOverride.y, 0f));
            return true;
        }

        public Transform GetPlacementParent(PopupPlacement placement)
        {
            return ResolveParent(placement);
        }

        public Vector2 GetResolvedAnchoredPositionForPlacement(
            PopupPlacement placement,
            Transform parent,
            Vector2 anchoredPositionOverride)
        {
            Vector2? resolved = ResolveAnchoredPosition(placement, parent, anchoredPositionOverride);
            return resolved ?? anchoredPositionOverride;
        }
    }
}
