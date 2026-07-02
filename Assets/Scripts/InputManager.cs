using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public enum InputMode
    {
        KeyboardMouse,
        Mobile
    }

    [SerializeField] private InputMode inputMode;
    [SerializeField] private PlayerInput.OnFootActions onFoot;

    [SerializeField] private GameObject joystick;

    private Vector2 movementInput;
    public Vector2 MovementInput => movementInput;

    private Joystick joystickComponent;
    private PlayerInput playerInput;
    private PlayerMovement movement;
    private MouseMovement mouse;
    

    private void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;

        movement = GetComponent<PlayerMovement>();
        mouse = GetComponent<MouseMovement>();

        if (joystick != null) joystickComponent = joystick.GetComponentInChildren<Joystick>();

        onFoot.Jump.performed += ctx => movement.Jump();
        onFoot.Crouch.performed += ctx => movement.Crouch();
        onFoot.Sprint.started += ctx => movement.StartSprint();
        onFoot.Sprint.canceled += ctx => movement.StopSprint();
        onFoot.ViewToggle.performed += ctx => mouse.CycleView();

        if (joystick != null) joystick.SetActive(inputMode == InputMode.Mobile);
    }

    private void Update()
    {
        ReadInput();
        movement.ProcessMove(movementInput);
    }

    private void ReadInput()
    {
        switch (inputMode)
        {
            case InputMode.KeyboardMouse:
                movementInput = onFoot.Movement.ReadValue<Vector2>();
                break;

            case InputMode.Mobile:
                movementInput = joystickComponent.Direction;
                break;
        }
    }

    private void LateUpdate()
    {
        switch (inputMode)
        {
            case InputMode.KeyboardMouse:
                mouse.ProcessLook(onFoot.Look.ReadValue<Vector2>());
                break;
            
            case InputMode.Mobile:
                if (joystickComponent.Direction.magnitude > 0.1f) return;

                mouse.ProcessLook(onFoot.Look.ReadValue<Vector2>());
                break;
        }
    }

    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}