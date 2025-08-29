using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {}

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, entityStateRigidbody.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        // This check will stop player from moving towards wall if detected.
        if (player.moveInput.x == player.facingDirection && player.wallDetected)
        {
            return;
        }

        if (player.moveInput.x != 0)
        {
            stateMachine.ChangeState(player.moveState);
        }

    }
}
