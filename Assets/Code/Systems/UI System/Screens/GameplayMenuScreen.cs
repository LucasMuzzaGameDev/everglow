using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class GameplayMenuScreen : UIScreen
{
    [SerializeField] private XpSystem xpSystem;

    private RunTimer runTimer;

    private VisualElement headerContainer;
    private VisualElement progressBarContainer;
    private ProgressBar xpProgressBar;
    private Label timerLabel;

    protected override void Awake()
    {
        base.Awake();

        headerContainer = rootVisualElement.Q<VisualElement>();
        progressBarContainer = headerContainer.Q<VisualElement>("progressBarContainer");
        xpProgressBar = progressBarContainer.Q<ProgressBar>("xpProgressBar");
        timerLabel = headerContainer.Q<Label>("timerLabel");

        xpProgressBar.lowValue = 0f;
    }

    protected override void Start()
    {
        base.Start();

        runTimer = RunTimer.Instance;

        xpSystem.OnXpChanged += UpdateXpBar;
        UpdateXpBar(xpSystem.CurrentXp, xpSystem.XpToNext); // show the starting state

        if (runTimer != null)
        {
            runTimer.OnSecondChanged += UpdateTimerLabel;
            UpdateTimerLabel(0); // show 00:00 before the first tick
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (xpSystem != null)
            xpSystem.OnXpChanged -= UpdateXpBar;

        if (runTimer != null)
            runTimer.OnSecondChanged -= UpdateTimerLabel;
    }

    private void UpdateXpBar(float currentXp, float xpToNext)
    {
        // The bar's range changes with each level, and the value is the carried-over progress
        xpProgressBar.highValue = xpToNext;
        xpProgressBar.value = currentXp;
        xpProgressBar.title = $"{Mathf.FloorToInt(currentXp)} / {Mathf.FloorToInt(xpToNext)}";
    }

    private void UpdateTimerLabel(int elapsedSeconds)
    {
        timerLabel.text = runTimer.GetFormattedTime();
    }
}