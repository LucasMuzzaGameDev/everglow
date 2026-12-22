using UnityEngine;
using UnityEngine.Pool;

public class DamageNumberSystem : MonoBehaviour
{
    public static DamageNumberSystem Instance { get; private set; }

    [SerializeField] private DamageNumber prefab;
    [SerializeField] private Canvas worldCanvas;
    [SerializeField] private int defaultCapacity = 30;
    [SerializeField] private int maxSize = 100;

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color critColor = new Color(1f, 0.85f, 0.2f);

    private IObjectPool<DamageNumber> pool;

    private void Awake()
    {
        Instance = this;

        pool = new ObjectPool<DamageNumber>
        (
            CreateNumber,
            n => n.gameObject.SetActive(true),
            n => n.gameObject.SetActive(false),
            n => Destroy(n.gameObject),
            true, defaultCapacity, maxSize
            );
    }

    public void Show(Vector3 worldPos, float amount, bool crit = false)
    {
        DamageNumber number = pool.Get();
        number.Play(worldPos, amount, crit ? critColor : normalColor, crit);
    }

    private DamageNumber CreateNumber()
    {
        DamageNumber number = Instantiate(prefab, worldCanvas.transform, false);
        number.Init(pool);
        return number;
    }
}