using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    [SerializeField] private float acceleration = 35f;
    [SerializeField] private float deceleration = 40f;
    [SerializeField] private float rotationResponsiveness = 12f;
    public InputActionReference moveAction;

    [Header("Camera References")]
    [SerializeField] private Transform thirdPersonCamera;

    private Rigidbody rb;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (rb == null)
        {
            return;
        }

        Vector2 move = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        move = Vector2.ClampMagnitude(move, 1f);

        float horizontal = move.x;
        float vertical = move.y;

        if (thirdPersonCamera == null)
        {
            thirdPersonCamera = Camera.main != null ? Camera.main.transform : null;
        }

        Vector3 forward = thirdPersonCamera != null ? thirdPersonCamera.forward : transform.forward;
        Vector3 right = thirdPersonCamera != null ? thirdPersonCamera.right : transform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement = forward * vertical + right * horizontal;
        movement = Vector3.ClampMagnitude(movement, 1f);

        Vector3 targetVelocity = movement * moveSpeed;
        Vector3 targetHorizontalVelocity = new Vector3(targetVelocity.x, 0f, targetVelocity.z);
        Vector3 currentHorizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float response = movement.sqrMagnitude > 0.01f ? acceleration : deceleration;

        Vector3 nextHorizontalVelocity = Vector3.MoveTowards(
            currentHorizontalVelocity,
            targetHorizontalVelocity,
            response * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(
            nextHorizontalVelocity.x,
            rb.linearVelocity.y,
            nextHorizontalVelocity.z
        );

        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            float rotationAmount = 1f - Mathf.Exp(-rotationResponsiveness * Time.fixedDeltaTime);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationAmount));
        }
    }
}