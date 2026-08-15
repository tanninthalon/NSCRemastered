using System;
using System.Collections.Generic;
using UnityEngine;
using NSC.UI.Report;
using NSC.Inventory;
using NSC.Quest;
using NSC.UI.Popup;
using NSC.Investigation;

namespace NSC.Interaction
{
    /// <summary>
    /// Executes the individual behavior branches of a ToolBehaviorEntry.
    /// Kept separate from ToolInteractable so the dispatcher class stays thin:
    /// one method per BehaviorType flag, plus the one-shot/confirm session tracking.
    /// </summary>
    public static class ToolBehaviorExecutor
    {
        private static readonly HashSet<string> FiredOneShotGroups = new HashSet<string>();
        private static readonly HashSet<string> FiredConfirmGroups = new HashSet<string>();

        /// <summary>
        /// Runs every behavior branch ticked on <paramref name="entry"/> in a fixed order.
        /// </summary>
        public static void ExecuteBehavior(GameObject self, ToolBehaviorEntry entry)
        {
            Debug.Log($"[ToolInteractable] Executing behavior for '{entry.RequiredTool}' on '{self.name}'. Actions: {entry.Actions}");

            if ((entry.Actions & BehaviorType.SwitchState) != 0)
                ExecuteSwitchState(self, entry);

            if ((entry.Actions & BehaviorType.UpdateReport) != 0)
                ExecuteUpdateReport(self, entry);

            if ((entry.Actions & BehaviorType.GiveItem) != 0)
                ExecuteGiveItem(self, entry);

            if ((entry.Actions & BehaviorType.ConsumeItem) != 0)
                ExecuteConsumeItem(self, entry);

            if ((entry.Actions & BehaviorType.CompleteQuest) != 0)
                ExecuteCompleteQuest(self, entry);

            if ((entry.Actions & BehaviorType.ChangeInvestigationPoints) != 0)
                ExecuteInvestigationPoints(self, entry);

            if ((entry.Actions & BehaviorType.ShowDialogue) != 0)
                ExecuteShowDialogue(self, entry);

            if ((entry.Actions & BehaviorType.ShowTextPopup) != 0)
                ExecuteShowTextPopup(self, entry);

            if ((entry.Actions & BehaviorType.ShowMeasuredData) != 0)
                ExecuteShowMeasuredData(self, entry);

            if ((entry.Actions & BehaviorType.ToggleObjects) != 0)
                ExecuteToggleObjects(entry);
        }

        // ── Executors ─────────────────────────────────────────────────────────

        private static void ExecuteSwitchState(GameObject self, ToolBehaviorEntry entry)
        {
            if (entry.StateVariant != null)
            {
                Debug.Log($"[ToolInteractable] Switching state to '{entry.StateVariant.name}'");
                entry.StateVariant.SetActive(true);
                self.SetActive(false);
            }
            else
            {
                Debug.LogWarning($"[ToolInteractable] SwitchState is set but StateVariant is null on '{self.name}'.");
            }
        }

        private static void ExecuteUpdateReport(GameObject self, ToolBehaviorEntry entry)
        {
            if (entry.ClueToCollect != null && ReportManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Updating report with clue '{entry.ClueToCollect.name}'");
                ReportManager.Instance.CollectClue(entry.ClueToCollect);
            }
            else if (entry.ClueToCollect == null)
            {
                Debug.LogWarning($"[ToolInteractable] UpdateReport is set but ClueToCollect is null on '{self.name}'.");
            }
        }

        private static void ExecuteGiveItem(GameObject self, ToolBehaviorEntry entry)
        {
            if (entry.ItemToGive != null && InventoryManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Giving item '{entry.ItemToGive.DisplayName}' to inventory.");
                InventoryManager.Instance.ReceiveItem(entry.ItemToGive);
            }
            else if (entry.ItemToGive == null)
            {
                Debug.LogWarning($"[ToolInteractable] GiveItem is set but ItemToGive is null on '{self.name}'.");
            }
        }

        private static void ExecuteConsumeItem(GameObject self, ToolBehaviorEntry entry)
        {
            if (!string.IsNullOrEmpty(entry.ItemIDToConsume) && InventoryManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Consuming item '{entry.ItemIDToConsume}' from inventory.");
                InventoryManager.Instance.RemoveItem(entry.ItemIDToConsume);
            }
            else if (string.IsNullOrEmpty(entry.ItemIDToConsume))
            {
                Debug.LogWarning($"[ToolInteractable] ConsumeItem is set but ItemIDToConsume is empty on '{self.name}'.");
            }
        }

        private static void ExecuteCompleteQuest(GameObject self, ToolBehaviorEntry entry)
        {
            if (!string.IsNullOrEmpty(entry.QuestIDToComplete))
            {
                Debug.Log($"[ToolInteractable] Completing quest '{entry.QuestIDToComplete}'.");
                QuestManager.RequestQuestComplete(entry.QuestIDToComplete);
            }
            else
            {
                Debug.LogWarning($"[ToolInteractable] CompleteQuest is set but QuestIDToComplete is empty on '{self.name}'.");
            }
        }

        private static void ExecuteInvestigationPoints(GameObject self, ToolBehaviorEntry entry)
        {
            if (InvestigationPointsManager.Instance != null)
            {
                ApplyInvestigationPointChanges(self, entry);
            }
            else
            {
                Debug.LogWarning($"[ToolInteractable] ChangeInvestigationPoints is set but no InvestigationPointsManager exists in the scene for '{self.name}'.");
            }
        }

        private static void ExecuteShowDialogue(GameObject self, ToolBehaviorEntry entry)
        {
            if (PopupManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Showing dialogue popup on '{self.name}'.");
                ShowDialoguePopup(entry);
            }
            else
            {
                Debug.LogWarning($"[ToolInteractable] ShowDialogue is set but no PopupManager exists in the scene for '{self.name}'.");
            }
        }

        private static void ExecuteShowTextPopup(GameObject self, ToolBehaviorEntry entry)
        {
            if (PopupManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Showing text popup on '{self.name}'.");
                ShowTextPopup(entry);
            }
            else
            {
                Debug.LogWarning($"[ToolInteractable] ShowTextPopup is set but no PopupManager exists in the scene for '{self.name}'.");
            }
        }

        private static void ExecuteShowMeasuredData(GameObject self, ToolBehaviorEntry entry)
        {
            if (PopupManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Showing measured data popup on '{self.name}'.");
                ShowMeasuredDataPopup(self, entry);
            }
            else
            {
                Debug.LogWarning($"[ToolInteractable] ShowMeasuredData is set but no PopupManager exists in the scene for '{self.name}'.");
            }
        }

        private static void ExecuteToggleObjects(ToolBehaviorEntry entry)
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

        // ── Popup helpers ─────────────────────────────────────────────────────

        private static void ShowDialoguePopup(ToolBehaviorEntry entry)
        {
            PopupPresentation presentation = PopupPresentation.Resolve(entry);
            if (presentation.UseExactPosition)
                PopupManager.Instance.ShowDialogueAt(entry.DialogueText, presentation.ExactPosition);
            else
                PopupManager.Instance.ShowDialogue(entry.DialogueText, presentation.Placement, presentation.Offset);
        }

        private static void ShowTextPopup(ToolBehaviorEntry entry)
        {
            if (ReportUpdateToast.IsReportUpdateCue(entry.TextPopupBody))
            {
                ReportUpdateToast.Show();
                return;
            }

            PopupPresentation presentation = PopupPresentation.Resolve(entry);
            if (presentation.UseExactPosition)
                PopupManager.Instance.ShowTextPopupAt(entry.TextPopupBody, presentation.ExactPosition, duration: entry.TextPopupDuration);
            else
                PopupManager.Instance.ShowTextPopup(entry.TextPopupBody, presentation.Placement, presentation.Offset, duration: entry.TextPopupDuration);
        }

        private static void ShowMeasuredDataPopup(GameObject self, ToolBehaviorEntry entry)
        {
            if (string.IsNullOrEmpty(entry.TextPopupBody))
            {
                Debug.LogWarning($"[ToolInteractable] ShowMeasuredData on '{self.name}' has an empty TextPopupBody.");
                return;
            }

            Action onConfirm = () => ConfirmMeasuredData(self, entry);

            PopupPresentation presentation = PopupPresentation.Resolve(entry);
            if (presentation.UseExactPosition)
                PopupManager.Instance.ShowMeasuredDataPopupAt(entry.TextPopupBody, presentation.ExactPosition, onConfirm);
            else
                PopupManager.Instance.ShowMeasuredDataPopup(entry.TextPopupBody, presentation.Placement, presentation.Offset, onConfirm);
        }

        private static void ConfirmMeasuredData(GameObject self, ToolBehaviorEntry entry)
        {
            if (entry == null)
                return;

            if (IsFired(entry, confirm: true))
            {
                Debug.Log($"[ToolInteractable] Measured data confirm on '{self.name}' already fired. Skipping commit.");
                return;
            }

            if (entry.ClueToCollect != null && ReportManager.Instance != null)
            {
                Debug.Log($"[ToolInteractable] Confirming measured data — collecting clue '{entry.ClueToCollect.name}' into the report.");
                ReportManager.Instance.CollectClue(entry.ClueToCollect);
            }
            else if (entry.ClueToCollect == null)
            {
                Debug.LogWarning($"[ToolInteractable] ShowMeasuredData confirm on '{self.name}' has no ClueToCollect.");
            }

            if (!string.IsNullOrEmpty(entry.ConfirmCueText) && PopupManager.Instance != null)
            {
                if (ReportUpdateToast.IsReportUpdateCue(entry.ConfirmCueText))
                {
                    ReportUpdateToast.Show();
                    MarkFired(entry, confirm: true);
                    return;
                }

                PopupManager.Instance.ShowTextPopup(
                    entry.ConfirmCueText,
                    entry.ConfirmCuePlacement,
                    entry.ConfirmCueOffset,
                    closeExistingInPlacement: true,
                    duration: 2f);
            }

            MarkFired(entry, confirm: true);
        }

        // ── Investigation points ──────────────────────────────────────────────

        private static void ApplyInvestigationPointChanges(GameObject self, ToolBehaviorEntry entry)
        {
            bool appliedAnyChange = false;

            Debug.Log(
                $"[ToolInteractable] Changing investigation points on '{self.name}'. " +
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
                Debug.LogWarning($"[ToolInteractable] ChangeInvestigationPoints is set on '{self.name}' but no score change values were configured.");
            }
        }

        // ── One-shot / confirm session tracking ───────────────────────────────

        /// <summary>
        /// True if this entry (or any linked entry with the same shared key) has already
        /// fired for the current session. When <paramref name="confirm"/> is true, checks
        /// the measured-data confirm state instead of the display one-shot state.
        /// </summary>
        public static bool IsFired(ToolBehaviorEntry entry, bool confirm)
        {
            if (entry == null)
                return false;

            bool isEnabled = confirm ? entry.ConfirmOneShot : entry.OneShot;
            if (!isEnabled)
                return false;

            bool hasFiredLocally = confirm ? entry.ConfirmHasFired : entry.HasFired;
            if (hasFiredLocally)
                return true;

            string sharedKey = NormalizeOneShotSharedKey(confirm ? entry.ConfirmOneShotSharedKey : entry.OneShotSharedKey);
            return !string.IsNullOrEmpty(sharedKey) && GetFiredGroups(confirm).Contains(sharedKey);
        }

        /// <summary>
        /// Records that this entry has fired for the current session, both on the entry
        /// itself and on the shared-key group (when one is set).
        /// </summary>
        public static void MarkFired(ToolBehaviorEntry entry, bool confirm)
        {
            if (entry == null)
                return;

            bool isEnabled = confirm ? entry.ConfirmOneShot : entry.OneShot;
            if (!isEnabled)
                return;

            if (confirm)
                entry.ConfirmHasFired = true;
            else
                entry.HasFired = true;

            string sharedKey = NormalizeOneShotSharedKey(confirm ? entry.ConfirmOneShotSharedKey : entry.OneShotSharedKey);
            if (!string.IsNullOrEmpty(sharedKey))
                GetFiredGroups(confirm).Add(sharedKey);
        }

        private static HashSet<string> GetFiredGroups(bool confirm)
        {
            return confirm ? FiredConfirmGroups : FiredOneShotGroups;
        }

        private static string NormalizeOneShotSharedKey(string sharedKey)
        {
            return string.IsNullOrWhiteSpace(sharedKey)
                ? null
                : sharedKey.Trim();
        }

        // ── Presentation ──────────────────────────────────────────────────────

        /// <summary>
        /// Collapsed placement data shared by all three popup flavors (dialogue, text, measured data).
        /// </summary>
        private readonly struct PopupPresentation
        {
            public readonly bool UseExactPosition;
            public readonly PopupPlacement Placement;
            public readonly Vector2 Offset;
            public readonly Vector2 ExactPosition;

            private PopupPresentation(bool useExactPosition, PopupPlacement placement, Vector2 offset, Vector2 exactPosition)
            {
                UseExactPosition = useExactPosition;
                Placement = placement;
                Offset = offset;
                ExactPosition = exactPosition;
            }

            public static PopupPresentation Resolve(ToolBehaviorEntry entry)
            {
                return new PopupPresentation(
                    entry.UseExactPopupPosition,
                    entry.PopupAnchorPlacement,
                    entry.PopupAnchoredOffset,
                    entry.ExactAnchoredPosition);
            }
        }
    }
}
