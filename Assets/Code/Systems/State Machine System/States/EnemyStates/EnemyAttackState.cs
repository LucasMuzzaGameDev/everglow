using UnityEngine;

public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(FSM fsm, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm, animator, animatorBool, isAnimatorTrigger)
    {
    }
}