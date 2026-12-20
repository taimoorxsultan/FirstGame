using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAnimation : MonoBehaviour
{
    [Header("Animation Damping")]
    public float dampTime = 0.1f;

    private Animator animator;
    private PlayerMovement movement;

    private int moveXHash;
    private int moveZHash;
    private int jumpHash;
    private int isGroundedHash;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        movement = GetComponent<PlayerMovement>();

        moveXHash = Animator.StringToHash("MoveX");
        moveZHash = Animator.StringToHash("MoveZ");
        jumpHash = Animator.StringToHash("Jump");
        isGroundedHash = Animator.StringToHash("isGrounded");
    }

    void OnEnable()
    {
        if (movement == null)
            movement = GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.OnJump += TriggerJumpAnimation;
        }
    }

    void OnDisable()
    {
        if (movement != null)
        {
            movement.OnJump -= TriggerJumpAnimation;
        }
    }

    void Update()
    {
        if (animator == null || movement == null) return;

        Vector2 rawInput = movement.MoveInput;

        // Deadzone check: force tiny decimal values (-2e-07) straight to absolute 0
        float targetX = Mathf.Abs(rawInput.x) < 0.01f ? 0f : Mathf.Clamp(rawInput.x, -1f, 1f);
        float targetZ = Mathf.Abs(rawInput.y) < 0.01f ? 0f : Mathf.Clamp(rawInput.y, -1f, 1f);

        // Update Animator parameters cleanly
        animator.SetFloat(moveXHash, targetX, dampTime, Time.deltaTime);
        animator.SetFloat(moveZHash, targetZ, dampTime, Time.deltaTime);

        animator.SetBool(isGroundedHash, movement.IsGrounded);
    }

    private void TriggerJumpAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger(jumpHash);
        }
    }
}