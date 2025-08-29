using UnityEngine;

public class PlayerJumpState : PlayerAiredState
{
    public PlayerJumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(entityStateRigidbody.linearVelocity.x, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();
        // Falling should not cancel jump attack state because of the y velocity.
        if (entityStateRigidbody.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState)
        {
            stateMachine.ChangeState(player.fallState);
        }
    }
}
