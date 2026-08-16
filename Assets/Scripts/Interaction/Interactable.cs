using UnityEngine;
using UnityEngine.Events;
using NSC.UI.Dialogue;

namespace NSC.Interaction
{
    /// <summary>Base action surface. This component is clickable but does not zoom.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour, IInteractable
    {
        [Tooltip("Fired when the player clicks this object.")]
        public UnityEvent OnInteractEvent;

        public Transform InteractionTransform => transform;

        protected virtual void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        protected virtual void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        public virtual void OnInteract()
        {
            Debug.Log($"[Interactable] Interacted with {gameObject.name}");
            OnInteractEvent?.Invoke();
            DialogueSequenceClickTarget.NotifyTargets(gameObject);
        }

        protected virtual void OnDrawGizmosSelected()
        {
        }
    }
}
