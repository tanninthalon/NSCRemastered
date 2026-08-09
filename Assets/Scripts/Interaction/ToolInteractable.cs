using System.Collections.Generic;
using UnityEngine;
using NSC.Tools;
using NSC.UI.Report;
using NSC.Inventory;
using NSC.Quest;
using NSC.UI.Popup;
using NSC.Investigation;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NSC.Interaction
{
    /// <summary>
    /// A tool-sensitive interactable. Holds a list of ToolBehaviorEntry items.
    /// When clicked:
    ///   - If a tool IS equipped: finds the matching behavior and executes it.
    ///   - If NO tool is equipped: finds a matching bare-hand behavior or falls back to the normal interactable flow.
    /// </summary>
    public class ToolInteractable : Interactable
    {
        private static readonly HashSet<string> FiredOneShotGroups = new HashSet<string>();

        [Header("Tool Behaviors")]
        [Tooltip("Add one entry per tool this object should respond to.")]
        [SerializeField] private List<ToolBehaviorEntry> _behaviors = new List<ToolBehaviorEntry>();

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

            if (matchingEntries.Count == 0)
            {
                if (heldTool == ToolType.None && heldItem == null)
                {
                    Debug.Log($"[ToolInteractable] No bare-hand behavior on '{gameObject.name}'. Falling back to base Interactable.");
                }
                else
                {
                    string heldThing = heldTool != ToolType.None ? heldTool.ToString() : heldItem.DisplayName;
                    Debug.Log($"[ToolInteractable] No behavior defined for '{heldThing}' on '{gameObject.name}'. Falling back to base Interactable.");
                }

                base.OnInteract();
                return;
            }

            bool executedAnyBehavior = false;

            for (int i = 0; i < matchingEntries.Count; i++)
            {
                ToolBehaviorEntry entry = matchingEntries[i];
                if (IsOneShotAlreadyFired(entry))
                {
                    string heldThing = heldTool == ToolType.None
                        ? "bare hand"
                        : (heldTool != ToolType.CustomItem ? heldTool.ToString() : heldItem?.DisplayName ?? "item");
                    Debug.Log($"[ToolInteractable] Behavior for '{heldThing}' on '{gameObject.name}' already fired (OneShot).");
                    continue;
                }

                ExecuteBehavior(entry);
                executedAnyBehavior = true;

                if (heldItem != null && entry.ConsumeRequiredItemOnUse)
                {
                    Debug.Log($"[ToolInteractable] Consuming required item '{heldItem.ItemID}' because ConsumeRequiredItemOnUse is active.");
                    if (InventoryManager.Instance != null)
                        InventoryManager.Instance.RemoveItem(heldItem.ItemID);
                    if (ToolManager.Instance != null)
                        ToolManager.Instance.UnequipItem();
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

                MarkOneShotAsFired(entry);
            }

            if (!executedAnyBehavior)
            {
                Debug.Log($"[ToolInteractable] All matching behaviors on '{gameObject.name}' were already consumed by OneShot.");
            }
        }

        private void ExecuteBehavior(ToolBehaviorEntry entry)
        {
            Debug.Log($"[ToolInteractable] Executing behavior for '{entry.RequiredTool}' on '{gameObject.name}'. Actions: {entry.Actions}");

            if ((entry.Actions & BehaviorType.SwitchState) != 0)
            {
                if (entry.StateVariant != null)
                {
                    Debug.Log($"[ToolInteractable] Switching state to '{entry.StateVariant.name}'");
                    entry.StateVariant.SetActive(true);
                    gameObject.SetActive(false);
                }
                else
                {
                    Debug.LogWarning($"[ToolInteractable] SwitchState is set but StateVariant is null on '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.UpdateReport) != 0)
            {
                if (entry.ClueToCollect != null && ReportManager.Instance != null)
                {
                    Debug.Log($"[ToolInteractable] Updating report with clue '{entry.ClueToCollect.name}'");
                    ReportManager.Instance.CollectClue(entry.ClueToCollect);
                }
                else if (entry.ClueToCollect == null)
                {
                    Debug.LogWarning($"[ToolInteractable] UpdateReport is set but ClueToCollect is null on '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.GiveItem) != 0)
            {
                if (entry.ItemToGive != null && InventoryManager.Instance != null)
                {
                    Debug.Log($"[ToolInteractable] Giving item '{entry.ItemToGive.DisplayName}' to inventory.");
                    InventoryManager.Instance.ReceiveItem(entry.ItemToGive);
                }
                else if (entry.ItemToGive == null)
                {
                    Debug.LogWarning($"[ToolInteractable] GiveItem is set but ItemToGive is null on '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.ConsumeItem) != 0)
            {
                if (!string.IsNullOrEmpty(entry.ItemIDToConsume) && InventoryManager.Instance != null)
                {
                    Debug.Log($"[ToolInteractable] Consuming item '{entry.ItemIDToConsume}' from inventory.");
                    InventoryManager.Instance.RemoveItem(entry.ItemIDToConsume);
                }
                else if (string.IsNullOrEmpty(entry.ItemIDToConsume))
                {
                    Debug.LogWarning($"[ToolInteractable] ConsumeItem is set but ItemIDToConsume is empty on '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.CompleteQuest) != 0)
            {
                if (!string.IsNullOrEmpty(entry.QuestIDToComplete))
                {
                    Debug.Log($"[ToolInteractable] Completing quest '{entry.QuestIDToComplete}'.");
                    QuestManager.RequestQuestComplete(entry.QuestIDToComplete);
                }
                else
                {
                    Debug.LogWarning($"[ToolInteractable] CompleteQuest is set but QuestIDToComplete is empty on '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.ChangeInvestigationPoints) != 0)
            {
                if (InvestigationPointsManager.Instance != null)
                {
                    ApplyInvestigationPointChanges(entry);
                }
                else
                {
                    Debug.LogWarning($"[ToolInteractable] ChangeInvestigationPoints is set but no InvestigationPointsManager exists in the scene for '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.ShowDialogue) != 0)
            {
                if (PopupManager.Instance != null)
                {
                    Debug.Log($"[ToolInteractable] Showing dialogue popup on '{gameObject.name}'.");
                    ShowDialoguePopup(entry);
                }
                else
                {
                    Debug.LogWarning($"[ToolInteractable] ShowDialogue is set but no PopupManager exists in the scene for '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.ShowTextPopup) != 0)
            {
                if (PopupManager.Instance != null)
                {
                    Debug.Log($"[ToolInteractable] Showing text popup on '{gameObject.name}'.");
                    ShowTextPopup(entry);
                }
                else
                {
                    Debug.LogWarning($"[ToolInteractable] ShowTextPopup is set but no PopupManager exists in the scene for '{gameObject.name}'.");
                }
            }

            if ((entry.Actions & BehaviorType.ToggleObjects) != 0)
            {
                Debug.Log($"[ToolInteractable] Toggling {entry.ObjectsToEnable.Count} objects ON and {entry.ObjectsToDisable.Count} objects OFF.");
                foreach (var obj in entry.ObjectsToEnable)
                {
                    if (obj != null)
                        obj.SetActive(true);
                }

                foreach (var obj in entry.ObjectsToDisable)
                {
                    if (obj != null)
                        obj.SetActive(false);
                }
            }
        }

        private static void ShowDialoguePopup(ToolBehaviorEntry entry)
        {
            if (entry.UseExactPopupPosition)
            {
                PopupManager.Instance.ShowDialogueAt(entry.DialogueText, entry.ExactAnchoredPosition);
                return;
            }

            PopupManager.Instance.ShowDialogue(entry.DialogueText, entry.PopupAnchorPlacement, entry.PopupAnchoredOffset);
        }

        private static void ShowTextPopup(ToolBehaviorEntry entry)
        {
            if (entry.UseExactPopupPosition)
            {
                PopupManager.Instance.ShowTextPopupAt(entry.TextPopupBody, entry.ExactAnchoredPosition, duration: entry.TextPopupDuration);
                return;
            }

            PopupManager.Instance.ShowTextPopup(entry.TextPopupBody, entry.PopupAnchorPlacement, entry.PopupAnchoredOffset, duration: entry.TextPopupDuration);
        }

        private void ApplyInvestigationPointChanges(ToolBehaviorEntry entry)
        {
            bool appliedAnyChange = false;

            Debug.Log(
                $"[ToolInteractable] Changing investigation points on '{gameObject.name}'. " +
                $"Legacy Category: {entry.InvestigationPointCategory}, Legacy Delta: {entry.InvestigationPointChange}, " +
                $"Extra Entries: {entry.InvestigationPointChanges.Count}.");

            if (entry.InvestigationPointChange != 0 || entry.InvestigationPointChanges.Count == 0)
            {
                InvestigationPointsManager.Instance.ChangeScore(entry.InvestigationPointCategory, entry.InvestigationPointChange);
                appliedAnyChange = true;
            }

            for (int i = 0; i < entry.InvestigationPointChanges.Count; i++)
            {
                InvestigationPointChangeEntry pointChange = entry.InvestigationPointChanges[i];
                if (pointChange == null)
                    continue;

                InvestigationPointsManager.Instance.ChangeScore(pointChange.Category, pointChange.ScoreChange);
                appliedAnyChange = true;
            }

            if (!appliedAnyChange)
            {
                Debug.LogWarning($"[ToolInteractable] ChangeInvestigationPoints is set on '{gameObject.name}' but no score change values were configured.");
            }
        }

        private static bool IsOneShotAlreadyFired(ToolBehaviorEntry entry)
        {
            if (entry == null || !entry.OneShot)
                return false;

            if (entry.HasFired)
                return true;

            string sharedKey = NormalizeOneShotSharedKey(entry.OneShotSharedKey);
            return !string.IsNullOrEmpty(sharedKey) && FiredOneShotGroups.Contains(sharedKey);
        }

        private static void MarkOneShotAsFired(ToolBehaviorEntry entry)
        {
            if (entry == null || !entry.OneShot)
                return;

            entry.HasFired = true;

            string sharedKey = NormalizeOneShotSharedKey(entry.OneShotSharedKey);
            if (!string.IsNullOrEmpty(sharedKey))
                FiredOneShotGroups.Add(sharedKey);
        }

        private static string NormalizeOneShotSharedKey(string sharedKey)
        {
            return string.IsNullOrWhiteSpace(sharedKey)
                ? null
                : sharedKey.Trim();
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

            if (matches.Count > 0)
                return matches;

            for (int i = 0; i < _behaviors.Count; i++)
            {
                ToolBehaviorEntry behavior = _behaviors[i];
                if (behavior == null)
                    continue;

                if (behavior.RequiredTool == ToolType.None
                    && behavior.RequiredItem == null
                    && string.IsNullOrEmpty(behavior.RequiredItemID))
                {
                    matches.Add(behavior);
                }
            }

            return matches;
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
