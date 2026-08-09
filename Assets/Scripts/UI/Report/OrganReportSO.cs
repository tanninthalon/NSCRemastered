using UnityEngine;
using System.Collections.Generic;

namespace NSC.UI.Report
{
    /// <summary>
    /// Runtime data container for a single organ's examination report.
    /// Created at runtime by ReportManager when the first clue for that organ is collected.
    /// Never saved as an asset and only lives during a playthrough.
    /// </summary>
    public class OrganReportSO : ScriptableObject
    {
        public string Decedent;
        public string Age;
        public string Sex;
        public string Race;
        public string DateAndTimeOfExamination;
        public string Weight;
        public string Height;

        [Tooltip("Stable internal organ ID used as the lookup key.")]
        public string OrganID;

        [Tooltip("The display name of the examined organ.")]
        public string ExaminedOrgan;

        [Tooltip("The organ image shown on the report paper.")]
        public Sprite OrganImage;

        public string OrganWeight;
        public string OrganSize;
        public string Color;
        public List<string> MarksAndWounds = new List<string>();
        public string Comment;

        /// <summary>Syncs the shared header from the main case report.</summary>
        public void SyncHeader(CaseReportSO source)
        {
            if (source == null)
                return;

            Decedent = source.Decedent;
            Age = source.Age;
            Sex = source.Sex;
            Race = source.Race;
            DateAndTimeOfExamination = source.DateAndTimeOfExamination;
            Weight = source.Weight;
            Height = source.Height;
        }

        public void AddMarkOrWound(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return;

            MarksAndWounds.Add(description);
        }
    }
}
