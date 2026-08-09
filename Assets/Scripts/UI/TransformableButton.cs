using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class TransformableButton : MonoBehaviour
{
    [Header("Background Settings (Sprite Swap)")]
    public Image backgroundImage;   // Drag the Button/Toggle background component here
    public Sprite normalBackground;
    public Sprite selectedBackground;

    [Header("Icon Settings (Silhouette)")]
    public Image iconImage;         // Drag the Tool Icon component here

    private Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();

        // Initialize visuals based on the starting state
        UpdateVisuals(toggle.isOn);

        // Listen for the toggle state change
        toggle.onValueChanged.AddListener(UpdateVisuals);
    }

    void OnDestroy()
    {
        toggle.onValueChanged.RemoveListener(UpdateVisuals);
    }

    private void UpdateVisuals(bool isOn)
    {
        if (isOn)
        {
            // 1. Change background to the selected sprite
            if (backgroundImage != null && selectedBackground != null)
                backgroundImage.sprite = selectedBackground;

            // 2. Turn the icon into a black silhouette
            if (iconImage != null)
                iconImage.color = Color.black;
        }
        else
        {
            // 1. Revert background to the normal sprite
            if (backgroundImage != null && normalBackground != null)
                backgroundImage.sprite = normalBackground;

            // 2. Revert icon back to normal full color
            if (iconImage != null)
                iconImage.color = Color.white;
        }
    }
}