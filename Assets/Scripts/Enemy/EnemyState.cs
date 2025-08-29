using UnityEngine;

public class EnemyState : EntityState
{
    protected Enemy enemy;

    public EnemyState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.enemy = enemy;
        entityStateAnimator = enemy.entityAnimator;
        entityStateRigidbody = enemy.entityRigidBody;
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        float battleAnimSpeedMultiplier = enemy.battleMoveSpeed / enemy.moveSpeed;
        entityStateAnimator.SetFloat("battleAnimSpeedMultiplier", battleAnimSpeedMultiplier);
        entityStateAnimator.SetFloat("moveAnimSpeedMultiplier", enemy.moveAnimSpeedMultiplier);
        entityStateAnimator.SetFloat("xVelocity", entityStateRigidbody.linearVelocity.x);
    }

}
