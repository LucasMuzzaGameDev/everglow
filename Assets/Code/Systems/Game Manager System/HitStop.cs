using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    public static HitStop Instance { get; private set; }

    private float endTime;
    private float previousTimeScale;
    private Coroutine routine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        else
        {
            Destroy(gameObject);
        }
    }

    public void Stop(float duration)
    {
        // Don't start a hit stop while the game is paused
        if (routine == null && GameManagerSystem.Instance.IsGamePaused) return;

        // Overlapping hits extend to the longest one instead of stacking
        endTime = Mathf.Max(endTime, Time.unscaledTime + duration);

        if (routine == null)
            routine = StartCoroutine(Routine());
    }

    private IEnumerator Routine()
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        while (Time.unscaledTime < endTime)
            yield return null;

        Time.timeScale = previousTimeScale;
        routine = null;
    }

    private void OnDisable()
    {
        // Never leave the game frozen if this gets disabled mid-stop
        if (routine == null) return;

        StopCoroutine(routine);
        Time.timeScale = previousTimeScale;
        routine = null;
    }
}