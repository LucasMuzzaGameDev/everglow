using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityConsole;

[ConsoleContainer("runTimer")]
public class RunTimer : MonoBehaviour
{
    public static RunTimer Instance { get; private set; }

    /// <summary>Fires once per whole second, with the elapsed seconds. Use it to update UI.</summary>
    public event Action<int> OnSecondChanged;

    /// <summary>Fires once when the timer reaches the run duration (boss time).</summary>
    public event Action OnDurationReached;

    public float ElapsedTime { get; private set; }
    public float RemainingTime => Mathf.Max(0f, runDuration - ElapsedTime);
    public float Progress => Mathf.Clamp01(ElapsedTime / runDuration);
    public bool IsRunning { get; private set; }
    public bool IsFinished { get; private set; }

    [Header("Run")]
    [Tooltip("Run length in seconds. 1800 = 30 minutes")]
    [SerializeField] private float runDuration = 1800f;
    [SerializeField] private bool autoStart = true;

    [Tooltip("Keep counting after the duration is reached (for infinite mode)")]
    [SerializeField] private bool keepCountingAfterEnd = false;

    [SerializeField] private bool showDebugLogs = true;

    private float timeMultiplier = 1f;
    private int lastWholeSecond = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ResetTimer();

        if (autoStart)
            StartTimer();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Update()
    {
        if (!IsRunning)
            return;

        if (GameManagerSystem.Instance != null &&
            GameManagerSystem.Instance.IsGamePaused)
        {
            return;
        }

        if (SceneManager.GetActiveScene().name == "MainMenu")
            return;

        ElapsedTime += Time.deltaTime * timeMultiplier;

        int wholeSecond = Mathf.FloorToInt(ElapsedTime);
        if (wholeSecond != lastWholeSecond)
        {
            lastWholeSecond = wholeSecond;
            OnSecondChanged?.Invoke(wholeSecond);
        }

        if (!IsFinished && ElapsedTime >= runDuration)
            FinishRun();
    }

    public void StartTimer()
    {
        IsRunning = true;
    }

    public void StopTimer()
    {
        IsRunning = false;
    }

    public void ResetTimer()
    {
        ElapsedTime = 0f;
        lastWholeSecond = -1;
        timeMultiplier = 1f;
        IsFinished = false;
        IsRunning = false;

        Logger.Debug(
            isEnabled: showDebugLogs,
            category: "RunTimer",
            message: $"Reset: {GetFormattedTime()} / {FormatTime(runDuration)}"
        );
    }

    private void FinishRun()
    {
        IsFinished = true;

        if (!keepCountingAfterEnd)
        {
            ElapsedTime = runDuration; // stop exactly at the limit
            IsRunning = false;
        }

        Logger.Debug(
            isEnabled: showDebugLogs,
            category: "RunTimer",
            message: "Duration reached"
        );

        OnDurationReached?.Invoke();
    }

    public string GetFormattedTime() => FormatTime(ElapsedTime);

    public string GetFormattedRemainingTime() => FormatTime(RemainingTime);

    public static string FormatTime(float seconds)
    {
        int total = Mathf.FloorToInt(Mathf.Max(0f, seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }

    [ConsoleCommand(name: "set_time", description: "Define o tempo atual da run passando os minutos e os segundos ex: 29 50")]
    public void SetTime(int minutes, int seconds = 0)
    {
        if (minutes < 0 || seconds < 0 || seconds > 59)
        {
            Debug.LogError("[RunTimer] Minutes must be 0 or more and seconds between 0 and 59.");
            return;
        }

        ElapsedTime = Mathf.Min(minutes * 60f + seconds, runDuration);
        lastWholeSecond = Mathf.FloorToInt(ElapsedTime);

        Debug.Log($"[RunTimer] Time set to {GetFormattedTime()}.");
        OnSecondChanged?.Invoke(lastWholeSecond);
    }

    [ConsoleCommand(name: "set_time_speed", description: "Altera a velocidade do timer da run, acelerando ou desacelerando a passagem do tempo")]
    public void SetTimeSpeed(float multiplier)
    {
        if (multiplier < 0f)
        {
            Debug.LogError("[RunTimer] Time multiplier cannot be negative.");
            return;
        }

        timeMultiplier = multiplier;
        Debug.Log($"[RunTimer] Time speed set to {timeMultiplier}x.");
    }

    public float GetTimeMultiplier() => timeMultiplier;
}