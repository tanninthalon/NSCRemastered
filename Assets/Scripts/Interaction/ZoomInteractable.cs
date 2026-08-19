using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using NSC.UI.Dialogue;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace NSC.Interaction
{
    /// <summary>Clickable inspection target with camera focus and child reveal behavior.</summary>
    public class ZoomInteractable : Interactable
    {
        [Tooltip("Camera focus point. If null, this object's transform is used.")]
        public Transform InspectTarget;

        [Tooltip("Optional custom UI panel shown while this target is inspected.")]
        public GameObject CustomUIPrefab;

        [Tooltip("Fired after the target enters inspection.")]
        public UnityEvent OnZoomInteractEvent;

        private readonly Dictionary<Transform, bool> _preInspectionChildStates = new Dictionary<Transform, bool>();

        public override void OnInteract()
        {
            Debug.Log($"[ZoomInteractable] Interacted with {gameObject.name}");
            InspectionController.Instance?.Inspect(this);
            OnZoomInteractEvent?.Invoke();
            OnInteractEvent?.Invoke();
            DialogueSequenceClickTarget.NotifyTargets(gameObject);
        }

        public Transform GetInspectTarget() => InspectTarget != null ? InspectTarget : transform;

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

                bool wasActive = _preInspectionChildStates.TryGetValue(child, out bool cachedState)
                    ? cachedState
                    : false;
                child.gameObject.SetActive(wasActive);
            }
        }

        private void CaptureCurrentChildStates()
        {
            _preInspectionChildStates.Clear();
            foreach (Transform child in transform)
                _preInspectionChildStates[child] = child.gameObject.activeSelf;
        }

        protected override void OnDrawGizmosSelected()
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
