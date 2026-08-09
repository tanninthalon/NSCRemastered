using UnityEngine;
using System.Collections.Generic;

namespace NSC.UI.Report
{
    [System.Serializable]
    public class PrefilledOrganReportPage
    {
        [Tooltip("Preferred organ reference for this prefilled report page.")]
        public OrganDefinitionSO TargetOrgan;

        [Tooltip("Legacy fallback organ ID. Used if TargetOrgan is not assigned.")]
        public string OrganID;

        [Tooltip("Optional display name override shown on the page. If blank, the organ asset display name is used.")]
        public string ExaminedOrgan;

        public string OrganWeight;
        public string OrganSize;
        public string Color;
        public Sprite OrganImage;
        public List<string> MarksAndWounds = new List<string>();
        [TextArea(2, 4)]
        public string Comment;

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

    [CreateAssetMenu(fileName = "NewCaseReport", menuName = "NSC/Report/Case Report Data")]
    public class CaseReportSO : ScriptableObject
    {
        [Header("Fixed Fields")]
        public string Decedent;
        public string Age;
        public string Sex;
        public string Race;
        public string DateAndTimeOfExamination;
        public string Weight;
        public string Height;
        
        public BodyDescription DescriptionOfTheBody = BodyDescription.Unknown;
        public RigorState Rigor = RigorState.Unknown;
        
        public string ProbableTimeOfDeath;
        
        [Header("Order-Dependent Fields")]
        [Tooltip("Marks and wounds are added in the order they are discovered.")]
        public List<MarkData> MarksAndWounds = new List<MarkData>();
        
        [Header("Conclusions")]
        public string CauseOfDeath;
        [TextArea(3, 5)]
        public string Comment;
        public MannerOfDeath MannerOfDeath = MannerOfDeath.Unknown;

        [Header("Prefilled Organ Pages")]
        [Tooltip("Optional prefilled organ report pages that should already exist when the case starts.")]
        public List<PrefilledOrganReportPage> PrefilledOrganPages = new List<PrefilledOrganReportPage>();

        [Header("Automatic Report Fill Rules")]
        [Tooltip("Optional rules that auto-fill report fields once specific clue IDs have all been collected.")]
        public List<ReportAutoFillDefinitionSO> AutoFillDefinitions = new List<ReportAutoFillDefinitionSO>();
        
        /// <summary>
        /// Call this when starting a new case to clear out old data.
        /// </summary>
        public void ResetData()
        {
            Decedent = "";
            Age = "";
            Sex = "";
            Race = "";
            DateAndTimeOfExamination = "";
            Weight = "";
            Height = "";
            DescriptionOfTheBody = BodyDescription.Unknown;
            Rigor = RigorState.Unknown;
            ProbableTimeOfDeath = "";
            MarksAndWounds.Clear();
            CauseOfDeath = "";
            Comment = "";
            MannerOfDeath = MannerOfDeath.Unknown;
        }

        public List<PrefilledOrganReportPage> GetResolvedPrefilledOrganPages()
        {
            return PrefilledOrganPages ?? new List<PrefilledOrganReportPage>();
        }

        public List<ReportAutoFillDefinitionSO> GetResolvedAutoFillDefinitions()
        {
            return AutoFillDefinitions ?? new List<ReportAutoFillDefinitionSO>();
        }
    }
}
