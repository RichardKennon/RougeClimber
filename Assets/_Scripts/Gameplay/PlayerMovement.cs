using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public InputActionReference moveAction;

    [Header("Camera References")]
    [SerializeField] private Transform thirdPersonCamera;

    void Update()
    {
        Vector2 move = moveAction.action.ReadValue<Vector2>();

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
        transform.position += movement * moveSpeed * Time.deltaTime;

        if (movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }
    }

}