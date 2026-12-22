using UnityEngine;

public class PlayerDashState : PlayerState
{
    private Vector2 direction;
    private float endTime;

    public PlayerDashState(PlayerFSM fsm, PlayerController playerController, InputSystem inputSystem,
        PlayerHealthComponent playerHealthComponent, Animator animator,
        string animatorBool = null, bool isAnimatorTrigger = false)
        : base(fsm, playerController, inputSystem, playerHealthComponent, animator, animatorBool, isAnimatorTrigger)
    {
    }

    public override void DoChecks()
    {
        if (inputSystem == null)
            inputSystem = InputSystem.Instance;
    }

    public override void Enter()
    {
        base.Enter();

        playerController.SetDashPhasing(true);
        playerHealthComponent.Invulnerable = true;
        playerController.spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);


        // Current input if there is one, otherwise the last direction the player faced
        direction = inputSystem.MoveInput != Vector2.zero ? inputSystem.MoveInput.normalized : playerController.LastMoveDirection;

        endTime = Time.time + playerController.dashDuration;
        playerController.NextDashTime = endTime + playerController.dashCooldown;

        playerController.dashSound.PlayOneShot(playerController.transform.position);
        //TODO: squash and stretch, dash particles
    }

    public override void FixedUpdate()
    {
        playerController.rb.linearVelocity = direction * playerController.dashForce;

        if (Time.time >= endTime)
        {
            var next = inputSystem.MoveInput != Vector2.zero ? PlayerStatesEnum.MOVING : PlayerStatesEnum.IDLE;

            _fsm.SetCurrentState(_fsm.GetState((int)next));
        }
    }

    public override void Exit()
    {
        playerController.SetDashPhasing(false);
        playerHealthComponent.Invulnerable = false;
        playerController.spriteRenderer.color = Color.white;

        playerController.rb.linearVelocity = Vector2.zero;

        base.Exit();
    }
}