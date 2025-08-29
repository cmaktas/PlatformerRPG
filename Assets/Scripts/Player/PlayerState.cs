public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet input;
    
    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;
        entityStateAnimator = player.entityAnimator;
        entityStateRigidbody = player.entityRigidBody;
        input = player.playerInput;
    }

    public override void Update()
    {
        base.Update();
        
        // Dash state entering logic is here because we can enter Dash state from any state.
        if (input.Player.Dash.WasPerformedThisFrame() && CanDash())
        {
        stateMachine.ChangeState(player.dashState);
        }
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        // This is for jump/fall blend tree which checks yVelocity for decision
        entityStateAnimator.SetFloat("yVelocity", entityStateRigidbody.linearVelocity.y);
    }
    
    private bool CanDash()
    {
        if (player.wallDetected || stateMachine.currentState == player.dashState)
        {
            return false;
        }
        return true;
    }
}
