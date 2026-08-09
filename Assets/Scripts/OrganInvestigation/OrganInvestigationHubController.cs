using System;
using System.Collections.Generic;
using UnityEngine;

namespace NSC.OrganInvestigation
{
    public class OrganInvestigationHubController : MonoBehaviour
    {
        [Serializable]
        private class HubOrganSlot
        {
            public string OrganId;
            public GameObject RootObject;
        }

        [SerializeField] private List<HubOrganSlot> _organSlots = new List<HubOrganSlot>();

        private void OnEnable()
        {
            if (OrganInvestigationManager.Instance != null)
                OrganInvestigationManager.Instance.OnInspectedOrgansChanged += RefreshVisibility;

            RefreshVisibility();
        }

        private void OnDisable()
        {
            if (OrganInvestigationManager.Instance != null)
                OrganInvestigationManager.Instance.OnInspectedOrgansChanged -= RefreshVisibility;
        }

        public void RefreshVisibility()
        {
            for (int i = 0; i < _organSlots.Count; i++)
            {
                HubOrganSlot slot = _organSlots[i];
                if (slot == null || slot.RootObject == null)
                    continue;

                bool shouldShow = OrganInvestigationManager.Instance != null
                    && OrganInvestigationManager.Instance.IsOrganInspected(slot.OrganId);

                slot.RootObject.SetActive(shouldShow);
            }
        }
    }
}
