using UnityEngine;

public class PlayerFallState : PlayerAiredState
{
    public PlayerFallState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        // Returns to idle state if a ground detected while falling
        if (player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
        }
        // Enters wall slide mode if a wall detected while falling
        if (player.wallDetected)
        {
            stateMachine.ChangeState(player.wallSlideState);
        }
    }

   
}
