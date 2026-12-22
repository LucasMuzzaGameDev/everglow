using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class PlayerState : State
{
    protected InputSystem inputSystem;
    protected PlayerController playerController;
    protected PlayerHealthComponent playerHealthComponent;

    protected Animator animator;
    protected string animatorBool;
    protected bool isAnimatorTrigger = false;
    protected float _startTime;
    public PlayerState(PlayerFSM fsm, PlayerController playerController, InputSystem inputSystem,
        PlayerHealthComponent playerHealthComponent, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm)
    {
        this.inputSystem = inputSystem;
        this.playerController = playerController;
        this.playerHealthComponent = playerHealthComponent;

        this.animator = animator;
        this.animatorBool = animatorBool;
        this.isAnimatorTrigger = isAnimatorTrigger;
    }

    public virtual void DoChecks()
    {
        if (inputSystem == null)
        {
            inputSystem = InputSystem.Instance;
        }

        inputSystem.OnDashPerformed += SetDashState;
    }

    public override void Enter()
    {
        DoChecks();
        base.Enter();

        _startTime = Time.time;

        if (animator == null || animatorBool == null)
            return;

        if (!isAnimatorTrigger)
        {
            animator.SetBool(animatorBool, true);
        }
        else
        {
            animator.SetTrigger(animatorBool);
        }
    }

    public override void Exit()
    {
        if (inputSystem != null)
            inputSystem.OnDashPerformed -= SetDashState;

        if (animator != null && animatorBool != null)
        {
            if (!isAnimatorTrigger) animator.SetBool(animatorBool, false);
            else animator.ResetTrigger(animatorBool);
        }

        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        var target = _fsm.GetState((int)(inputSystem.MoveInput != Vector2.zero ? PlayerStatesEnum.MOVING : PlayerStatesEnum.IDLE));

        if (_fsm.currentState != target)
            _fsm.SetCurrentState(target);
    }

    private void SetDashState()
    {
        if (!playerController.CanDashNow) return;
        _fsm.SetCurrentState(_fsm.GetState((int)PlayerStatesEnum.DASHING));
    }
}