using UnityEngine;

public class PlayerDashState : PlayerState
{

    private float originalGravityScale;
    private int dashDir;

    public PlayerDashState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // dashDir value is to fix the player direction while dashing
        dashDir = player.moveInput.x != 0 ? (int)player.moveInput.x : player.facingDirection;
        stateTimer = player.dashDuration;
        originalGravityScale = entityStateRigidbody.gravityScale;
        // Setting gravity to zero for better DASH feeling.
        entityStateRigidbody.gravityScale = 0;
    }

    public override void Update()
    {
        base.Update();
        CancelDash();
        // Dash effect
        player.SetVelocity(player.dashSpeed * dashDir, 0);

        if (stateTimer < 0)
        {
            if (player.groundDetected)
            {
                stateMachine.ChangeState(player.idleState);
            }
            else
            {
                stateMachine.ChangeState(player.fallState);
            }

        }
    }

    public override void Exit()
    {
        base.Exit();
        // We do this so Player wont fly away if it exits dash state in mid air.
        player.SetVelocity(0, 0);
        // Fixing no gravity at exit time.
        entityStateRigidbody.gravityScale = originalGravityScale;
    }

    private void CancelDash()
    {
        if (player.wallDetected) {
            if (player.groundDetected) {
                stateMachine.ChangeState(player.idleState);
            } else {
                stateMachine.ChangeState(player.wallSlideState);
            }       
        }
    }

}


