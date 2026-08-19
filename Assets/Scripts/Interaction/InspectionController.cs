using UnityEngine;
using System;
using System.Collections.Generic;
using NSC.Core;

namespace NSC.Interaction
{
    /// <summary>
    /// Manages the transition into and out of object inspection.
    /// Lives in the bootstrap scene.
    /// Coordinates with GameStateManager and CameraController.
    /// </summary>
    public class InspectionController : MonoBehaviour
    {
        public static InspectionController Instance { get; private set; }

        private Stack<ZoomInteractable> _inspectionStack = new Stack<ZoomInteractable>();
        
        public ZoomInteractable CurrentTarget => _inspectionStack.Count > 0 ? _inspectionStack.Peek() : null;

        public event Action<ZoomInteractable> OnInspectionTargetChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Called when a ZoomInteractable is clicked.
        /// Changes state, focuses camera, and pushes to stack.
        /// </summary>
        public void Inspect(ZoomInteractable target)
        {
            if (target == null) return;

            _inspectionStack.Push(target);

            // If this is the first zoom into an object (stack was empty before push),
            // save the current camera position so we can return to it on exit.
            if (_inspectionStack.Count == 1)
            {
                var camCtrlSave = NSC.Camera.CameraController.Instance;
                if (camCtrlSave != null)
                {
                    camCtrlSave.SaveCurrentPosition();
                }
            }

            // Disable this object's own collider so it can't be clicked again while inspected
            var col = target.GetComponent<UnityEngine.Collider2D>();
            if (col != null) col.enabled = false;

            target.SetChildObjectsActive(true);
            
            // Change State -> This automatically disables the room input system and shows UI
            if (GameStateManager.Instance.InteractionState != InteractionState.InspectingObject)
            {
                GameStateManager.Instance.SetInteractionState(InteractionState.InspectingObject);
            }
            
            // Move Camera
            var camCtrl = NSC.Camera.CameraController.Instance;
            if (camCtrl != null)
            {
                camCtrl.FocusOn(target);
            }
            else
            {
                Debug.LogWarning("[InspectionController] CameraController not found.");
            }
            
            OnInspectionTargetChanged?.Invoke(target);
        }

        /// <summary>
        /// Forcefully clears the inspection stack and resets object states.
        /// Useful when changing rooms to prevent memory leaks and broken states.
        /// </summary>
        public void ClearInspection()
        {
            while (_inspectionStack.Count > 0)
            {
                ZoomInteractable exited = _inspectionStack.Pop();
                if (exited != null)
                {
                    exited.SetChildObjectsActive(false);
                    var col = exited.GetComponent<UnityEngine.Collider2D>();
                    if (col != null) col.enabled = true;
                }
            }
            OnInspectionTargetChanged?.Invoke(null);
        }

        /// <summary>
        /// Called by the UI (e.g. "Exit Inspect" button) to return to the room view or previous target.
        /// </summary>
        public void ExitInspection()
        {
            if (GameStateManager.Instance.InteractionState != InteractionState.InspectingObject) return;
            if (_inspectionStack.Count == 0) return;

            ZoomInteractable exited = _inspectionStack.Pop();
            exited.SetChildObjectsActive(false);

            // Re-enable the collider now that we've exited this layer
            var col = exited.GetComponent<UnityEngine.Collider2D>();
            if (col != null) col.enabled = true;

            if (_inspectionStack.Count > 0)
            {
                ZoomInteractable previous = _inspectionStack.Peek();
                
                var camCtrl = NSC.Camera.CameraController.Instance;
                if (camCtrl != null)
                {
                    camCtrl.FocusOn(previous);
                }

                OnInspectionTargetChanged?.Invoke(previous);
            }
            else
            {
                GameStateManager.Instance.SetInteractionState(InteractionState.Idle);

                var camCtrl = NSC.Camera.CameraController.Instance;
                if (camCtrl != null)
                {
                    bool inSubRoom = GameStateManager.Instance.NavigationState == NavigationState.SubRoomView;
                    if (inSubRoom)
                    {
                        // Restore the SubRoom view we were at before zooming in
                        camCtrl.ReturnToSavedPosition();
                    }
                    else
                    {
                        camCtrl.ReturnToRoom();
                    }
                }

                OnInspectionTargetChanged?.Invoke(null);
            }
        }
    }
}
