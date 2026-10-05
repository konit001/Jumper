using UnityEngine;

public class IdleState : State
{
    public AnimationClip anim;
    public override void Enter()
    {
        animator.Play(anim.name);
    }
    public override void Do()
    {
        // ถ้าผู้เล่นเริ่มเคลื่อนที่ (ความเร็วมากกว่า 0.1) ให้จบ Idle
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            IsComplete = true;
        }
    }
    public override void Exit() { }
}
