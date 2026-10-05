using UnityEngine;
public class PlayerController : Core, ISaveable
{
    public static PlayerController instance;
    [Header("Movement Settings")]
    public float Speed;
    public bool canMove = true;
    public bool isFacingRight;

    [Header("Jump Settings")]
    public float Jump;
    public float fallGravityMultiplier = 2f;   // ตกเร็วขึ้นกี่เท่า
    public float jumpCutGravityMultiplier = 2f; // ตัดกระโดดแรงแค่ไหน
    private float baseGravityScale;             // ค่า gravity ตั้งต้น
    private float lastJumpTime;
    public float CoyoteTime = 0.2f;
    public float CoyoteCounter;

    [Header("Ground Check")]
    public GameObject groundCheck;
    public LayerMask groundLayer;
    public Vector2 groundBoxSize;
    [Header("State Machines")]
    public State IdleState;
    public State RunState;
    public State JumpState;
    public State FallState;
    public State HitState;



    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        baseGravityScale = rb.gravityScale; // เก็บค่าตั้งต้นไว้ตอนเริ่มเกมครั้งเดียว
        setupInstances();
        stateMacines.set(IdleState);
    }

    void Update()
    {
        selectState();
        stateMacines.state.Do();
        move();
        flip();
        jump();

        if (isGrounded())
        {
            CoyoteCounter = CoyoteTime;
        }
        else
        {
            CoyoteCounter -= Time.deltaTime;
        }
    }
void selectState()
{
    if (rb.linearVelocity.y > 0.1f)
    {
        stateMacines.set(JumpState);
    }
    else if (rb.linearVelocity.y < -0.1f)
    {
        stateMacines.set(FallState);
    }
    else
    {
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f) 
        {
            stateMacines.set(RunState);
        }
        else
        {
            stateMacines.set(IdleState);
        }
    }
}

    public void move()
    {
        if (!canMove) return;
        Vector2 moveDirection = new Vector2(userInput.instance.moveInput.x, 0f);
        Vector2 movement = transform.TransformDirection(moveDirection) * Speed;
        rb.linearVelocity = new Vector2(movement.x, rb.linearVelocity.y);
    }

    public void jump()
    {
        // Player jump
        if (userInput.instance.jumpPressedInput && CoyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * Jump, ForceMode2D.Impulse);
            lastJumpTime = Time.time;
        }

        if (rb.linearVelocity.y < -0.1f)
        {
            // ตกลงมา -> ตกเร็วขึ้น
            rb.gravityScale = baseGravityScale * fallGravityMultiplier;
        }
        else if (!userInput.instance.jumpHeldInput && rb.linearVelocity.y > 0.1f)
        {
            // ปล่อยปุ่มระหว่างลอยขึ้น -> jump cut
            rb.gravityScale = baseGravityScale * jumpCutGravityMultiplier;
        }
        else
        {
            // ปกติ -> คืนค่าฐาน
            rb.gravityScale = baseGravityScale;
            CoyoteCounter = 0f;
        }
    }

    public void flip()
    {
        if (userInput.instance.moveInput.x < 0 && isFacingRight)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            isFacingRight = false;
        }
        else if (userInput.instance.moveInput.x > 0 && !isFacingRight)
        {
            transform.localScale = new Vector3(1, 1, 1);
            isFacingRight = true;
        }
    }

    public bool isGrounded()
    {
        return Physics2D.OverlapBox(groundCheck.transform.position, groundBoxSize, 0f, groundLayer);
    }

    void OnDrawGizmos()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(groundCheck.transform.position, groundBoxSize);
    }


    public void Save(ref GameData data)
    {
        Vector3 pos = transform.position;
        data.playerPosX = pos.x;
        data.playerPosY = pos.y;
        data.hasPlayerPosition = true;
    }

    public void Load(GameData data)
    {
        if (!data.hasPlayerPosition) return;

        Vector3 pos = transform.position;
        transform.position = new Vector3(data.playerPosX, data.playerPosY, pos.z);

        // กันไม่ให้ตกค้าง velocity เดิมจากก่อนโหลด (เช่น กำลังตกอยู่)
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
        }
    }
}
