using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NSC.Inventory;

namespace NSC.UI
{
    /// <summary>
    /// Attach to the inventory slot prefab.
    /// Displays a single item's icon and name inside the tool tray.
    /// Supports both standard Buttons and Toggles (via auto-detection).
    /// </summary>
    public class InventorySlotUI : MonoBehaviour
    {
        [Tooltip("Image component used to show the item's icon.")]
        [SerializeField] private Image _iconImage;

        [Tooltip("(Optional) TMP label for the item's display name.")]
        [SerializeField] private TextMeshProUGUI _nameLabel;

        [Tooltip("The Button component on this slot (optional if Toggle is used).")]
        [SerializeField] private Button _button;

        [Tooltip("The Toggle component on this slot (optional if Button is used).")]
        [SerializeField] private Toggle _toggle;

        /// <summary>The ID of the item this slot represents. Used to find and remove it.</summary>
        public string ItemID { get; private set; }

        private ItemSO _itemData;

        private void Start()
        {
            if (NSC.Tools.ToolManager.Instance != null)
            {
                NSC.Tools.ToolManager.Instance.OnItemChanged += HandleItemChanged;
                // Sync initial state
                UpdateToggleState(NSC.Tools.ToolManager.Instance.HeldItem());
            }
        }

        private void OnDestroy()
        {
            if (NSC.Tools.ToolManager.Instance != null)
            {
                NSC.Tools.ToolManager.Instance.OnItemChanged -= HandleItemChanged;
            }
        }

        /// <summary>Sets the slot's icon and label to match the given item.</summary>
        public void Initialize(ItemSO item)
        {
            if (item == null) return;

            _itemData = item;
            ItemID = item.ItemID;

            if (_iconImage != null)
            {
                _iconImage.sprite = item.Icon;
                _iconImage.enabled = item.Icon != null;
            }

            if (_nameLabel != null)
            {
                _nameLabel.text = item.DisplayName;
            }

            if (_button == null)
            {
                _button = GetComponent<Button>();
            }

            if (_button != null)
            {
                _button.onClick.RemoveAllListeners();
                _button.onClick.AddListener(HandleClick);
            }

            if (_toggle == null)
            {
                _toggle = GetComponent<Toggle>();
            }

            if (_toggle != null)
            {
                _toggle.onValueChanged.RemoveAllListeners();
                _toggle.onValueChanged.AddListener(OnToggleValueChange);

                // Auto-register with the container's ToggleGroup at runtime
                ToggleGroup parentGroup = GetComponentInParent<ToggleGroup>();
                if (parentGroup != null)
                {
                    _toggle.group = parentGroup;
                }
            }
        }

        private void HandleClick()
        {
            Debug.Log($"[InventorySlotUI] Clicked slot button for item '{ItemID}'.");
            if (_itemData != null && NSC.Tools.ToolManager.Instance != null)
            {
                Debug.Log($"[InventorySlotUI] Calling ToggleItem for '{_itemData.DisplayName}' from button click.");
                NSC.Tools.ToolManager.Instance.ToggleItem(_itemData);

                // Auto-close the Tool Tray parent panel
                InventoryUIController trayController = GetComponentInParent<InventoryUIController>();
                if (trayController != null)
                {
                    trayController.CloseTray();
                }
            }
        }

        private void OnToggleValueChange(bool isOn)
        {
            if (_itemData == null || NSC.Tools.ToolManager.Instance == null) return;

            Debug.Log($"[InventorySlotUI] Toggle changed for item '{ItemID}': {isOn}.");

            if (isOn)
            {
                if (NSC.Tools.ToolManager.Instance.HeldItem() != _itemData)
                {
                    Debug.Log($"[InventorySlotUI] Calling EquipItem for '{_itemData.DisplayName}' from toggle.");
                    NSC.Tools.ToolManager.Instance.EquipItem(_itemData);

                    // Auto-close the Tool Tray parent panel
                    InventoryUIController trayController = GetComponentInParent<InventoryUIController>();
                    if (trayController != null)
                    {
                        trayController.CloseTray();
                    }
                }
            }
            else
            {
                if (NSC.Tools.ToolManager.Instance.HeldItem() == _itemData)
                {
                    Debug.Log($"[InventorySlotUI] Calling UnequipItem for '{_itemData.DisplayName}' from toggle.");
                    NSC.Tools.ToolManager.Instance.UnequipItem();
                }
            }
        }

        private void HandleItemChanged(ItemSO previous, ItemSO next)
        {
            UpdateToggleState(next);
        }

        private void UpdateToggleState(ItemSO currentItem)
        {
            if (_toggle == null) return;

            // Temporarily disable the listener so we don't trigger circular callbacks
            _toggle.onValueChanged.RemoveListener(OnToggleValueChange);
            _toggle.isOn = (currentItem != null && currentItem.ItemID == ItemID);
            _toggle.onValueChanged.AddListener(OnToggleValueChange);
        }
    }
}
