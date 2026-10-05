using UnityEngine;

public class UpDownTrap : Trap
{
    public GameObject Trap;

    [Header("Patrol Settings")]
    public float patrolDistanceUp;
    public float patrolDistanceDown;
    public float moveSpeed = 3f;

    private float startPoint;   // ตำแหน่ง Y ตั้งต้น
    private float patrolDir = 1f; // 1 = ขึ้น, -1 = ลง
    public GameObject TriggerBox;

    protected override void Start()
    {
        base.Start();
        startPoint = Trap.transform.position.y;
    }

    protected override void Update()
    {
        if (!IsTrapStart) return;

        float topPos = startPoint + patrolDistanceUp;
        float bottomPos = startPoint - patrolDistanceDown;

        bool hitTop = Trap.transform.position.y >= topPos && patrolDir > 0f;
        bool hitBottom = Trap.transform.position.y <= bottomPos && patrolDir < 0f;

        if (hitTop || hitBottom)
        {
            flip();
            return;
        }

        Trap.transform.position += Vector3.up * (moveSpeed * patrolDir * Time.deltaTime);
    }
    public override void OnTriggerExit2D(Collider2D other)
    {
        // ปล่อยว่างไว้เลย (Override) เพื่อลบคำสั่งเดินออกของคลาสแม่
        // IsTrapStart จะเป็น true ไปตลอดกาล
    }

    public void flip()
    {
        patrolDir *= -1f;
    }

    protected override void OnDrawGizmosSelected()
    {
        // patrol length (แนวตั้ง)
        Gizmos.color = Color.cyan;
        float originPoint = Application.isPlaying ? startPoint : transform.position.y;
        Vector3 bottomPos = new Vector3(transform.position.x + 1, originPoint - patrolDistanceDown, transform.position.z);
        Vector3 topPos = new Vector3(transform.position.x + 1, originPoint + patrolDistanceUp, transform.position.z);
        Gizmos.DrawLine(bottomPos, topPos);
        Gizmos.DrawLine(bottomPos + Vector3.left * 0.5f, bottomPos + Vector3.right * 0.5f);
        Gizmos.DrawLine(topPos + Vector3.left * 0.5f, topPos + Vector3.right * 0.5f);
    }
}