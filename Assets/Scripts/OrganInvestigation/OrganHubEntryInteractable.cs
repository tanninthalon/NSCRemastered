using NSC.Interaction;
using UnityEngine;

namespace NSC.OrganInvestigation
{
    public class OrganHubEntryInteractable : Interactable
    {
        [SerializeField] private string _organId;

        public override void OnInteract()
        {
            if (OrganInvestigationManager.Instance == null)
            {
                Debug.LogWarning($"[OrganHubEntryInteractable] No OrganInvestigationManager exists for '{gameObject.name}'.");
                return;
            }

            if (OrganInvestigationManager.Instance.EnterOrganFromHub(_organId))
                OnInteractEvent?.Invoke();
        }
    }
}
