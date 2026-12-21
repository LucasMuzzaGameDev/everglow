using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private bool canMove;
    [SerializeField] private float movementSpeed;

    [Header("Dash")]
    [SerializeField] private SoundRef dashSound;
    [SerializeField] private float dashForce = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private bool canDash = true;

    [SerializeField] private Transform particlePivot;
    [SerializeField] private ParticleSystem dashParticleSystem;
    [SerializeField] private ParticleSystem movementParticleSystem;

    private ParticleSystem playerParticleSystem;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;
    private Rigidbody2D rb;

    private InputSystem inputSystem;

    private Vector2 moveInput;
    private Vector2 lastMoveInput = Vector2.zero;

    private Vector2 dashDirection;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void SubscribeToEvents()
    {
        if (InputSystem.Instance == null)
            return;

        inputSystem.OnDashPerformed += Dash;
    }

    private void UnsubscribeToEvents()
    {
        if (InputSystem.Instance == null)
            return;

        inputSystem.OnDashPerformed -= Dash;
    }

    private void OnDestroy()
    {
        UnsubscribeToEvents();
    }

    private void Start()
    {
        inputSystem = InputSystem.Instance;
        SubscribeToEvents();
    }

    private void FixedUpdate()
    {
        if (inputSystem == null)
            return;


        moveInput = inputSystem.MoveInput;
        Move(moveInput);
    }

    private void Move(Vector2 moveInput)
    {
        if (moveInput == Vector2.zero)
        {
            //TODO: stop effects on movement and particles
            rb.linearVelocity = Vector2.zero;

            if (!movementParticleSystem.isStopped) movementParticleSystem.Stop();
            return;
        }

        lastMoveInput = moveInput;
        if (moveInput.x != 0)
        {
            bool facingLeft = moveInput.x < 0;
            spriteRenderer.flipX = facingLeft;
            particlePivot.localRotation = Quaternion.Euler(0f, facingLeft ? 0 : 180f, 0f);
        }

        //TODO: add squeeze and strech for walking and particles
        if (!movementParticleSystem.isPlaying) movementParticleSystem.Play();
        rb.linearVelocity = new Vector2(moveInput.x, moveInput.y).normalized * movementSpeed;
    }

    private void Dash()
    {
        if (!canDash)
            return;


        //Use the last move input instead
        if (moveInput == Vector2.zero)
        {
            dashDirection = lastMoveInput;
            rb.AddForce(dashDirection * dashForce, ForceMode2D.Force);
            return;
        }


        dashSound.PlayOneShot(transform.position);

        //TODO: add squeeze and strech for dashing and particles


        dashDirection = moveInput;
        rb.AddForce(dashDirection * dashForce, ForceMode2D.Force);

        canDash = false;
        StartCoroutine(DashCooldown());
    }

    private IEnumerator DashCooldown()
    {
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }
}
