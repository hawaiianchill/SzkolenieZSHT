using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float backwardSpeed = 2f;
    public float rotationSpeed = 720f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Sprint Settings")]
    public float sprintSpeed = 5f;
    public float sprintAcceleration = 5f;
    public KeyCode sprintKey = KeyCode.LeftShift;

    [HideInInspector]
    public float currentSpeed;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    public bool IsGrounded
    {
        get { return controller.isGrounded; }
    }

    public bool IsJumping { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        currentSpeed = 0f;
        IsJumping = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0f;
            if (IsJumping)
                IsJumping = false;
        }

        HandleMovement();
        HandleJump();
        ApplyGravity();
    }

    void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0f, Mathf.Abs(vertical)).normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(horizontal, vertical >= 0 ? vertical : 0f) * Mathf.Rad2Deg + transform.eulerAngles.y;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
            if (vertical >= 0f || horizontal != 0f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        float targetSpeed = 0f;

        if (vertical > 0f)
            targetSpeed = moveSpeed;
        else if (vertical < 0f)
            targetSpeed = backwardSpeed;

        if (Input.GetKey(sprintKey) && vertical > 0f)
            targetSpeed = sprintSpeed;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, sprintAcceleration * Time.deltaTime);

        Vector3 move;
        if (vertical < 0f)
            move = -transform.forward * Mathf.Abs(vertical) * currentSpeed + transform.right * horizontal * currentSpeed;
        else
            move = transform.forward * vertical * currentSpeed + transform.right * horizontal * currentSpeed;

        controller.Move(move * Time.deltaTime);
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && !IsJumping)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            IsJumping = true;
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public float GetCurrentMoveSpeed()
    {
        return currentSpeed;
    }
}