using UnityEngine;

public abstract class State : MonoBehaviour
{
    public bool IsComplete { get; protected set; }
    protected float StartTime;
    protected float time => Time.time - StartTime;
    protected Animator animator => core.animator;
    protected Rigidbody2D rb => core.rb;
    // protected playerControl input => core.input;
    protected Core core;

    public stateMacines macine;
    public State parent;
    public State state => macine.state;

    protected void set(State newState, bool forceReset = false)
    {
        macine.set(newState,forceReset);
    }
    public void SetCore(Core _core)
    {
        core = _core;
    }

    public void initialise()
    {
        IsComplete = false;
        StartTime = Time.time;
    }

    public virtual void Enter() { }
    public virtual void Do() { }
    public virtual void FixDo() { }
    public virtual void Exit() { }
    
    public void DoBranch()
    {
        Do();
        state?.DoBranch();
    }

    public void FixedDoBranch()
    {
        FixDo();
        state?.FixedDoBranch();
    }
}
