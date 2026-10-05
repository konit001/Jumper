using UnityEngine;

public class HitState : State
{
    public AnimationClip anim;
    public override void Enter()
    {
        animator.Play(anim.name);
    }
    public override void Do()
    {
        IsComplete = true;
    }
    public override void Exit() { }
}
