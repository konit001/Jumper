using UnityEngine;

public class FallState : State
{
    public AnimationClip anim;
    public override void Enter()
    {
        animator.Play(anim.name);
    }
    public override void Do()
    {
        // ถ้าความเร็วแนวตั้งหยุดนิ่ง (แตะพื้น) ให้จบ Fall
        if (Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            IsComplete = true;
        }
    }
    public override void Exit() { }
}
