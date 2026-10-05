using UnityEngine;
using UnityEngine.InputSystem;

public class userInput : MonoBehaviour
{
    public static userInput instance;
    public InputActionAsset inputActions;
    public Vector2 moveInput;
    public Vector2 lookInput;
    public bool attackInput;
    public bool jumpPressedInput;
    public bool jumpHeldInput;
    public bool interactInput;
    public bool sprintInput;
    private InputAction _move;
    private InputAction _look;
    private InputAction _attack;
    private InputAction _jump;
    private InputAction _interact;
    private InputAction _sprint;

    public void Awake()
    {
        instance = this;
        var  playerInput = inputActions.FindActionMap("Player");
        setUpInputSystem(playerInput);
    }
    void Update()
    {
        updateInputSystem();
    }
    public void setUpInputSystem(InputActionMap player)
    {
        _move = player.FindAction("Move");
        _look = player.FindAction("Look");
        _attack = player.FindAction("Attack");
        _jump = player.FindAction("Jump");
        _interact = player.FindAction("Interact");
        _sprint = player.FindAction("Sprint");
    }
    public void updateInputSystem()
    {
        moveInput = _move.ReadValue<Vector2>();
        lookInput = _look.ReadValue<Vector2>();
        attackInput = _attack.IsPressed();
        jumpPressedInput = _jump.WasPressedThisFrame();
        jumpHeldInput = _jump.IsPressed();
        interactInput = _interact.WasReleasedThisFrame();
        sprintInput = _sprint.WasPressedThisFrame();
    }
    void OnEnable() => inputActions.Enable();
    void OnDisable() => inputActions.Disable();
}
