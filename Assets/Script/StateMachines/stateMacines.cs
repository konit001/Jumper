using UnityEngine;

public class stateMacines
{
    public State state;

    public void set(State newState , bool forceReset = false )
    {
        if(state != newState || forceReset)
        {
            state?.Exit();
            state = newState;
            state?.initialise();
            state?.Enter();
        }
    }

}
