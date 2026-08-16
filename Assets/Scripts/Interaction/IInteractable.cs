using UnityEngine;

namespace NSC.Interaction
{
    /// <summary>Common contract for click-dispatchable interaction components.</summary>
    public interface IInteractable
    {
        Transform InteractionTransform { get; }
        void OnInteract();
    }
}
