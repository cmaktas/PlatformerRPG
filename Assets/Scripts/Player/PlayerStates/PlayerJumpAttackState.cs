using UnityEngine;

public class PlayerJumpAttackState : PlayerState
{

    private bool touchedGround;

    public PlayerJumpAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        touchedGround = false;
        player.SetVelocity(player.jumAttackVelocity.x * player.facingDirection, player.jumAttackVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        if (player.groundDetected && !touchedGround)
        {
            touchedGround = true;
            entityStateAnimator.SetTrigger("jumpAttackTrigger");
            player.SetVelocity(0, entityStateRigidbody.linearVelocity.y);
        }

        if (animationTriggerCalled && player.groundDetected)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }


}
