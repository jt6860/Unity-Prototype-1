using UnityEngine;

public class DayNight : MonoBehaviour
{
    [Tooltip("Time in seconds for a full 360° rotation (one day).")]
    public float dayLengthInSeconds = 120f;

    private void Update()
    {
        // Calculate rotation speed: 360 degrees per dayLengthInSeconds
        float rotationSpeed = 360f / dayLengthInSeconds;

        // Rotate around the X axis to simulate the sun moving across the sky
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}