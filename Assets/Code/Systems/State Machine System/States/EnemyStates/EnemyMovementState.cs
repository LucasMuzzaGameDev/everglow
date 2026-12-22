using UnityEngine;

public class EnemyMovementState : EnemyState
{
    public EnemyMovementState(FSM fsm, Animator animator, string animatorBool = null, bool isAnimatorTrigger = false) : base(fsm, animator, animatorBool, isAnimatorTrigger)
    {
    }
}