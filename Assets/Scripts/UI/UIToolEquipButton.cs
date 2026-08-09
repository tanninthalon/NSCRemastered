using UnityEngine;
using UnityEngine.UI;
using NSC.Tools;

namespace NSC.UI
{
    /// <summary>
    /// Attach this to your Tool Tray UI buttons/toggles in the prefab.
    /// Supports both standard Buttons (via OnClickEquip) and Toggles (via Inspector wiring or auto-detection).
    /// </summary>
    public class UIToolEquipButton : MonoBehaviour
    {
        [Tooltip("The tool that this button/toggle should equip/unequip.")]
        public ToolType ToolToEquip;

        private Toggle _toggle;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();
            if (_toggle != null)
            {
                _toggle.onValueChanged.AddListener(OnToggleValueChange);

                // Automatically find and register with any ToggleGroup in the parent hierarchy
                ToggleGroup parentGroup = GetComponentInParent<ToggleGroup>();
                if (parentGroup != null)
                {
                    _toggle.group = parentGroup;
                }
            }
        }

        private void Start()
        {
            if (ToolManager.Instance != null)
            {
                ToolManager.Instance.OnToolChanged += HandleToolChanged;
                // Sync initial state
                UpdateToggleState(ToolManager.Instance.HeldTool());
            }
        }

        private void OnDestroy()
        {
            if (ToolManager.Instance != null)
            {
                ToolManager.Instance.OnToolChanged -= HandleToolChanged;
            }
        }

        /// <summary>
        /// Wire your standard UI Button's OnClick event to this method!
        /// </summary>
        public void OnClickEquip()
        {
            if (ToolManager.Instance != null)
            {
                ToolManager.Instance.ToggleTool((int)ToolToEquip);
            }
        }

        /// <summary>
        /// Automatically called if this GameObject has a Toggle component.
        /// </summary>
        private void OnToggleValueChange(bool isOn)
        {
            if (ToolManager.Instance == null) return;

            if (isOn)
            {
                // Equip this tool if it isn't already equipped
                if (ToolManager.Instance.HeldTool() != ToolToEquip)
                {
                    ToolManager.Instance.EquipTool(ToolToEquip);
                }
            }
            else
            {
                // Only unequip when this exact tool is being turned off without switching to another one.
                if (ToolManager.Instance.HeldTool() == ToolToEquip && !HasOtherActiveToggleInGroup())
                {
                    ToolManager.Instance.UnequipTool();
                }
            }
        }

        private bool HasOtherActiveToggleInGroup()
        {
            if (_toggle == null || _toggle.group == null)
                return false;

            Toggle[] toggles = _toggle.group.GetComponentsInChildren<Toggle>(includeInactive: false);
            for (int i = 0; i < toggles.Length; i++)
            {
                Toggle otherToggle = toggles[i];
                if (otherToggle == null || otherToggle == _toggle)
                    continue;

                if (otherToggle.isOn)
                    return true;
            }

            return false;
        }

        private void HandleToolChanged(ToolType previous, ToolType next)
        {
            UpdateToggleState(next);
        }

        private void UpdateToggleState(ToolType currentTool)
        {
            if (_toggle == null) return;

            // Temporarily disable the listener so we don't trigger circular callbacks
            _toggle.onValueChanged.RemoveListener(OnToggleValueChange);
            _toggle.isOn = (currentTool == ToolToEquip);
            _toggle.onValueChanged.AddListener(OnToggleValueChange);
        }
    }
}
