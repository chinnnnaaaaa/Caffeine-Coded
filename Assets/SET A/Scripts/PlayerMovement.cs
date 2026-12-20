
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 2f;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;

    [Header("Animation Parameters")]
    [SerializeField] private string walkParameter = "Move";
    [SerializeField] private string jumpParameter = "Jump";

    private CharacterController controller;

    private Vector2 movementInput;
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    // Movement Input
    public void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
    }

    // Jump Input
    public void OnJump(InputValue value)
    {
        if (!value.isPressed)
            return;

        Jump();
    }

    private void Update()
    {
        MovePlayer();
        RotatePlayer();
        UpdateAnimations();
    }

    private void MovePlayer()
    {
        Vector3 move = new Vector3(
            movementInput.x,
            0f,
            movementInput.y
        );

        controller.Move(move * moveSpeed * Time.deltaTime);
        if (controller.isGrounded)
        {
            if (animator != null)
                animator.SetBool(jumpParameter, false);
        }


        // Ground detection and gravity
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical movement
        controller.Move(velocity * Time.deltaTime);
    }

    private void Jump()
    {
        if (!controller.isGrounded)
            return;

        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        if (animator != null)
            animator.SetBool(jumpParameter, true);
    }

    private void RotatePlayer()
    {
        Vector3 moveDirection = new Vector3(
            movementInput.x,
            0f,
            movementInput.y
        );

        if (moveDirection.sqrMagnitude < 0.01f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(moveDirection);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void UpdateAnimations()
    {
        if (animator == null) return;

        bool isWalking = movementInput.sqrMagnitude > 0.01f;

        animator.SetBool(walkParameter, isWalking);
        if (controller.isGrounded)
        {
                animator.SetBool(jumpParameter, false);
        }
    }
}
