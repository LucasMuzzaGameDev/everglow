using UnityEngine;

public class PlayerIdleState : PlayerState
{

    private ParticleSystem movementParticleSystem;
    public PlayerIdleState(PlayerFSM fsm, PlayerController playerController, InputSystem inputSystem, PlayerHealthComponent playerHealthComponent, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm, playerController, inputSystem, playerHealthComponent, animator, animatorBool, isAnimatorTrigger)
    {
    }

    public override void DoChecks()
    {
        base.DoChecks();

        if (movementParticleSystem != null)
            return;

        movementParticleSystem = playerController.movementParticleSystem;
    }

    public override void Enter()
    {
        base.Enter();

        if (!movementParticleSystem.isStopped) movementParticleSystem.Stop();
    }
}