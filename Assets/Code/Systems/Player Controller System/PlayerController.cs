using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerHealthComponent))]
public class PlayerController : MonoBehaviour
{
    [field: Header("Movement")]
    [field: SerializeField] public bool canMove { get; private set; } = true;
    [field: SerializeField] public float movementSpeed { get; private set; } = 5f;

    [field: Header("Dash")]
    [SerializeField] private string dashLayerName = "PlayerDash";
    [field: SerializeField] public SoundRef dashSound { get; private set; }
    [field: SerializeField] public float dashForce { get; private set; } = 20f;
    [field: SerializeField] public float dashDuration { get; private set; } = 0.2f;
    [field: SerializeField] public float dashCooldown { get; private set; } = 1f;
    [field: SerializeField] public bool canDash { get; private set; } = true;

    public Vector2 LastMoveDirection { get; private set; } = Vector2.right;
    public float NextDashTime { get; set; }
    public bool CanDashNow => Time.time >= NextDashTime;


    [field: SerializeField] public Transform particlePivot { get; private set; }
    [field: SerializeField] public ParticleSystem dashParticleSystem { get; private set; }
    [field: SerializeField] public ParticleSystem movementParticleSystem { get; private set; }
    [field: SerializeField] public BoxCollider2D boxCollider { get; private set; }

    public SpriteRenderer spriteRenderer { get; private set; }
    public Rigidbody2D rb { get; private set; }


    private PlayerFSM playerFSM;
    private PlayerHealthComponent playerHealthComponent;
    private Animator animator;


    private InputSystem inputSystem;

    private int normalLayer;
    private int dashLayer;

    public void SetDashPhasing(bool on)
    {
        gameObject.layer = on ? dashLayer : normalLayer;
    }

    public void GrantInvulnerability(float seconds) => StartCoroutine(InvulnRoutine(seconds));

    private void Awake()
    {
        normalLayer = gameObject.layer;
        dashLayer = LayerMask.NameToLayer(dashLayerName);

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        playerHealthComponent = GetComponent<PlayerHealthComponent>();
    }

    private void Start()
    {
        inputSystem = InputSystem.Instance;
        CreateStates();
    }

    private void Update()
    {
        playerFSM?.Update();

        if (inputSystem != null && inputSystem.MoveInput != Vector2.zero)
            LastMoveDirection = inputSystem.MoveInput.normalized;
    }
    private void FixedUpdate() => playerFSM?.FixedUpdate();

    private void CreateStates()
    {
        if (playerFSM == null) playerFSM = new PlayerFSM();

        playerFSM.Add((int)PlayerStatesEnum.IDLE, new PlayerIdleState(playerFSM, this, inputSystem, playerHealthComponent, animator));
        playerFSM.Add((int)PlayerStatesEnum.MOVING, new PlayerMovingState(playerFSM, this, inputSystem, playerHealthComponent, animator));
        playerFSM.Add((int)PlayerStatesEnum.DASHING, new PlayerDashState(playerFSM, this, inputSystem, playerHealthComponent, animator));
        playerFSM.SetCurrentState(playerFSM.GetState((int)PlayerStatesEnum.IDLE));
    }

    private IEnumerator InvulnRoutine(float seconds)
    {
        playerHealthComponent.Invulnerable = true;
        yield return new WaitForSeconds(seconds);
        playerHealthComponent.Invulnerable = false;
    }
}
