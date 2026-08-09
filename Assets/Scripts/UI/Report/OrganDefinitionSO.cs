using UnityEngine;

namespace NSC.UI.Report
{
    [CreateAssetMenu(fileName = "OrganDefinition_New", menuName = "NSC/Report/Organ Definition")]
    public class OrganDefinitionSO : ScriptableObject
    {
        [Tooltip("Stable unique ID used internally for this organ.")]
        public string OrganID;

        [Tooltip("Display name shown to the player on report tabs and pages.")]
        public string DisplayName;

        public string GetResolvedDisplayName()
        {
            return string.IsNullOrWhiteSpace(DisplayName) ? OrganID : DisplayName;
        }
    }
}
