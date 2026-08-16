using System.Collections.Generic;
using UnityEngine;

namespace NSC.UI.Report
{
    [CreateAssetMenu(fileName = "Interpretation_New", menuName = "NSC/Report/Interpretation")]
    public class InterpretationDefinitionSO : ScriptableObject
    {
        [Tooltip("Stable unique ID for this interpretation choice.")]
        public string InterpretationID;

        [Tooltip("Short label shown in the selectable list.")]
        public string Title;

        [TextArea(3, 8)]
        [Tooltip("Full text shown on the sticky note when this interpretation is selected or confirmed.")]
        public string BodyText;

        [Tooltip("Optional report field updates to apply when this interpretation is selected. If left empty, the title still falls back to Cause of Death for backward compatibility.")]
        public List<ClueFieldUpdate> ReportUpdates = new List<ClueFieldUpdate>();

        [Tooltip("All of these clue IDs must be collected before this interpretation becomes available.")]
        public List<string> RequiredClueIDs = new List<string>();

        [Tooltip("Reserved for later stage-complete logic.")]
        public bool IsFinalInterpretation;

        [Header("Evaluation")]
        [Tooltip("Only the interpretation authored as correct receives its evaluation bonus.")]
        public bool IsCorrectForCase;
        [Tooltip("Extra points awarded in evaluation when this is the correct conclusion.")]
        [Min(0)] public int CorrectConclusionBonus;
        [TextArea(2, 6)]
        [Tooltip("Case-specific feedback shown after the player signs this interpretation.")]
        public string EvaluationExplanation;

        public bool AreRequirementsMet(IReadOnlyCollection<string> collectedClueIDs)
        {
            if (collectedClueIDs == null)
                return false;

            for (int i = 0; i < RequiredClueIDs.Count; i++)
            {
                string requiredID = RequiredClueIDs[i];
                if (string.IsNullOrWhiteSpace(requiredID))
                    continue;

                if (!ContainsClueID(collectedClueIDs, requiredID))
                    return false;
            }

            return true;
        }

        private bool ContainsClueID(IReadOnlyCollection<string> collectedClueIDs, string clueID)
        {
            foreach (string collectedID in collectedClueIDs)
            {
                if (collectedID == clueID)
                    return true;
            }

            return false;
        }

        public string GetResolvedTitle()
        {
            return string.IsNullOrWhiteSpace(Title) ? InterpretationID : Title;
        }

        public bool HasExplicitReportUpdates()
        {
            return ReportUpdates != null && ReportUpdates.Count > 0;
        }
    }
}
