using System.Collections.Generic;
using UnityEngine;
using NSC.Tools;
using NSC.UI.Report;
using NSC.Inventory;
using NSC.UI.Popup;
using NSC.Investigation;

namespace NSC.Interaction
{
    [System.Serializable]
    public class InvestigationPointChangeEntry
    {
        [Tooltip("Which investigation score category to change.")]
        public InvestigationPointCategory Category = InvestigationPointCategory.Completion;

        [Tooltip("How much to add or subtract from the chosen investigation score category.")]
        public int ScoreChange = 0;
    }

    [System.Flags]
    public enum BehaviorType
    {
        SwitchState     = 1 << 0,  // Swap this object out for a variant
        UpdateReport    = 1 << 1,  // Collect a ClueData into the report
        GiveItem        = 1 << 2,  // Add an item to inventory
        ConsumeItem     = 1 << 3,  // Remove an item from inventory
        ToggleObjects   = 1 << 4,  // Enable/disable lists of GameObjects
        CompleteQuest   = 1 << 5,  // Mark a quest complete by QuestID
        ShowDialogue    = 1 << 6,  // Spawn a dialogue popup from a string
        ShowTextPopup   = 1 << 7,  // Spawn a small text-only popup
        ChangeInvestigationPoints = 1 << 8, // Adjust investigation score
        ShowMeasuredData = 1 << 9, // Show a persistent clickable data popup; clicking it collects ClueToCollect
    }

    [System.Serializable]
    public class ToolBehaviorEntry
    {
        [Header("Requirements")]
        [Tooltip("The tool required for this behavior. Use CustomItem when requiring an inventory item, or None for empty-hand behavior.")]
        public ToolType RequiredTool;

        [Tooltip("The item required for this behavior when RequiredTool is CustomItem.")]
        public ItemSO RequiredItem;

        [Tooltip("Alternatively, require an item by its string ID (if RequiredItem asset is not set).")]
        public string RequiredItemID;

        [Tooltip("If true, the required item will be consumed (removed from inventory and unequipped) automatically when this behavior runs.")]
        public bool ConsumeRequiredItemOnUse;

        [Header("Actions")]
        [Tooltip("Tick all behaviors that should execute when clicked with this tool/item.")]
        public BehaviorType Actions;

        [Header("State Switch")]
        [Tooltip("The GameObject to activate when switching state. This object will be deactivated. Leave null to skip.")]
        public GameObject StateVariant;

        [Header("Report")]
        [Tooltip("The clue to collect into the report. Leave null to skip.")]
        public ClueData ClueToCollect;

        [Header("Inventory")]
        [Tooltip("The item to add to inventory when GiveItem is ticked.")]
        public ItemSO ItemToGive;

        [Tooltip("The item ID to remove from inventory when ConsumeItem is ticked.")]
        public string ItemIDToConsume;

        [Header("Quest")]
        [Tooltip("Quest ID to mark complete when CompleteQuest is ticked.")]
        public string QuestIDToComplete;

        [Header("Investigation Points")]
        [Tooltip("Which investigation score category to change when ChangeInvestigationPoints is ticked.")]
        public InvestigationPointCategory InvestigationPointCategory = InvestigationPointCategory.Completion;

        [Tooltip("How much to add or subtract from the chosen investigation score category.")]
        public int InvestigationPointChange = 0;

        [Tooltip("Optional extra score changes to apply alongside the legacy single category above.")]
        public List<InvestigationPointChangeEntry> InvestigationPointChanges = new List<InvestigationPointChangeEntry>();

        [Header("Popup")]
        [Tooltip("Formatted dialogue text to play. Supports commands like #(0.1), $, %, @, !, >, and ^(0.03).")]
        [TextArea(3, 8)]
        public string DialogueText;

        [Tooltip("Body text to show when ShowTextPopup is ticked.")]
        [TextArea(2, 5)]
        public string TextPopupBody;

        [Tooltip("How long the text popup stays visible. Use -1 to keep the prefab default.")]
        public float TextPopupDuration = -1f;

        [Tooltip("Named anchor placement used when exact position is off. Choose Cursor to anchor the popup to the current mouse position.")]
        public PopupPlacement PopupAnchorPlacement = PopupPlacement.Center;

        [Tooltip("Extra X/Y offset from the chosen anchor placement. When using Cursor, this is the offset from the cursor anchor.")]
        public Vector2 PopupAnchoredOffset = Vector2.zero;

        [Tooltip("If enabled, the popup uses ExactAnchoredPosition instead of PopupPlacement + PopupAnchoredOffset.")]
        public bool UseExactPopupPosition = false;

        [Tooltip("Exact anchored position to use when UseExactPopupPosition is enabled.")]
        public Vector2 ExactAnchoredPosition = Vector2.zero;

        [Header("Object Toggle")]
        [Tooltip("Objects to activate when this behavior fires.")]
        public List<GameObject> ObjectsToEnable = new List<GameObject>();

        [Tooltip("Objects to deactivate when this behavior fires.")]
        public List<GameObject> ObjectsToDisable = new List<GameObject>();

        [Header("Settings")]
        [Tooltip("If true, this behavior can only fire once per game session.")]
        public bool OneShot = false;

        [Tooltip("Optional shared session key for linked OneShot behaviors. Use the same value on multiple hitboxes if firing one should disable all of them for this session.")]
        public string OneShotSharedKey;

        [Header("Measured Data Confirm")]
        [Tooltip("Text popup shown after the measured data is confirmed and written to the report. Leave empty for no cue.")]
        public string ConfirmCueText;

        [Tooltip("Placement anchor for the confirm cue popup shown after the data is committed.")]
        public PopupPlacement ConfirmCuePlacement = PopupPlacement.Center;

        [Tooltip("Offset from ConfirmCuePlacement for the confirm cue popup.")]
        public Vector2 ConfirmCueOffset = new Vector2(-900f, 390f);

        [Tooltip("If true, the measured data can only be committed to the report once per session.")]
        public bool ConfirmOneShot = true;

        [Tooltip("Optional shared session key for linked ConfirmOneShot behaviors. Use the same value on multiple hitboxes so committing one prevents commits on all of them.")]
        public string ConfirmOneShotSharedKey;

        /// <summary>Runtime-only flag. Not serialized.</summary>
        [System.NonSerialized]
        public bool HasFired = false;

        /// <summary>Runtime-only flag. Not serialized.</summary>
        [System.NonSerialized]
        public bool ConfirmHasFired = false;
    }
}
