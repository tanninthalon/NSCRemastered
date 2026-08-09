using UnityEngine;

namespace NSC.Inventory
{
    /// <summary>
    /// Defines a collectible inventory item.
    /// Create via Assets → Create → NSC → Inventory → Item
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "NSC/Inventory/Item")]
    public class ItemSO : ScriptableObject
    {
        [Tooltip("Unique ID used to reference this item in code. Never change it once set!")]
        public string ItemID;

        [Tooltip("Friendly display name shown in the UI.")]
        public string DisplayName;

        [Tooltip("Icon shown in the inventory slot inside the tool tray.")]
        public Sprite Icon;

        [Tooltip("Short description of the item (optional).")]
        [TextArea(1, 3)]
        public string Description;
    }
}
