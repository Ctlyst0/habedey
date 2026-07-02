using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int IsCrouchingHash = Animator.StringToHash("IsCrouching");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private InputManager movementInput;


    private void OnEnable()
    {
        movement.OnJump += Movement_OnJump;
    }

    private void OnDisable()
    {
        movement.OnJump -= Movement_OnJump;
    }

    private void Movement_OnJump()
    {
        animator.SetTrigger(JumpHash);
    }

    private void Update()
    {
        UpdateLocomotion();
        UpdateStates();
    }

    private void UpdateLocomotion()
    {
        float inputMagnitude = Mathf.Clamp01(movementInput.MovementInput.magnitude);
        float speed = movement.IsSprinting ? inputMagnitude : inputMagnitude * 0.5f;

        animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
    }

    private void UpdateStates()
    {
        animator.SetBool(IsGroundedHash, movement.IsGrounded);
        animator.SetBool(IsCrouchingHash, movement.IsCrouching);
    }
}