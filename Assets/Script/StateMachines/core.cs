using UnityEngine;

public abstract class Core : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;
    // public playerControl input;
    public stateMacines stateMacines;

    public void setupInstances()
    {
        stateMacines = new stateMacines();

        State[] allChidState = GetComponentsInChildren<State>();
        foreach (State state in allChidState)
        {
            state.SetCore(this);
        }
    }

}

