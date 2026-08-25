using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private float movementX;
    private float movementY;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpSpeed = 6f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float rotationSpeed = 10f;
    private Vector3 velocity;
    private Transform cameraTransform;

    void Start()
    {
        controller = GetComponent<CharacterController>();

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

        Vector3 movement = moveDirection * speed;

        // Rotation towards direction of movement
        //Vector3 direction = new Vector3(movementX, 0.0f, movementY);
        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Manual Gravity
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }
        velocity.y += gravity * Time.deltaTime;

        controller.Move((movement + velocity) * Time.deltaTime);
    }
}