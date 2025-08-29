using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected string animationBoolName;

    protected Animator entityStateAnimator;
    protected Rigidbody2D entityStateRigidbody;

    protected float stateTimer;
    protected bool animationTriggerCalled;

    public EntityState(StateMachine stateMachine, string animationBoolName)
    {
        this.stateMachine = stateMachine;
        this.animationBoolName = animationBoolName;
    }

    public virtual void Enter()
    {
        entityStateAnimator.SetBool(animationBoolName, true);
        ResetAnimationTrigger();
    }

    public virtual void Update()
    {
        // General state timer for every state in need.
        stateTimer -= Time.deltaTime;
        UpdateAnimationParameters();
    }

    public virtual void Exit()
    {
        entityStateAnimator.SetBool(animationBoolName, false);
    }

    public void AnimationTrigger()
    {
        animationTriggerCalled = true;
    }

    private void ResetAnimationTrigger()
    {
        animationTriggerCalled = false;
    }

    public virtual void UpdateAnimationParameters()
    {
        
    }

}
