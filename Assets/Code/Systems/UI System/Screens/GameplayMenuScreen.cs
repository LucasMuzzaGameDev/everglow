using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class GameplayMenuScreen : UIScreen
{
    [SerializeField] private XpSystem xpSystem;

    private VisualElement headerContainer;
    private VisualElement progressBarContainer;
    private ProgressBar xpProgressBar;

    protected override void Awake()
    {
        base.Awake();

        headerContainer = rootVisualElement.Q<VisualElement>();
        progressBarContainer = headerContainer.Q<VisualElement>("progressBarContainer");
        xpProgressBar = progressBarContainer.Q<ProgressBar>("xpProgressBar");

        xpProgressBar.lowValue = 0f;
    }

    protected override void Start()
    {
        base.Start();

        xpSystem.OnXpChanged += UpdateXpBar;
        UpdateXpBar(xpSystem.CurrentXp, xpSystem.XpToNext); // show the starting state
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (xpSystem != null)
            xpSystem.OnXpChanged -= UpdateXpBar;
    }

    private void UpdateXpBar(float currentXp, float xpToNext)
    {
        // The bar's range changes with each level, and the value is the carried-over progress
        xpProgressBar.highValue = xpToNext;
        xpProgressBar.value = currentXp;
        xpProgressBar.title = $"{Mathf.FloorToInt(currentXp)} / {Mathf.FloorToInt(xpToNext)}";
    }
}