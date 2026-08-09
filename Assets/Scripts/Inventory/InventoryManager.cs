using System;
using System.Collections.Generic;
using UnityEngine;

namespace NSC.Inventory
{
    /// <summary>
    /// Manages the player's collected items at runtime.
    /// Fires events so UI can react without coupling.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        // Runtime list of held items (ordered so UI matches collection order)
        private readonly List<ItemSO> _items = new List<ItemSO>();

        /// <summary>Fired when an item is successfully added. Passes the added item.</summary>
        public event Action<ItemSO> OnItemAdded;

        /// <summary>Fired when an item is removed. Passes the removed item's ID.</summary>
        public event Action<string> OnItemRemoved;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>Adds an item to the inventory. Duplicates (same ID) are ignored.</summary>
        public void ReceiveItem(ItemSO item)
        {
            if (item == null) return;

            if (!string.IsNullOrEmpty(item.ItemID) && HasItem(item.ItemID))
            {
                Debug.Log($"[InventoryManager] Already have item '{item.ItemID}'. Ignoring.");
                return;
            }

            _items.Add(item);
            Debug.Log($"[InventoryManager] Received item: '{item.DisplayName}' ({item.ItemID})");
            OnItemAdded?.Invoke(item);
        }

        /// <summary>Removes the first item with the given ID. Does nothing if not found.</summary>
        public void RemoveItem(string itemID)
        {
            if (string.IsNullOrEmpty(itemID)) return;

            ItemSO found = _items.Find(i => i.ItemID == itemID);
            if (found == null)
            {
                Debug.LogWarning($"[InventoryManager] Cannot remove '{itemID}' — not in inventory.");
                return;
            }

            _items.Remove(found);
            Debug.Log($"[InventoryManager] Removed item: '{found.DisplayName}' ({itemID})");
            OnItemRemoved?.Invoke(itemID);
        }

        /// <summary>Returns true if an item with the given ID is currently held.</summary>
        public bool HasItem(string itemID)
        {
            if (string.IsNullOrEmpty(itemID)) return false;
            return _items.Exists(i => i.ItemID == itemID);
        }

        /// <summary>Returns a read-only snapshot of the current item list.</summary>
        public IReadOnlyList<ItemSO> GetItems() => _items.AsReadOnly();
    }
}
