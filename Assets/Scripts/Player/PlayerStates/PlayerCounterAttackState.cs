using UnityEngine;

public class PlayerCounterAttackState : PlayerState
{

    private PlayerCombat playerCombat;
    private bool counteredSomebody;

    public PlayerCounterAttackState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        playerCombat = player.GetComponent<PlayerCombat>();
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = playerCombat.GetCounterRecoveryDuration();
        counteredSomebody = playerCombat.CounterAttackPerformed();
        entityStateAnimator.SetBool("counterAttackPerformed", counteredSomebody);
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(0, entityStateRigidbody.linearVelocity.y);

        if (animationTriggerCalled)
        {
            stateMachine.ChangeState(player.idleState);
        }        

        if (stateTimer < 0 && counteredSomebody == false)
        {
            stateMachine.ChangeState(player.idleState);
        }        
            
    }
}
