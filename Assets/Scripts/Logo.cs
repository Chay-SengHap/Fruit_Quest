using UnityEngine;

public class LogoAnimator : MonoBehaviour
{
    [Header("Pop-In Entrance")]
    [SerializeField] private float popDuration = 0.45f;

    [Header("Idle Loop")]
    [SerializeField] private float floatAmplitude = 8f;
    [SerializeField] private float floatSpeed = 2.2f;
    [SerializeField] private float pulseAmount = 0.03f;
    [SerializeField] private float tiltDegrees = 1.5f;

    private RectTransform rectTransform;
    private Vector2 startPos;
    private Vector3 startScale;
    private float elapsed;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPos = rectTransform.anchoredPosition;
        startScale = rectTransform.localScale;
    }

    private void OnEnable()
    {
        elapsed = 0f;
        rectTransform.localScale = Vector3.zero;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        // 1. Pop-in overshoot (0 -> 1.08 -> 1.0)
        float popScale = 1f;
        if (elapsed < popDuration)
        {
            float t = elapsed / popDuration;
            popScale = Mathf.Sin(t * Mathf.PI * 0.5f) + Mathf.Sin(t * Mathf.PI) * 0.12f;
        }

        // 2. Smooth idle float, pulse & tilt
        float idleT = elapsed * floatSpeed;
        float yOffset = Mathf.Sin(idleT) * floatAmplitude;
        float pulse = 1f + Mathf.Sin(idleT * 0.9f) * pulseAmount;
        float zAngle = Mathf.Sin(idleT * 0.7f) * tiltDegrees;

        rectTransform.anchoredPosition = startPos + new Vector2(0f, yOffset);
        rectTransform.localScale = startScale * (popScale * pulse);
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, zAngle);
    }
}