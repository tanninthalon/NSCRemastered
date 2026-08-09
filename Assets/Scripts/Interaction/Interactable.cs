using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using NSC.UI.Dialogue;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NSC.Interaction
{
    /// <summary>
    /// Add to any GameObject that can be clicked by the player.
    /// Auto-registers with <see cref="InteractableRegistry"/> — no manual wiring required.
    /// Requires a Collider2D to receive raycasts.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour
    {
        // ── Inspector ─────────────────────────────────────────────────────────
        
        [Tooltip("If set, the camera will focus here during InspectingObject state. If null, uses this object's transform.")]
        public Transform InspectTarget;

        [Tooltip("Optional custom UI panel prefab. If set, this UI will be pooled and displayed when inspected.")]
        public GameObject CustomUIPrefab;

        [Tooltip("Fired when the player clicks this object in Idle state.")]
        public UnityEvent OnInteractEvent;

        private readonly Dictionary<Transform, bool> _preInspectionChildStates = new Dictionary<Transform, bool>();

        // ── Unity Lifecycle ───────────────────────────────────────────────────

        private void OnEnable()
        {
            InteractableRegistry.Register(this);
        }

        private void OnDisable()
        {
            InteractableRegistry.Unregister(this);
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>
        /// Called by the input system when this object is clicked.
        /// By default, routes to the InspectionController for zooming in, and fires the UnityEvent.
        /// Inheritors (like SubroomInteractable) can override for custom logic.
        /// </summary>
        public virtual void OnInteract()
        {
            Debug.Log($"[Interactable] Interacted with {gameObject.name}");
            
            if (InspectionController.Instance != null)
            {
                InspectionController.Instance.Inspect(this);
            }

            OnInteractEvent?.Invoke();
            DialogueSequenceClickTarget.NotifyTargets(gameObject);
        }

        public Transform GetInspectTarget()
        {
            return InspectTarget != null ? InspectTarget : transform;
        }

        /// <summary>
        /// Enables or disables all immediate child GameObjects of this interactable.
        /// Used for revealing nested interactables when inspected.
        /// </summary>
        public void SetChildObjectsActive(bool active)
        {
            if (active)
                CaptureCurrentChildStates();

            foreach (Transform child in transform)
            {
                if (active)
                {
                    child.gameObject.SetActive(true);
                    continue;
                }

                bool wasActiveBeforeInspection = _preInspectionChildStates.TryGetValue(child, out bool cachedState)
                    ? cachedState
                    : false;
                child.gameObject.SetActive(wasActiveBeforeInspection);
            }
        }

        private void CaptureCurrentChildStates()
        {
            _preInspectionChildStates.Clear();

            foreach (Transform child in transform)
            {
                _preInspectionChildStates[child] = child.gameObject.activeSelf;
            }
        }

        protected virtual void OnDrawGizmosSelected()
        {
            Transform target = InspectTarget;
            if (target == null)
                return;

            Gizmos.color = new Color(0.2f, 0.8f, 1f, 1f);
            Gizmos.DrawLine(transform.position, target.position);
            Gizmos.DrawSphere(target.position, 0.08f);

#if UNITY_EDITOR
            Handles.color = Gizmos.color;
            Handles.Label(target.position + Vector3.up * 0.12f, "Inspect Target");
#endif
        }
    }
}
