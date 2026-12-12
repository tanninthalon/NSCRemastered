using UnityEngine;
using UnityEngine.InputSystem;
using NSC.Core;
using NSC.Interaction;

namespace NSC.Input
{
    /// <summary>
    /// Handles player mouse/touch clicks.
    /// Processes clicks when InteractionState is Idle or InspectingObject (for nested objects).
    /// </summary>
    public class ClickInputHandler : MonoBehaviour
    {
        private UnityEngine.Camera _mainCamera;
        
        // If using New Input System
        private InputAction _clickAction;

        private void Awake()
        {
            _mainCamera = UnityEngine.Camera.main;
            
            // Setup a simple click action for mouse/touch (New Input System)
            // If you are using the old Input Manager, you can replace this with Input.GetMouseButtonDown(0) in Update
            _clickAction = new InputAction(type: InputActionType.Button, binding: "<Pointer>/press");
            // Unsubscribing from .performed to avoid Unity Input System Native Temp Memory Leaks
            // _clickAction.performed += OnClickPerformed;
        }

        private void OnEnable()
        {
            _clickAction?.Enable();
        }

        private void OnDisable()
        {
            _clickAction?.Disable();
        }

        private void OnDestroy()
        {
            if (_clickAction != null)
            {
                _clickAction.Dispose(); // Prevents native memory leak
            }
        }

        private void Update()
        {
            if (_clickAction != null && _clickAction.WasPerformedThisFrame())
            {
                ProcessClick();
            }
        }

        private void ProcessClick()
        {
            // Only process clicks if we are in the Idle or InspectingObject state
            if (GameStateManager.Instance == null || GameStateManager.Instance.IsPaused) return;
            
            var state = GameStateManager.Instance.InteractionState;
            if (state != InteractionState.Idle && state != InteractionState.InspectingObject)
            {
                return;
            }

            // Prevent interaction if the pointer is currently over a UI element (like a Canvas button)
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            // Get pointer position (mouse or touch)
            Vector2 pointerPos = Pointer.current.position.ReadValue();
            
            // Convert to world position
            if (_mainCamera == null) _mainCamera = UnityEngine.Camera.main;
            if (_mainCamera == null) return;

            Vector2 worldPos = _mainCamera.ScreenToWorldPoint(pointerPos);

            // Check if we hit an interactable
            Interactable hit = InteractableRegistry.GetAt(worldPos);
            
            if (hit != null)
            {
                // If we are currently inspecting something, ensure we only click its children
                if (state == InteractionState.InspectingObject && InspectionController.Instance != null)
                {
                    var currentTarget = InspectionController.Instance.CurrentTarget;
                    if (currentTarget != null && !hit.transform.IsChildOf(currentTarget.transform))
                    {
                        // The clicked object is not a child of the currently inspected object. Ignore.
                        return;
                    }
                }

                // Found an interactable -> tell it to interact.
                // The interactable itself decides what to do (zoom in via InspectionController, load subroom, etc.)
                hit.OnInteract();
            }
        }
    }
}
