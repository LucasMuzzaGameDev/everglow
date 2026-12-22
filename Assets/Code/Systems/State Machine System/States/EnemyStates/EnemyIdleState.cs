using UnityEngine;

public class EnemyIdleState : EnemyState
{
    public EnemyIdleState(FSM fsm, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm, animator, animatorBool, isAnimatorTrigger)
    {
    }
}