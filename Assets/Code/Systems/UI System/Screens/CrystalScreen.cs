using UnityConsole;
using UnityEngine.UIElements;

public class CrystalScreen : UIScreen
{
    private float progressBarHighValue;
    private float progressBarLowValue;
    private CrystalHealthComponent crystalHealthComponent;

    private VisualElement headerContainer;
    private VisualElement progressBarContainer;
    private ProgressBar healthProgressBar;

    protected override void Awake()
    {
        base.Awake();

        crystalHealthComponent = GetComponent<CrystalHealthComponent>();
        crystalHealthComponent.OnCrystalDamaged += LoseHealth;

        headerContainer = rootVisualElement.Q<VisualElement>("headerContainer");
        progressBarContainer = headerContainer.Q<VisualElement>("progressBarContainer");
        healthProgressBar = progressBarContainer.Q<ProgressBar>("healthProgressBar");

        healthProgressBar.value = crystalHealthComponent.MaxHealth;
        progressBarHighValue = crystalHealthComponent.MaxHealth;
        healthProgressBar.title = $"{progressBarHighValue}/{progressBarHighValue}";
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (crystalHealthComponent == null)
            return;

        crystalHealthComponent.OnCrystalDamaged -= LoseHealth;
    }

    private void LoseHealth(float healthAmount)
    {
        healthProgressBar.value -= healthAmount;
        healthProgressBar.title = $"{healthProgressBar.value}/ {progressBarHighValue}";
    }

    private void Reset()
    {
        healthProgressBar.value = progressBarHighValue;
    }
}
