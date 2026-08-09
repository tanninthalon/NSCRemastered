using UnityEngine;
using System.Collections.Generic;

namespace NSC.UI.Report
{
    [System.Serializable]
    public class ClueFieldUpdate
    {
        public ReportField FieldToUpdate;
        
        [Tooltip("Text value for string-based fields like Decedent, Age, Sex, Marks and Wounds, etc.")]
        [TextArea(1, 3)]
        public string StringValue;
        
        [Tooltip("Used if updating Marks and Wounds to indicate where on the body it was found")]
        public BodyPart BodyPartValue;
        
        [Tooltip("Used if updating DescriptionOfTheBody")]
        public BodyDescription BodyDescriptionValue;
        
        [Tooltip("Used if updating Rigor")]
        public RigorState RigorValue;
        
        [Tooltip("Used if updating MannerOfDeath")]
        public MannerOfDeath MannerOfDeathValue;
    }

    [System.Serializable]
    public class OrganClueFieldUpdate
    {
        [Tooltip("Which organ page to write to (e.g. 'Heart', 'Left Lung'). Must match the OrganID set on the ClueData.")]
        public OrganReportField FieldToUpdate;

        [TextArea(1, 3)]
        public string StringValue;

        [Tooltip("Used if updating the organ image shown on the report page.")]
        public Sprite SpriteValue;
    }

    [CreateAssetMenu(fileName = "NewClue", menuName = "NSC/Report/Clue Data")]
    public class ClueData : ScriptableObject
    {
        [Tooltip("Unique ID for this clue so it's not collected twice")]
        public string ClueID; 
        
        [Tooltip("List of report fields that this clue will update when collected")]
        public List<ClueFieldUpdate> Updates = new List<ClueFieldUpdate>();

        [Header("Organ Page Updates")]
        [Tooltip("If this clue writes to an organ report page, assign the organ definition here. Preferred over the legacy OrganID string.")]
        public OrganDefinitionSO TargetOrgan;

        [Tooltip("Legacy fallback organ ID. Leave empty if TargetOrgan is assigned.")]
        public string OrganID;

        [Tooltip("Fields on the organ's examination page to update. Used when either TargetOrgan or the legacy OrganID is set.")]
        public List<OrganClueFieldUpdate> OrganUpdates = new List<OrganClueFieldUpdate>();

        public string GetResolvedOrganID()
        {
            if (TargetOrgan != null && !string.IsNullOrWhiteSpace(TargetOrgan.OrganID))
                return TargetOrgan.OrganID;

            return OrganID;
        }

        public string GetResolvedOrganDisplayName()
        {
            if (TargetOrgan != null)
                return TargetOrgan.GetResolvedDisplayName();

            return GetResolvedOrganID();
        }
    }
}
