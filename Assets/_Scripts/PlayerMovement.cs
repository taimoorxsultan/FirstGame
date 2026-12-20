using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    public GameObject mobileCanvas;

    [Header("UI Testing")]
    [Tooltip("Keep checked to force mobile UI on in the Unity Editor for testing")]
    public bool forceShowMobileUIInEditor = true;

    [Header("Movement Settings")]
    public float moveSpeed = 5.0f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Jump Cooldown Settings")]
    [Tooltip("Time in seconds to wait before allowing another jump")]
    public float jumpCooldown = 2.0f;
    private float nextJumpTime = 0f;

    [Header("Ground Check Settings")]
    [Tooltip("Distance below character feet to check for floor collision")]
    public float groundCheckDistance = 0.3f;
    [Tooltip("Layer mask to specify what counts as ground")]
    public LayerMask groundLayer = ~0;

    // Components
    private CharacterController controller;
    private PlayerInput playerInput;

    // Input Actions
    private InputAction moveAction;
    private InputAction jumpAction;

    // Events & Public Properties (Read by PlayerAnimation)
    public event Action OnJump;
    public Vector2 MoveInput { get; private set; }
    public bool IsGrounded { get; private set; }

    private Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();

        if (playerInput != null)
        {
            moveAction = playerInput.actions["Move"];
            jumpAction = playerInput.actions["Jump"];
        }

        DetectPlatformAndToggleUI();
    }

    void OnEnable()
    {
        if (jumpAction != null)
        {
            jumpAction.performed += OnJumpPerformed;
        }
    }

    void OnDisable()
    {
        if (jumpAction != null)
        {
            jumpAction.performed -= OnJumpPerformed;
        }
    }

    void Start()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleGravity();
    }

    private void HandleGroundCheck()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;
        IsGrounded = Physics.Raycast(rayOrigin, Vector3.down, groundCheckDistance, groundLayer);

        if (IsGrounded && velocity.y < 0)
        {
            velocity.y = -5f;
        }
    }

    private void HandleMovement()
    {
        if (moveAction != null)
        {
            MoveInput = moveAction.ReadValue<Vector2>();
        }

        if (cameraTransform == null) return;

        // Calculate movement relative to camera direction without rotating transform
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        Vector3 moveDirection = (cameraForward.normalized * MoveInput.y + cameraRight.normalized * MoveInput.x);

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            controller.Move(moveDirection.normalized * moveSpeed * Time.deltaTime);
        }
    }

    private void HandleGravity()
    {
        if (!IsGrounded)
        {
            float gravityMultiplier = (velocity.y < 0) ? 1.5f : 1.0f;
            velocity.y += gravity * gravityMultiplier * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (IsGrounded && Time.time >= nextJumpTime)
        {
            nextJumpTime = Time.time + jumpCooldown;
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            OnJump?.Invoke();
        }
    }

    private void DetectPlatformAndToggleUI()
    {
        if (mobileCanvas == null) return;

#if UNITY_EDITOR
        mobileCanvas.SetActive(forceShowMobileUIInEditor);
#elif UNITY_ANDROID || UNITY_IOS
        mobileCanvas.SetActive(true);
#else
        mobileCanvas.SetActive(false);
#endif
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position + Vector3.up * 0.1f, (transform.position + Vector3.up * 0.1f) + Vector3.down * groundCheckDistance);
    }
}