using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform movementReference;
    [SerializeField, Min(0f)] private float moveSpeed = 5.5f;
    [SerializeField, Min(0f)] private float turnSpeed = 720f;
    [SerializeField, Min(0f)] private float jumpHeight = 2f;
    [SerializeField, Min(0f)] private float coyoteTime = 0.12f;
    [SerializeField, Min(0.01f)] private float gravity = 22f;

    [SerializeField] private Animator animator;

    private static readonly int SpeedId = Animator.StringToHash("Speed");
    private static readonly int GroundedId = Animator.StringToHash("Grounded");
    private static readonly int JumpId = Animator.StringToHash("Jump");

    private CharacterController controller;
    private float verticalSpeed;
    private float coyoteTimeRemaining;
    private bool inputLocked;

    public bool IsGrounded => controller.isGrounded && verticalSpeed <= 0f;

    public void LockInput()
    {
        inputLocked = true;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Vector2 input = inputLocked
            ? Vector2.zero
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Move(input, !inputLocked && Input.GetButtonDown("Jump"), Time.deltaTime);
    }

    private void Move(Vector2 input, bool jumpPressed, float deltaTime)
    {
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 forward = movementReference != null
            ? Vector3.ProjectOnPlane(movementReference.forward, Vector3.up)
            : Vector3.forward;

        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.forward;

        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 moveDirection = right * input.x + forward * input.y;

        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * deltaTime);
        }

        bool grounded = IsGrounded;
        coyoteTimeRemaining = grounded ? coyoteTime : Mathf.Max(0f, coyoteTimeRemaining - deltaTime);

        bool jumpStarted = jumpPressed && (grounded || coyoteTimeRemaining > 0f);
        if (jumpStarted)
        {
            verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);
            coyoteTimeRemaining = 0f;
        }
        else if (grounded)
        {
            verticalSpeed = -2f;
        }

        verticalSpeed -= gravity * deltaTime;
        Vector3 velocity = moveDirection * moveSpeed + Vector3.up * verticalSpeed;
        CollisionFlags hits = controller.Move(velocity * deltaTime);

        if ((hits & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;

        if (animator != null)
        {
            Vector3 actualVelocity = controller.velocity;
            actualVelocity.y = 0f;
            animator.SetFloat(SpeedId, actualVelocity.magnitude, 0.08f, deltaTime);
            animator.SetBool(GroundedId, controller.isGrounded);

            if (jumpStarted)
                animator.SetTrigger(JumpId);
        }
    }
}
