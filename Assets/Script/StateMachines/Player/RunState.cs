using UnityEngine;

public class RunState : State
{
    public AnimationClip anim;
    public override void Enter()
    {
        animator.Play(anim.name);
    }
    public override void Do()
    {
        // ถ้าผู้เล่นหยุดเดิน (ความเร็วแทบจะเป็นศูนย์) ให้จบ Run
        if (Mathf.Abs(rb.linearVelocity.x) < 0.1f)
        {
            IsComplete = true;
        }
    }
    public override void Exit() { }
}
