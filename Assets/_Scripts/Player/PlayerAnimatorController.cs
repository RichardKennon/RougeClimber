using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private PlayerMovement movement;
    private Rigidbody rb;
    private float smoothedSpeed;

    private void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        UpdateGroundingAnimation();
        UpdateMovementAnimation();
    }

    private void UpdateMovementAnimation()
    {
        float speed = 0f;

        if (rb != null)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            speed = velocity.magnitude;
        }

        float speedResponsiveness = speed > smoothedSpeed ? 12f : 8f;
        float smoothing = 1f - Mathf.Exp(-speedResponsiveness * Time.deltaTime);
        smoothedSpeed = Mathf.Lerp(smoothedSpeed, speed, smoothing);
        animator.SetFloat("Speed", smoothedSpeed);
    }

    private void UpdateGroundingAnimation()
    {
        if (playerJump == null)
        {
            return;
        }

        //Debug.Log($"IsGrounded: {playerJump.IsGrounded}");
        animator.SetBool("Grounded", playerJump.IsGrounded);
    }

    public void SetJump(bool jumping)
    {
        animator.SetBool("Jump", jumping);
    }
}
