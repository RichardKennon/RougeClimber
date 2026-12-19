using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private PlayerMovement movement;
    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        UpdateGroundingAnimation();
        UpdateMovementAnimation();
    }

    private void UpdateMovementAnimation()
    {
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;
        velocity.y = 0f;
        float speed = velocity.magnitude;
        animator.SetFloat("Speed", speed);
        lastPosition = transform.position;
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

    public void PlayPunch()
    {
        animator.SetTrigger("Punch");
    }

    public void PlayKick()
    {
        animator.SetTrigger("Kick");
    }

    public void SetJump(bool jumping)
    {
        animator.SetBool("Jump", jumping);
    }
}
