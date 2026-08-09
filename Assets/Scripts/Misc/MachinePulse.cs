using UnityEngine;

public class MachinePulse : MonoBehaviour
{
    [Header("Machine Settings")]
    public float pulseSpeed = 5f;       // Faster than a heartbeat
    public float verticalSquash = 0.1f;  // How much it compresses down
    public float horizontalStretch = 0.05f; // How much it bulges out

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        // Using Absolute value creates a sharp, mechanical "bounce" rather than a smooth wave
        float rawWave = Mathf.Abs(Mathf.Sin(Time.time * pulseSpeed));

        // Squash down on Y, bulge out on X and Z (Preserves volume)
        float changeY = rawWave * verticalSquash;
        float changeXZ = rawWave * horizontalStretch;

        transform.localScale = new Vector3(
            initialScale.x + changeXZ,
            initialScale.y - changeY,
            initialScale.z + changeXZ
        );
    }
}