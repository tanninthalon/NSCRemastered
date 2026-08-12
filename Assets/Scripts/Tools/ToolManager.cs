using System;
using UnityEngine;
using NSC.Inventory;
using NSC.UI.Popup;

namespace NSC.Tools
{
    /// <summary>
    /// Manages the player's currently equipped tool.
    /// Only one tool can be held at a time.
    /// Equipping a new tool automatically unequips the previous one.
    /// </summary>
    public class ToolManager : MonoBehaviour
    {
        // ─── Singleton ────────────────────────────────────────────────────────────
        public static ToolManager Instance { get; private set; }

        // ─── Events ───────────────────────────────────────────────────────────────

        /// <summary>
        /// Fired whenever the equipped tool changes.
        /// Args: (previousTool, newTool)
        /// </summary>
        public event Action<ToolType, ToolType> OnToolChanged;

        /// <summary>
        /// Fired whenever the equipped inventory item changes.
        /// Args: (previousItem, newItem)
        /// </summary>
        public event Action<ItemSO, ItemSO> OnItemChanged;

        // ─── Private State ────────────────────────────────────────────────────────
        private ToolType _currentTool = ToolType.None;
        private ItemSO _currentItem = null;
        private InventoryManager _inventoryManager;

        [Header("Equipped Item Popup")]
        [SerializeField] private bool _showEquippedItemPopup = true;
        [SerializeField] private PopupPlacement _equippedItemPopupPlacement = PopupPlacement.BottomCenter;
        [SerializeField] private Vector2 _equippedItemPopupOffset = Vector2.zero;
        [SerializeField] private float _equippedItemPopupDuration = -1f;

        [Header("Use Behavior")]
        [SerializeField] private bool _unequipAfterSuccessfulToolUse = true;

        // ─── Unity Lifecycle ──────────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            BindInventoryManager();
        }

        private void OnDestroy()
        {
            UnbindInventoryManager();

            if (Instance == this)
                Instance = null;
        }

        // ─── Public API ───────────────────────────────────────────────────────────

        /// <summary>
        /// Returns the ToolType of the tool currently being held.
        /// Returns ToolType.None if nothing is equipped.
        /// </summary>
        public ToolType HeldTool()
        {
            return _currentTool;
        }

        /// <summary>
        /// Returns the ItemSO currently being held, or null.
        /// </summary>
        public ItemSO HeldItem()
        {
            return _currentItem;
        }

        /// <summary>
        /// Returns true if the player is currently holding the specified tool.
        /// </summary>
        /// <param name="tool">The tool to check against.</param>
        public bool IsHolding(ToolType tool)
        {
            return _currentTool == tool;
        }

        /// <summary>
        /// Returns true if the player is currently holding an item with the specified ID.
        /// </summary>
        public bool IsHoldingItem(string itemID)
        {
            return _currentItem != null && _currentItem.ItemID == itemID;
        }

        public bool ShouldUnequipAfterSuccessfulToolUse()
        {
            return _unequipAfterSuccessfulToolUse;
        }

        /// <summary>
        /// Equips the given tool.
        /// If a different tool is already equipped, it is automatically unequipped first.
        /// Equipping ToolType.None has no effect — use UnequipTool() to clear the slot.
        /// </summary>
        /// <param name="tool">The tool to equip.</param>
        public void EquipTool(ToolType tool)
        {
            if (tool == ToolType.None)
            {
                Debug.LogWarning("[ToolManager] EquipTool called with ToolType.None. Use UnequipTool() to clear the equipped slot.");
                return;
            }

            if (tool == ToolType.CustomItem)
            {
                Debug.LogWarning("[ToolManager] EquipTool called with ToolType.CustomItem. Use EquipItem() instead.");
                return;
            }

            ItemSO prevItem = _currentItem;
            if (_currentItem != null)
            {
                _currentItem = null;
            }

            if (_currentTool == tool)
            {
                Debug.Log($"[ToolManager] {tool} is already equipped.");
                return;
            }

            ToolType previous = _currentTool;
            _currentTool = tool;

            Debug.Log($"[ToolManager] Equipped tool: {_currentTool} (was: {previous})");
            OnToolChanged?.Invoke(previous, _currentTool);
            if (prevItem != null)
            {
                OnItemChanged?.Invoke(prevItem, null);
            }

            ShowEquippedToolPopup(_currentTool);
        }

        /// <summary>
        /// Unequips the currently held tool, setting the slot to ToolType.None.
        /// </summary>
        public void UnequipTool()
        {
            if (_currentTool == ToolType.None)
            {
                Debug.Log("[ToolManager] No tool is currently equipped.");
                return;
            }

            ToolType previous = _currentTool;
            _currentTool = ToolType.None;

            Debug.Log($"[ToolManager] Unequipped: {previous}");
            OnToolChanged?.Invoke(previous, _currentTool);
        }

        /// <summary>
        /// Toggle equip/unequip for a tool by its int index.
        /// Wire this directly to a Button's OnClick() in the Inspector.
        /// Pass the integer value of the ToolType enum (e.g. 1 = Hammer, 2 = Key).
        /// </summary>
        /// <param name="toolIndex">Integer value of the ToolType enum.</param>
        public void ToggleTool(int toolIndex)
        {
            ToolType tool = (ToolType)toolIndex;

            if (IsHolding(tool))
                UnequipTool();
            else
                EquipTool(tool);
        }

        // ─── Item Equipping ───────────────────────────────────────────────────────

        /// <summary>
        /// Equips the given custom item. Automatically unequips any tool.
        /// </summary>
        public void EquipItem(ItemSO item)
        {
            if (item == null)
            {
                Debug.LogWarning("[ToolManager] EquipItem called with null item.");
                return;
            }

            Debug.Log($"[ToolManager] EquipItem called for '{item.DisplayName}' ({item.ItemID}).");

            ItemSO previous = _currentItem;
            _currentItem = item;

            ToolType prevTool = _currentTool;
            _currentTool = ToolType.CustomItem;

            Debug.Log($"[ToolManager] Equipped item: {_currentItem.DisplayName} ({_currentItem.ItemID}) (was: {(previous != null ? previous.DisplayName : "None")})");
            
            OnItemChanged?.Invoke(previous, _currentItem);
            if (prevTool != ToolType.CustomItem)
            {
                OnToolChanged?.Invoke(prevTool, ToolType.CustomItem);
            }

            ShowEquippedItemPopup(_currentItem);
        }

        /// <summary>
        /// Unequips the currently held item.
        /// </summary>
        public void UnequipItem()
        {
            if (_currentItem == null) return;

            ItemSO previous = _currentItem;
            _currentItem = null;

            ToolType prevTool = _currentTool;
            _currentTool = ToolType.None;

            Debug.Log($"[ToolManager] Unequipped item: {previous.DisplayName}");
            
            OnItemChanged?.Invoke(previous, null);
            if (prevTool == ToolType.CustomItem)
            {
                OnToolChanged?.Invoke(prevTool, ToolType.None);
            }
        }

        /// <summary>
        /// Toggle equip/unequip of an item.
        /// </summary>
        public void ToggleItem(ItemSO item)
        {
            if (item == null)
            {
                Debug.LogWarning("[ToolManager] ToggleItem called with null item.");
                return;
            }

            Debug.Log($"[ToolManager] ToggleItem called for '{item.DisplayName}' ({item.ItemID}).");

            if (_currentItem != null && _currentItem.ItemID == item.ItemID)
            {
                UnequipItem();
            }
            else
            {
                EquipItem(item);
            }
        }

        private void ShowEquippedItemPopup(ItemSO item)
        {
            if (!_showEquippedItemPopup)
            {
                Debug.Log("[ToolManager] Equipped item popup is disabled on ToolManager.");
                return;
            }

            if (item == null)
            {
                Debug.LogWarning("[ToolManager] Tried to show equipped item popup, but item was null.");
                return;
            }

            if (PopupManager.Instance == null)
            {
                Debug.LogWarning($"[ToolManager] Tried to show equipped item popup for '{item.DisplayName}', but PopupManager.Instance is null.");
                return;
            }

            Debug.Log(
                $"[ToolManager] Showing equipped item popup for '{item.DisplayName}' " +
                $"at placement '{_equippedItemPopupPlacement}' with offset {_equippedItemPopupOffset} and duration {_equippedItemPopupDuration}.");

            PopupManager.Instance.ShowItemEquippedPopup(
                item.DisplayName,
                _equippedItemPopupPlacement,
                _equippedItemPopupOffset,
                closeExistingInPlacement: true,
                duration: _equippedItemPopupDuration);
        }

        private void BindInventoryManager()
        {
            if (_inventoryManager == InventoryManager.Instance)
                return;

            UnbindInventoryManager();

            _inventoryManager = InventoryManager.Instance;
            if (_inventoryManager != null)
                _inventoryManager.OnItemRemoved += HandleInventoryItemRemoved;
        }

        private void UnbindInventoryManager()
        {
            if (_inventoryManager != null)
                _inventoryManager.OnItemRemoved -= HandleInventoryItemRemoved;

            _inventoryManager = null;
        }

        private void HandleInventoryItemRemoved(string itemID)
        {
            if (_currentItem == null || string.IsNullOrEmpty(itemID))
                return;

            if (string.Equals(_currentItem.ItemID, itemID, StringComparison.Ordinal))
                UnequipItem();
        }

        private void ShowEquippedToolPopup(ToolType tool)
        {
            if (!_showEquippedItemPopup)
            {
                Debug.Log("[ToolManager] Equipped item/tool popup is disabled on ToolManager.");
                return;
            }

            if (tool == ToolType.None || tool == ToolType.CustomItem)
            {
                Debug.Log($"[ToolManager] Skipping equipped tool popup for tool '{tool}'.");
                return;
            }

            if (PopupManager.Instance == null)
            {
                Debug.LogWarning($"[ToolManager] Tried to show equipped tool popup for '{tool}', but PopupManager.Instance is null.");
                return;
            }

            Debug.Log(
                $"[ToolManager] Showing equipped tool popup for '{tool}' " +
                $"at placement '{_equippedItemPopupPlacement}' with offset {_equippedItemPopupOffset} and duration {_equippedItemPopupDuration}.");

            PopupManager.Instance.ShowItemEquippedPopup(
                tool.ToString(),
                _equippedItemPopupPlacement,
                _equippedItemPopupOffset,
                closeExistingInPlacement: true,
                duration: _equippedItemPopupDuration);
        }
    }
}
