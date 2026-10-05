using UnityEngine;

public class JumpState : State
{
    public AnimationClip anim;
    public override void Enter()
    {
        animator.Play(anim.name);
    }
    public override void Do()
    {
        // ถ้าความเร็วแนวตั้งลดลงมาจนติดลบหรือเป็นศูนย์ (ถึงจุดสูงสุดแล้ว) ให้จบ Jump
        if (rb.linearVelocity.y <= 0.01f)
        {
            IsComplete = true;
        }
    }
    public override void Exit() { }
}
