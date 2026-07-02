using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private float playerWalkSpeed = 5f;
    [SerializeField] private float playerSprintSpeed = 7f;
    [SerializeField] private float playerCrouchSpeed = 3f;
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float groundedGravity = -2f;
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Crouch")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1f;
    [SerializeField] private float crouchDuration = 0.25f;

    private Camera mainCamera;
    private Transform cameraTransform;
    private MouseMovement mouseMovement;
    private CharacterController controller;
    private Vector3 playerVelocity;

    private bool isGrounded;
    private bool isCrouching;
    private bool isSprinting;
    private bool isTransitioningCrouch;

    private float startHeight;
    private float crouchTimer;
    private float currentPlayerSpeed;

    public event System.Action OnJump;

    public bool IsGrounded => isGrounded;
    public bool IsCrouching => isCrouching;
    public bool IsSprinting => isSprinting;


    private void Start()
    {
        mouseMovement = GetComponent<MouseMovement>();
        controller = GetComponent<CharacterController>();

        if (Camera.main == null)
        {
            Debug.LogError("No Main Camera found.");
            enabled = false;
            return;
        }

        mainCamera = Camera.main;
        cameraTransform = mainCamera.transform;

        UpdateMovementSpeed();
    }

    private void Update()
    {
        UpdateGroundedState();
        HandleCrouchTransition();
    }

    public void ProcessMove(Vector2 input)
    {
        Vector3 moveDirection = GetMoveDirection(input);

        RotatePlayer(moveDirection);
        controller.Move(moveDirection.normalized * currentPlayerSpeed * Time.deltaTime);

        ApplyGravity();
    }

    private Vector3 GetMoveDirection(Vector2 input)
    {
        Vector3 forward;
        Vector3 right;

        if (mouseMovement.CurrentView == MouseMovement.CameraViewMode.FirstPerson)
        {
            forward = transform.forward;
            right = transform.right;
        }
        else
        {
            forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        }

        Vector3 moveDirection = forward * input.y + right * input.x;
        if (mouseMovement.CurrentView == MouseMovement.CameraViewMode.ThirdPersonFront)
        {
            moveDirection = -moveDirection;
        }

        return moveDirection;
    }

    private void RotatePlayer(Vector3 moveDirection)
    {
        if (mouseMovement.CurrentView == MouseMovement.CameraViewMode.FirstPerson ||
            moveDirection.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void UpdateMovementSpeed()
    {
        if (isCrouching)
        {
            currentPlayerSpeed = playerCrouchSpeed;
            return;
        }

        currentPlayerSpeed = isSprinting ? playerSprintSpeed : playerWalkSpeed;
    }

    private void ApplyGravity()
    {
        playerVelocity.y += gravity * Time.deltaTime;

        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = groundedGravity;
        }

        controller.Move(playerVelocity * Time.deltaTime);
    }

    private void UpdateGroundedState()
    {
        isGrounded = controller.isGrounded;
    }

    private void HandleCrouchTransition()
    {
        if (!isTransitioningCrouch) return;

        crouchTimer += Time.deltaTime;

        float t = crouchTimer / crouchDuration;
        t *= t;

        float targetHeight = isCrouching ? crouchingHeight : standingHeight;
        float newHeight = Mathf.Lerp(startHeight, targetHeight, t);

        float heightDelta = newHeight - controller.height;
        controller.height = newHeight;
        controller.center += new Vector3(0f, heightDelta * 0.5f, 0f);

        if (t > 1f)
        {
            isTransitioningCrouch = false;
            crouchTimer = 0f;
        }
    }

    public void Jump()
    {
        if (!isGrounded || isCrouching) return;

        playerVelocity.y = Mathf.Sqrt(jumpHeight * -2.0f * gravity);
        OnJump?.Invoke();
    }

    public void Crouch()
    {
        startHeight = controller.height;

        isCrouching = !isCrouching;

        crouchTimer = 0f;
        isTransitioningCrouch = true;

        UpdateMovementSpeed();
    }

    public void StartSprint()
    {
        if (isCrouching) return;

        isSprinting = true;
        UpdateMovementSpeed();
    }

    public void StopSprint()
    {
        isSprinting = false;

        UpdateMovementSpeed();
    }
}