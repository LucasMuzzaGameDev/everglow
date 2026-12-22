using UnityEngine;

public class PlayerMovingState : PlayerState
{
    private ParticleSystem movementParticleSystem;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    public PlayerMovingState(PlayerFSM fsm, PlayerController playerController, InputSystem inputSystem, PlayerHealthComponent playerHealthComponent, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm, playerController, inputSystem, playerHealthComponent, animator, animatorBool, isAnimatorTrigger)
    {
    }

    public override void DoChecks()
    {
        base.DoChecks();

        if (movementParticleSystem != null && spriteRenderer != null && rb != null)
            return;

        movementParticleSystem = playerController.movementParticleSystem;
        spriteRenderer = playerController.spriteRenderer;
        rb = playerController.rb;
    }

    public override void Enter()
    {
        base.Enter();

        Logger.Debug(true, "PlayerState", $"Entered: Moving State");
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if (inputSystem.MoveInput == Vector2.zero)
        {
            //TODO: stop effects on movement and particles
            rb.linearVelocity = Vector2.zero;

            if (!movementParticleSystem.isStopped) movementParticleSystem.Stop();
            _fsm.SetCurrentState(_fsm.GetState((int)PlayerStatesEnum.IDLE));
            return;
        }

        if (inputSystem.MoveInput.x != 0)
        {
            bool facingLeft = inputSystem.MoveInput.x < 0;
            spriteRenderer.flipX = facingLeft;
            playerController.particlePivot.localRotation = Quaternion.Euler(0f, facingLeft ? 0 : 180f, 0f);
        }

        //TODO: add squeeze and strech for walking and particles
        if (!movementParticleSystem.isPlaying) movementParticleSystem.Play();
        rb.linearVelocity = new Vector2(inputSystem.MoveInput.x, inputSystem.MoveInput.y).normalized * playerController.movementSpeed;
    }

    public override void Exit()
    {
        base.Exit();

        Logger.Debug(true, "PlayerState", $"Exited moving state");
    }
}