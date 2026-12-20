using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    public Transform target;
    public InputActionReference lookAction;

    [Header("Camera Settings")]
    public float rotationSpeed = 120f;

    [Header("Pitch Limits")]
    public float minPitch = -30f;
    public float maxPitch = 60f;

    [Header("Offsets")]
    public Vector3 normalOffset = new Vector3(0f, 3f, -6f);

    private float currentYaw;
    private float currentPitch = 20f;
    private Vector3 currentOffset;

    void Start()
    {
        currentOffset = normalOffset;
    }

    void LateUpdate()
    {
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        currentYaw += lookInput.x * rotationSpeed * Time.deltaTime;
        currentPitch -= lookInput.y * rotationSpeed * Time.deltaTime;
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
        currentOffset = Vector3.Lerp(currentOffset, normalOffset, 8f * Time.deltaTime);
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);

        Vector3 offset = rotation * currentOffset;

        transform.position = target.position + offset;
        transform.LookAt(target.position + Vector3.up * 1.5f);
        target.Rotate(Vector3.up * lookInput.x * rotationSpeed * Time.deltaTime);
    }
}
