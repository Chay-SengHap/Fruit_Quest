using UnityEngine;

/// <summary>
/// Oscillates a pivot transform back and forth around the Z axis like a pendulum.
/// </summary>
public class SwingingTrap : MonoBehaviour
{
    [SerializeField] private float maxAngle = 45f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float phaseOffset = 0f;

    private float startZ;

    private void Awake()
    {
        startZ = transform.localEulerAngles.z;
    }

    private void Update()
    {
        float angle = startZ + maxAngle * Mathf.Sin(Time.time * speed + phaseOffset);
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
}
