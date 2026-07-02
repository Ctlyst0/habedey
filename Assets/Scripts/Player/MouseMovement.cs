using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseMovement : MonoBehaviour
{
    public enum CameraViewMode
    {
        FirstPerson,
        ThirdPersonBack,
        ThirdPersonFront
    }

    public enum CameraStyle
    {
        Centered,
        ShoulderRight,
        ShoulderLeft
    }

    [Header("References")]
    [SerializeField] private Camera cam;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform followTarget;

    [Header("Sensitivity")]
    [SerializeField] private float xSensitivity = 0.1f;
    [SerializeField] private float ySensitivity = 0.1f;

    [Header("Vertical Clamp")]
    [SerializeField] private float minClamp = -80f;
    [SerializeField] private float maxClamp = 80f;

    [Header("View")]
    [SerializeField] private CameraViewMode currentView = CameraViewMode.ThirdPersonBack;
    [SerializeField] private float thirdPersonDistance = 4f;
    [SerializeField] private Vector3 thirdPersonCameraOffset = Vector3.zero;
    [SerializeField] private CameraStyle cameraStyle;
    [SerializeField] private Vector3 shoulderOffset = new Vector3(0.5f, 0f, 0f);

    [Header("Camera Collision")]
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private float cameraRadius = 0.2f;
    [SerializeField] private float collisionSmoothSpeed = 15f;

    public CameraViewMode CurrentView => currentView;

    private float xRotation, yRotation;
    private float currentDistance, targetDistance;


    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentDistance = targetDistance = thirdPersonDistance;

        ApplyView();
    }

    private void Update()
    {
        HandleCursor();
    }

    private void LateUpdate()
    {
        FollowTarget();
        HandleCameraCollision();
    }

    private void FollowTarget()
    {
        cameraPivot.position = followTarget.position;
    }

    private void HandleCursor()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void ProcessLook(Vector2 input)
    {
        yRotation += input.x * xSensitivity;
        xRotation -= input.y * ySensitivity;
        xRotation = Mathf.Clamp(xRotation, minClamp, maxClamp);

        ApplyCameraRotation();
    }

    public void CycleView()
    {
        switch (currentView)    
        {
            case CameraViewMode.FirstPerson:
                currentView = CameraViewMode.ThirdPersonBack;
                break;

            case CameraViewMode.ThirdPersonBack:
                currentView = CameraViewMode.ThirdPersonFront;
                break;

            case CameraViewMode.ThirdPersonFront:
                currentView = CameraViewMode.FirstPerson;
                break;
        }

        ApplyView();
    }

    private void ApplyView()
    {
        switch (currentView)
        {
            case CameraViewMode.FirstPerson:
                cam.transform.localPosition = Vector3.zero;
                cam.transform.localRotation = Quaternion.identity;
                break;

            case CameraViewMode.ThirdPersonBack:
                cam.transform.localRotation = Quaternion.identity;
                break;

            case CameraViewMode.ThirdPersonFront:
                cam.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                break;
        }
    }

    private void HandleCameraCollision()
    {
        if (currentView == CameraViewMode.FirstPerson) return;

        Vector3 desiredDirection = currentView == CameraViewMode.ThirdPersonBack ? -cameraPivot.forward : cameraPivot.forward;
        targetDistance = thirdPersonDistance;

        if (Physics.SphereCast(
            cameraPivot.position,
            cameraRadius,
            desiredDirection,
            out RaycastHit hit,
            thirdPersonDistance,
            collisionMask))
        {
            targetDistance = hit.distance - cameraRadius;
            targetDistance = Mathf.Max(targetDistance, 0.5f);
        }

        currentDistance = Mathf.Lerp(currentDistance, targetDistance, collisionSmoothSpeed * Time.deltaTime);
        Vector3 offset = GetCameraOffset();

        float zOffset = currentView == CameraViewMode.ThirdPersonBack ? -currentDistance : currentDistance;

        cam.transform.localPosition = offset + new Vector3(thirdPersonCameraOffset.x, thirdPersonCameraOffset.y, thirdPersonCameraOffset.z + zOffset);
    }

    private void ApplyCameraRotation()
    {
        cameraPivot.rotation = Quaternion.Euler(xRotation, yRotation, 0f);

        if (currentView == CameraViewMode.FirstPerson)
        {
            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
        }
    }

    private Vector3 GetCameraOffset()
    {
        float xOffset = shoulderOffset.x;

        switch (cameraStyle)
        {
            case CameraStyle.ShoulderRight:
                return new Vector3(xOffset, 0f, 0f);

            case CameraStyle.ShoulderLeft:
                return new Vector3(-xOffset, 0f, 0f);

            default:
                return Vector3.zero;
        }
    }
}