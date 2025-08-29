using UnityEngine;

public class EnemyStunnedState : EnemyState
{
    private EnemyVFX enemyVFX;
    public EnemyStunnedState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        enemyVFX = enemy.GetComponent<EnemyVFX>();
    }

    public override void Enter()
    {
        base.Enter();
        enemyVFX.EnableAttackAlert(false);
        enemy.EnableCounterWindow(false);
        stateTimer = enemy.stunDuration;
        entityStateRigidbody.linearVelocity = new Vector2(enemy.stunVelocity.x * -enemy.facingDirection, enemy.stunVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer <= 0)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
