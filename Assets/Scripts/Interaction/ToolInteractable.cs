using System.Collections.Generic;
using UnityEngine;
using NSC.Tools;
using NSC.Inventory;
using NSC.UI.Dialogue;
using NSC.UI.Popup;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NSC.Interaction
{
    /// <summary>
    /// A tool-sensitive interactable. Holds a list of ToolBehaviorEntry items.
    /// When clicked:
    ///   - If a tool IS equipped: finds the matching behavior and executes it.
    ///   - If NO tool is equipped: executes a matching bare-hand behavior, if authored.
    /// Behavior execution itself lives in <see cref="ToolBehaviorExecutor"/>.
    /// </summary>
    public class ToolInteractable : Interactable
    {
        private const string RequirementFeedbackColor = "#FFD54A";

        [Header("Tool Behaviors")]
        [Tooltip("Add one entry per tool this object should respond to.")]
        [SerializeField] private List<ToolBehaviorEntry> _behaviors = new List<ToolBehaviorEntry>();

        // Runtime-only: after this target accepts a compatible tool, wrong-tool
        // clicks should not keep repeating the requirement prompt.
        private bool _hasExecutedToolBehavior;

        /// <summary>
        /// Used by the click dispatcher to choose between this component and a
        /// sibling ZoomInteractable when the player's hands are empty.
        /// </summary>
        public bool HasBareHandBehavior()
        {
            for (int i = 0; i < _behaviors.Count; i++)
            {
                ToolBehaviorEntry behavior = _behaviors[i];
                if (behavior != null
                    && behavior.RequiredTool == ToolType.None
                    && behavior.RequiredItem == null
                    && string.IsNullOrEmpty(behavior.RequiredItemID))
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnInteract()
        {
            ToolType heldTool = ToolManager.Instance != null
                ? ToolManager.Instance.HeldTool()
                : ToolType.None;

            ItemSO heldItem = ToolManager.Instance != null
                ? ToolManager.Instance.HeldItem()
                : null;

            string heldItemName = heldItem != null ? heldItem.DisplayName : "None";
            Debug.Log($"[ToolInteractable] Clicked '{gameObject.name}'. Held Tool: {heldTool}, Held Item: {heldItemName}");

            List<ToolBehaviorEntry> matchingEntries = FindMatchingEntries(heldTool, heldItem);

            if (heldTool == ToolType.None && heldItem == null && matchingEntries.Count == 0)
            {
                Debug.Log($"[ToolInteractable] No tool held on '{gameObject.name}' and no bare-hand behavior exists. Invoking authored action.");
                base.OnInteract();
                return;
            }

            if (matchingEntries.Count == 0)
            {
                string heldThing = heldTool == ToolType.CustomItem && heldItem != null
                    ? heldItem.DisplayName
                    : heldTool.ToString();
                Debug.Log($"[ToolInteractable] No behavior defined for '{heldThing}' on '{gameObject.name}'. Ignoring interaction.");
                if (!_hasExecutedToolBehavior)
                    ShowRequirementFeedback(heldThing);

                return;
            }

            bool executedAnyBehavior = false;

            for (int i = 0; i < matchingEntries.Count; i++)
            {
                ToolBehaviorEntry entry = matchingEntries[i];
                if (ToolBehaviorExecutor.IsFired(entry, confirm: false))
                {
                    string heldThing = heldTool == ToolType.None
                        ? "bare hand"
                        : (heldTool != ToolType.CustomItem ? heldTool.ToString() : heldItem?.DisplayName ?? "item");
                    Debug.Log($"[ToolInteractable] Behavior for '{heldThing}' on '{gameObject.name}' already fired (OneShot).");
                    continue;
                }

                ToolBehaviorExecutor.ExecuteBehavior(gameObject, entry);
                executedAnyBehavior = true;
                _hasExecutedToolBehavior = true;

                ApplyPostUseEquipmentPolicy(heldTool, heldItem, entry);

                ToolBehaviorExecutor.MarkFired(entry, confirm: false);
            }

            if (!executedAnyBehavior)
            {
                Debug.Log($"[ToolInteractable] All matching behaviors on '{gameObject.name}' were already consumed by OneShot.");
            }
        }

        /// <summary>
        /// Applies the post-use equipment policy: consumes the required item when configured,
        /// otherwise auto-unequips the held tool/item after a successful use.
        /// </summary>
        private void ApplyPostUseEquipmentPolicy(ToolType heldTool, ItemSO heldItem, ToolBehaviorEntry entry)
        {
            if (heldItem != null && entry.ConsumeRequiredItemOnUse)
            {
                Debug.Log($"[ToolInteractable] Consuming required item '{heldItem.ItemID}' because ConsumeRequiredItemOnUse is active.");
                if (InventoryManager.Instance != null)
                {
                    InventoryManager.Instance.RemoveItem(heldItem.ItemID);
                }
                else if (ToolManager.Instance != null)
                {
                    ToolManager.Instance.UnequipItem();
                }
            }
            else if (ToolManager.Instance != null && ToolManager.Instance.ShouldUnequipAfterSuccessfulToolUse())
            {
                if (heldItem != null)
                {
                    Debug.Log($"[ToolInteractable] Unequipping item '{heldItem.ItemID}' after use on '{gameObject.name}'.");
                    ToolManager.Instance.UnequipItem();
                }
                else if (heldTool != ToolType.None)
                {
                    Debug.Log($"[ToolInteractable] Unequipping tool '{heldTool}' after use on '{gameObject.name}'.");
                    ToolManager.Instance.UnequipTool();
                }
            }
        }

        private List<ToolBehaviorEntry> FindMatchingEntries(ToolType heldTool, ItemSO heldItem)
        {
            List<ToolBehaviorEntry> matches = new List<ToolBehaviorEntry>();

            if (heldTool != ToolType.None && heldTool != ToolType.CustomItem)
            {
                for (int i = 0; i < _behaviors.Count; i++)
                {
                    ToolBehaviorEntry behavior = _behaviors[i];
                    if (behavior != null && behavior.RequiredTool == heldTool)
                        matches.Add(behavior);
                }
            }
            else if (heldTool == ToolType.CustomItem && heldItem != null)
            {
                for (int i = 0; i < _behaviors.Count; i++)
                {
                    ToolBehaviorEntry behavior = _behaviors[i];
                    if (behavior == null || behavior.RequiredTool != ToolType.CustomItem)
                        continue;

                    if (behavior.RequiredItem != null && behavior.RequiredItem.ItemID == heldItem.ItemID)
                    {
                        matches.Add(behavior);
                        continue;
                    }

                    if (!string.IsNullOrEmpty(behavior.RequiredItemID) && behavior.RequiredItemID == heldItem.ItemID)
                        matches.Add(behavior);
                }
            }

            if (heldTool == ToolType.None && heldItem == null)
            {
                for (int i = 0; i < _behaviors.Count; i++)
                {
                    ToolBehaviorEntry behavior = _behaviors[i];
                    if (behavior != null
                        && behavior.RequiredTool == ToolType.None
                        && behavior.RequiredItem == null
                        && string.IsNullOrEmpty(behavior.RequiredItemID))
                    {
                        matches.Add(behavior);
                    }
                }
            }

            return matches;
        }

        /// <summary>
        /// Runs authored interaction callbacks without entering inspection mode.
        /// Tool-sensitive targets are action surfaces, not camera focus targets.
        /// </summary>
        private void InvokeInteractionEvent()
        {
            OnInteractEvent?.Invoke();
            DialogueSequenceClickTarget.NotifyTargets(gameObject);
        }

        private void ShowRequirementFeedback(string heldThing)
        {
            if (_behaviors.Count == 0 || PopupManager.Instance == null)
                return;

            var requirements = new HashSet<string>();
            bool supportsEmptyHand = false;

            for (int i = 0; i < _behaviors.Count; i++)
            {
                ToolBehaviorEntry behavior = _behaviors[i];
                if (behavior == null)
                    continue;

                if (behavior.RequiredTool == ToolType.None)
                {
                    supportsEmptyHand = true;
                    continue;
                }

                if (behavior.RequiredTool == ToolType.CustomItem)
                {
                    string itemName = behavior.RequiredItem != null
                        ? behavior.RequiredItem.DisplayName
                        : behavior.RequiredItemID;

                    requirements.Add(string.IsNullOrWhiteSpace(itemName) ? "a required item" : itemName);
                    continue;
                }

                requirements.Add(behavior.RequiredTool.ToString());
            }

            string message;
            if (requirements.Count > 0)
                message = $"{heldThing} cannot be used here. Requires: {System.String.Join(" or ", requirements)}.";
            else if (supportsEmptyHand)
                message = $"Put away {heldThing} to interact here.";
            else
                return;

            PopupManager.Instance.ShowTextPopupAtCursor(
                $"<color={RequirementFeedbackColor}>{message}</color>",
                new Vector2(16f, -16f),
                closeExistingInPlacement: true,
                duration: 2f);
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            for (int i = 0; i < _behaviors.Count; i++)
            {
                ToolBehaviorEntry behavior = _behaviors[i];
                if (behavior == null)
                    continue;

                DrawBehaviorTarget(behavior.StateVariant, new Color(1f, 0.85f, 0.2f, 1f), $"State Variant {i + 1}");

                for (int enableIndex = 0; enableIndex < behavior.ObjectsToEnable.Count; enableIndex++)
                {
                    DrawBehaviorTarget(behavior.ObjectsToEnable[enableIndex], new Color(0.2f, 1f, 0.35f, 1f), $"Enable {i + 1}");
                }

                for (int disableIndex = 0; disableIndex < behavior.ObjectsToDisable.Count; disableIndex++)
                {
                    DrawBehaviorTarget(behavior.ObjectsToDisable[disableIndex], new Color(1f, 0.25f, 0.25f, 1f), $"Disable {i + 1}");
                }

                if ((behavior.Actions & BehaviorType.ShowDialogue) != 0)
                    DrawPopupPreview(behavior, true, i + 1);

                if ((behavior.Actions & BehaviorType.ShowTextPopup) != 0)
                    DrawPopupPreview(behavior, false, i + 1);
            }
        }

        private void DrawBehaviorTarget(GameObject target, Color color, string label)
        {
            if (target == null)
                return;

            Gizmos.color = color;
            Gizmos.DrawLine(transform.position, target.transform.position);
            Gizmos.DrawWireSphere(target.transform.position, 0.09f);

#if UNITY_EDITOR
            Handles.color = color;
            Handles.Label(target.transform.position + Vector3.up * 0.12f, label);
#endif
        }

        private void DrawPopupPreview(ToolBehaviorEntry behavior, bool isDialogue, int behaviorIndex)
        {
            PopupManager popupManager = PopupManager.Instance;
            if (popupManager == null)
                return;

            PopupPlacement placement = behavior.UseExactPopupPosition
                ? PopupPlacement.Custom
                : behavior.PopupAnchorPlacement;

            if (placement == PopupPlacement.Cursor)
                return;

            Vector2 previewOffset = behavior.UseExactPopupPosition
                ? behavior.ExactAnchoredPosition
                : behavior.PopupAnchoredOffset;

            if (!popupManager.TryGetPreviewWorldPosition(placement, previewOffset, out Vector3 worldPosition))
                return;

            Color color = isDialogue
                ? new Color(0.95f, 0.35f, 1f, 1f)
                : new Color(0.45f, 0.75f, 1f, 1f);

            string label = isDialogue
                ? $"Dialogue Popup {behaviorIndex}"
                : $"Text Popup {behaviorIndex}";

            Gizmos.color = color;
            Gizmos.DrawLine(transform.position, worldPosition);
            Gizmos.DrawWireCube(worldPosition, Vector3.one * 0.14f);

#if UNITY_EDITOR
            Handles.color = color;
            Handles.Label(worldPosition + Vector3.up * 0.12f, label);
#endif
        }
    }
}
