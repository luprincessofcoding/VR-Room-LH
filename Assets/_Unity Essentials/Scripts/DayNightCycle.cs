using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time Settings")]
    [Tooltip("How many real-time seconds it takes for a full 360-degree day-night cycle.")]
    [SerializeField] private float dayDurationInSeconds = 120f;

    void Update()
    {
        if (dayDurationInSeconds <= 0f) return;

        // Calculate degrees to rotate per second (360 degrees for a full rotation)
        float degreesPerSecond = 360f / dayDurationInSeconds;

        // Rotate the light around the X-axis in world space to simulate the sun moving
        transform.Rotate(Vector3.right, degreesPerSecond * Time.deltaTime, Space.World);
    }
}
