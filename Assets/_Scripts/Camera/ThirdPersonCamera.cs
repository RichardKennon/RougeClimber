using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    public Transform target;
    public InputActionReference lookAction;

    [Header("Camera Settings")]
    public float rotationSpeed = 120f;
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float lookResponsiveness = 18f;
    [SerializeField] private float followResponsiveness = 25f;
    [SerializeField] private float lookDeadZone = 0.01f;

    [Header("Pitch Limits")]
    public float minPitch = -30f;
    public float maxPitch = 60f;

    [Header("Offsets")]
    public Vector3 normalOffset = new Vector3(0f, 3f, -6f);

    private float currentYaw;
    private float currentPitch = 20f;
    private float targetYaw;
    private float targetPitch = 20f;
    private Vector3 currentOffset;
    private Vector3 smoothedTargetPosition;

    void Start()
    {
        currentOffset = normalOffset;
        smoothedTargetPosition = target != null ? target.position : transform.position;

        if (target != null)
        {
            currentYaw = targetYaw = target.eulerAngles.y;
        }
    }

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector2 lookInput = lookAction != null ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;

        if (lookInput.magnitude < lookDeadZone)
        {
            lookInput = Vector2.zero;
        }

        bool isMouse = lookAction != null &&
                       lookAction.action.activeControl != null &&
                       lookAction.action.activeControl.device is Mouse;

        if (isMouse)
        {
            targetYaw += lookInput.x * mouseSensitivity;
            targetPitch -= lookInput.y * mouseSensitivity;
        }
        else
        {
            targetYaw += lookInput.x * rotationSpeed * Time.unscaledDeltaTime;
            targetPitch -= lookInput.y * rotationSpeed * Time.unscaledDeltaTime;
        }

        targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch);

        float lookAmount = 1f - Mathf.Exp(-lookResponsiveness * Time.unscaledDeltaTime);
        currentYaw = Mathf.LerpAngle(currentYaw, targetYaw, lookAmount);
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, lookAmount);

        currentOffset = Vector3.Lerp(currentOffset, normalOffset, 8f * Time.deltaTime);
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);

        float followAmount = 1f - Mathf.Exp(-followResponsiveness * Time.unscaledDeltaTime);
        smoothedTargetPosition = Vector3.Lerp(smoothedTargetPosition, target.position, followAmount);
        Vector3 offset = rotation * currentOffset;

        transform.position = smoothedTargetPosition + offset;
        transform.LookAt(smoothedTargetPosition + Vector3.up * 1.5f);
    }
}
