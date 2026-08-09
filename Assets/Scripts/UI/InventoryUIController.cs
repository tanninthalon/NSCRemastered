using System.Collections.Generic;
using UnityEngine;
using NSC.Inventory;

namespace NSC.UI
{
    /// <summary>
    /// Attach this directly to your Tool Tray prefab!
    /// It manages spawning and destroying inventory slots inside the tray's scroll view.
    /// </summary>
    public class InventoryUIController : MonoBehaviour
    {
        [Tooltip("The scroll content container inside the tray where item slots will be spawned.")]
        [SerializeField] private Transform _inventorySlotContainer;

        [Tooltip("The InventorySlotUI prefab to instantiate for each collected item.")]
        [SerializeField] private GameObject _inventorySlotPrefab;

        // Tracks spawned slot GameObjects keyed by item ID for easy removal
        private Dictionary<string, GameObject> _inventorySlots = new Dictionary<string, GameObject>();

        private void Start()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnItemAdded   += HandleItemAdded;
                InventoryManager.Instance.OnItemRemoved += HandleItemRemoved;

                // Spawn slots for any items that were collected before this UI was loaded
                foreach (var item in InventoryManager.Instance.GetItems())
                {
                    HandleItemAdded(item);
                }
            }
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnItemAdded   -= HandleItemAdded;
                InventoryManager.Instance.OnItemRemoved -= HandleItemRemoved;
            }
        }

        private void HandleItemAdded(ItemSO item)
        {
            if (_inventorySlotPrefab == null || _inventorySlotContainer == null)
            {
                Debug.LogWarning("[InventoryUIController] Cannot spawn inventory slot: prefab or container is not assigned.");
                return;
            }

            if (_inventorySlots.ContainsKey(item.ItemID))
                return; // Already displayed

            GameObject slotGO = Instantiate(_inventorySlotPrefab, _inventorySlotContainer);
            var slot = slotGO.GetComponent<InventorySlotUI>();
            if (slot != null) slot.Initialize(item);

            _inventorySlots[item.ItemID] = slotGO;
            Debug.Log($"[InventoryUIController] Spawned inventory slot for '{item.DisplayName}'.");
        }

        private void HandleItemRemoved(string itemID)
        {
            if (_inventorySlots.TryGetValue(itemID, out GameObject slotGO))
            {
                _inventorySlots.Remove(itemID);
                Destroy(slotGO);
                Debug.Log($"[InventoryUIController] Destroyed inventory slot for '{itemID}'.");
            }
        }

        /// <summary>
        /// Closes the Tool Tray panel, playing the configured slide animations if a UIPanelTrigger controls it.
        /// </summary>
        public void CloseTray()
        {
            // Find all UIPanelTriggers in the scene
            UIPanelTrigger[] triggers = FindObjectsOfType<UIPanelTrigger>();
            foreach (var trigger in triggers)
            {
                if (trigger.PanelPrefab != null && UIManager.Instance != null)
                {
                    // If the UIManager maps that trigger's prefab to this specific live instance:
                    if (UIManager.Instance.GetInstance(trigger.PanelPrefab) == gameObject)
                    {
                        trigger.TriggerClose();
                        return;
                    }
                }
            }

            // Fallback: If no trigger is found, close the panel instantly
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ClosePanel(gameObject);
            }
        }
    }
}
