using UnityEngine;
using UnityEngine.Tilemaps;

public class FadeTrap : Trap
{
    public Tilemap tilemap;
    
    [Header("Fade Settings")]
    [Tooltip("ค่าความโปร่งใสเป้าหมาย (0 = หายไปเลย)")]
    public float fadeAlpha = 0f; 
    [Tooltip("ความเร็วในการจางลงและกลับมาทึบ")]
    public float fadeSpeed = 5f; 

    private float originalAlpha; // เอาไว้เก็บค่าความทึบตอนเริ่มต้น

    protected override void Start()
    {
        base.Start();
        if(tilemap != null)
        {
            // เก็บค่าความทึบเดิมของ Tilemap ไว้ (ปกติคือ 1)
            originalAlpha = tilemap.color.a;
        }
    }

    public override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);
    }

    public override void OnTriggerExit2D(Collider2D other)
    {
        base.OnTriggerExit2D(other);
    }

    protected override void Update()
    {
        if (tilemap == null) return;

        // ถ้าผู้เล่นเหยียบอยู่ (IsTrapStart) ให้เป้าหมายคือ fadeAlpha
        // ถ้าผู้เล่นไม่อยู่ ให้เป้าหมายคือ originalAlpha (ค่าเดิม)
        float targetAlpha = IsTrapStart ? fadeAlpha : originalAlpha;

        // ดึงสีปัจจุบัน
        Color currentColor = tilemap.color;

        // ค่อยๆ เปลี่ยนค่า Alpha ไปหาเป้าหมาย (จางลง หรือ ทึบขึ้น)
        float newAlpha = Mathf.Lerp(currentColor.a, targetAlpha, fadeSpeed * Time.deltaTime);

        // เซ็ตสีใหม่กลับไป
        tilemap.color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);
    }
}