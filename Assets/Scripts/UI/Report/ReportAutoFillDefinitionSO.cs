using System.Collections.Generic;
using UnityEngine;

namespace NSC.UI.Report
{
    [System.Serializable]
    public class OrganAutoFillUpdateBlock
    {
        [Tooltip("Preferred organ reference for this auto-fill target.")]
        public OrganDefinitionSO TargetOrgan;

        [Tooltip("Legacy fallback organ ID. Used if TargetOrgan is not assigned.")]
        public string OrganID;

        [Tooltip("Optional display name override for the organ page. If blank, the organ asset display name is used.")]
        public string ExaminedOrgan;

        [Tooltip("Fields to write to this organ page once the auto-fill requirements are met.")]
        public List<OrganClueFieldUpdate> Updates = new List<OrganClueFieldUpdate>();

        public string GetResolvedOrganID()
        {
            if (TargetOrgan != null && !string.IsNullOrWhiteSpace(TargetOrgan.OrganID))
                return TargetOrgan.OrganID;

            return OrganID;
        }

        public string GetResolvedDisplayName()
        {
            if (!string.IsNullOrWhiteSpace(ExaminedOrgan))
                return ExaminedOrgan;

            if (TargetOrgan != null)
                return TargetOrgan.GetResolvedDisplayName();

            return OrganID;
        }
    }

    [CreateAssetMenu(fileName = "ReportAutoFill_New", menuName = "NSC/Report/Auto Fill Definition")]
    public class ReportAutoFillDefinitionSO : ScriptableObject
    {
        [Tooltip("Stable unique ID so this auto-fill only applies once per session.")]
        public string AutoFillID;

        [Tooltip("Optional label for editor readability only.")]
        public string DisplayName;

        [Tooltip("All of these clue IDs must be collected before the auto-fill applies.")]
        public List<string> RequiredClueIDs = new List<string>();

        [Tooltip("Fields on the main case report to write when requirements are met.")]
        public List<ClueFieldUpdate> MainReportUpdates = new List<ClueFieldUpdate>();

        [Tooltip("Optional organ page updates to apply when requirements are met.")]
        public List<OrganAutoFillUpdateBlock> OrganReportUpdates = new List<OrganAutoFillUpdateBlock>();

        public bool AreRequirementsMet(IReadOnlyCollection<string> collectedClueIDs)
        {
            if (collectedClueIDs == null)
                return false;

            for (int i = 0; i < RequiredClueIDs.Count; i++)
            {
                string requiredID = RequiredClueIDs[i];
                if (string.IsNullOrWhiteSpace(requiredID))
                    continue;

                bool found = false;
                foreach (string collectedID in collectedClueIDs)
                {
                    if (collectedID == requiredID)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                    return false;
            }

            return true;
        }

        public string GetResolvedID()
        {
            if (!string.IsNullOrWhiteSpace(AutoFillID))
                return AutoFillID.Trim();

            if (!string.IsNullOrWhiteSpace(name))
                return name.Trim();

            return string.Empty;
        }
    }
}
