using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Animator animator;
    private float movementX;
    private float movementY;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float runSpeed = 10f; 
    [SerializeField] private float jumpSpeed = 6f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float rotationSpeed = 10f;
    private Vector3 velocity;
    private Transform cameraTransform;

    private static readonly int isMovingHash = Animator.StringToHash("isMoving");
    private static readonly int isRunningHash = Animator.StringToHash("isRunning");
    private static readonly int isJumpingHash = Animator.StringToHash("isJumping");

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump(InputValue jumpValue)
    {
        bool jump = jumpValue.isPressed;
        if (controller.isGrounded && jump)
        {
            velocity.y = jumpSpeed; 
        }
    }

    void Update()
    {
        //Vector3 movement = new Vector3(movementX, 0.0f, movementY) * speed;
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = (camForward * movementY + camRight * movementX).normalized;

        //Speed
        bool isMoving = (movementX != 0 || movementY != 0);
        bool isSprinting = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        float currentSpeed = (isMoving && isSprinting) ? runSpeed : speed;
        Vector3 movement = moveDirection * currentSpeed;

        // Manual Gravity
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;

        // Rotation towards direction of movement
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        controller.Move((movement + velocity) * Time.deltaTime);

        //Animation controller
        if (animator != null)
        {
            animator.SetBool(isMovingHash, isMoving);
            animator.SetBool(isRunningHash, isMoving && isSprinting);
            animator.SetBool(isJumpingHash, !controller.isGrounded);
        }
    }
}