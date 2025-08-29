using UnityEngine;

public class EnemyDeadState : EnemyState
{
    private Collider2D enemyCollider;

    public EnemyDeadState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        enemyCollider = enemy.GetComponent<Collider2D>();
    }

    public override void Enter()
    {
        entityStateAnimator.enabled = false;
        enemyCollider.enabled = false;
        entityStateRigidbody.gravityScale = 12;
        entityStateRigidbody.linearVelocity = new Vector2(entityStateRigidbody.linearVelocity.x, 15);
        stateMachine.SwitchOffStateMachine();  
    }

    
}
