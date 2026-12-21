using System.Collections;
using UnityEngine;

[RequireComponent(typeof(XpOrbObjectPool))]
public class XpOrbSystem : MonoBehaviour
{
    public static XpOrbSystem Instance;

    [Header("Testing")]
    [SerializeField] private Transform testPlayer;
    [SerializeField] private bool autoSpawnOnStart;
    [Tooltip("Orbs per burst")]
    [SerializeField] private int burstCount = 30;
    [Tooltip("Seconds between bursts while auto spawning")]
    [SerializeField] private float burstInterval = 1f;
    [Tooltip("Spawn ring around the player. Keep min above the magnet radius")]
    [SerializeField] private float minDistance = 4f;
    [SerializeField] private float maxDistance = 8f;
    [SerializeField] private Vector2 valueRange = new Vector2(1f, 10f);

    private XpOrbObjectPool xpOrbObjectPool;
    private Coroutine autoSpawnRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        xpOrbObjectPool = GetComponent<XpOrbObjectPool>();
    }

    private void Start()
    {
        if (autoSpawnOnStart)
            StartAutoSpawn();
    }

    private void Update()
    {
        // B = one burst, N = toggle auto spawn
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.bKey.wasPressedThisFrame) SpawnBurst();
        if (keyboard.nKey.wasPressedThisFrame) ToggleAutoSpawn();
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.B)) SpawnBurst();
        if (Input.GetKeyDown(KeyCode.N)) ToggleAutoSpawn();
#endif
    }

    public void Spawn(Vector2 position, float value)
    {
        xpOrbObjectPool.Spawn(position, value);
    }

    [ContextMenu("Spawn Burst")]
    public void SpawnBurst()
    {
        if (testPlayer == null) return;

        for (int i = 0; i < burstCount; i++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            float distance = Random.Range(minDistance, maxDistance);
            Vector2 pos = (Vector2)testPlayer.position + dir * distance;

            Spawn(pos, Random.Range(valueRange.x, valueRange.y));
        }
    }

    [ContextMenu("Toggle Auto Spawn")]
    public void ToggleAutoSpawn()
    {
        if (autoSpawnRoutine != null) StopAutoSpawn();
        else StartAutoSpawn();
    }

    private void StartAutoSpawn()
    {
        if (autoSpawnRoutine == null)
            autoSpawnRoutine = StartCoroutine(AutoSpawnRoutine());
    }

    private void StopAutoSpawn()
    {
        if (autoSpawnRoutine == null) return;

        StopCoroutine(autoSpawnRoutine);
        autoSpawnRoutine = null;
    }

    private IEnumerator AutoSpawnRoutine()
    {
        var wait = new WaitForSeconds(burstInterval);

        while (true)
        {
            SpawnBurst();
            yield return wait;
        }
    }
}