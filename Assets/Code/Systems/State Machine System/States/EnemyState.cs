using UnityEngine;

public class EnemyState : State
{
    protected Animator animator;
    protected string animatorBool;
    protected bool isAnimatorTrigger = false;
    protected float _startTime;
    public EnemyState(FSM fsm, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm)
    {
        this.animator = animator;
        this.animatorBool = animatorBool;
        this.isAnimatorTrigger = isAnimatorTrigger;
    }

    public override void Enter()
    {
        DoChecks();

        _startTime = Time.time;

        if (animatorBool == null)
            return;

        if (!isAnimatorTrigger)
        {
            animator.SetBool(animatorBool, true);
        }
        else
        {
            animator.SetTrigger(animatorBool);
        }

        base.Enter();
    }

    public override void Exit()
    {
        if (!isAnimatorTrigger)
        {
            animator.SetBool(animatorBool, false);
        }
        else
        {
            animator.ResetTrigger(animatorBool);
        }

        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void FixedUpdate()
    {
        DoChecks();
        base.FixedUpdate();
    }

    public virtual void DoChecks()
    {

    }
}