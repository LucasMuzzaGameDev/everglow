using UnityEngine;

public class FloatingComponent : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private bool shouldRandomizeTheStartingPos;
    [Tooltip("How far it moves above and below the start position")]
    [SerializeField, Min(0f)] private float amplitude = 0.25f;

    [Tooltip("Full up-and-down cycles per second")]
    [SerializeField, Min(0f)] private float frequency = 0.5f;

    [Tooltip("One cycle: time 0 to 1, value -1 (bottom) to 1 (top)")]
    [SerializeField]
    private AnimationCurve curve = new AnimationCurve
    (
        new Keyframe(0f, -1f),
        new Keyframe(0.5f, 1f),
        new Keyframe(1f, -1f)
    );

    [Tooltip("Offsets the cycle so several objects don't move in sync")]
    [SerializeField, Range(0f, 1f)] private float phaseOffset;

    private Vector3 startPosition;
    private float phase;

    private void OnEnable()
    {
        startPosition = transform.localPosition;
        phase = 0f;

        if (shouldRandomizeTheStartingPos)
            phase = Random.value;
    }

    private void Update()
    {
        // Accumulating the phase avoids jumps when you change frequency in Play mode
        phase = Mathf.Repeat(phase + frequency * Time.deltaTime, 1f);

        float t = Mathf.Repeat(phase + phaseOffset, 1f);
        float offset = curve.Evaluate(t) * amplitude;

        transform.localPosition = startPosition + Vector3.up * offset;
    }

    private void OnDisable()
    {
        transform.localPosition = startPosition;
    }
}