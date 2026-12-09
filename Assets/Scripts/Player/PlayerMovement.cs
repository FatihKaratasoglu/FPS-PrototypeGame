
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float walkSpeed = 2.5f;
    [SerializeField] float runSpeed = 4f;
    [SerializeField] float sprintSpeed = 7f;
    [SerializeField] float crouchSpeed = 2f;

    [Header("Aim Settings")]
    [SerializeField] float aimSpeed = 2f;
    [SerializeField] float crouchAimSpeed = 1.5f;

    [Header("Animation Settings")]
    [SerializeField] Animator animator;
    [SerializeField] float animationDampTime = 0.1f;

    [Header("Jump Settings")]
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float gravity = -20f;

    [Header("Camera Settings")]
    [SerializeField] Transform cameraHolder;
    [SerializeField] float standingHeight = 1.8f;
    [SerializeField] float crouchingHeight = 1.2f;
    [SerializeField] float standingCameraHeight = 1.65f;
    [SerializeField] float crouchingCameraHeight = 1.05f;
    [SerializeField] float crouchTransitionSpeed = 10f;
    [SerializeField] LayerMask obstacleLayers;

    private CharacterController controller;
    private PlayerControls controls;

    private float verticalVelocity;
    private bool isCrouching;
    private bool isAiming;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        controls = new PlayerControls();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        HandleAim();
        HandleCrouch();
        HandleMovement();
    }

    private void HandleAim()
    {
        isAiming = controls.Player.Aim.IsPressed();
    }

    private void HandleCrouch()
    {
        bool crouchPressed = controls.Player.Crouch.IsPressed();

        if (crouchPressed)
        {
            isCrouching = true;
        }
        else if (CanStandUp())
        {
            isCrouching = false;
        }

        float targetHeight = isCrouching ? crouchingHeight : standingHeight;

        controller.height = targetHeight;
        controller.center = new Vector3(0f, targetHeight / 2f, 0f);

        float targetCameraHeight = isCrouching ? crouchingCameraHeight : standingCameraHeight;

        Vector3 cameraPosition = cameraHolder.localPosition;
        cameraPosition.y = Mathf.Lerp(cameraPosition.y, targetCameraHeight, 1f - Mathf.Exp(-crouchTransitionSpeed * Time.deltaTime));
        cameraHolder.localPosition = cameraPosition;
    }

    private bool CanStandUp()
    {
        if (!isCrouching)
            return true;

        float radius = controller.radius - 0.02f;

        Vector3 bottom = transform.position + Vector3.up * (crouchingHeight - controller.radius);
        Vector3 top = transform.position + Vector3.up * (standingHeight - controller.radius);

        return !Physics.CheckCapsule(bottom, top, radius, obstacleLayers, QueryTriggerInteraction.Ignore);
    }

    private void HandleMovement()
    {
        Vector2 input = controls.Player.Move.ReadValue<Vector2>();
        input = Vector2.ClampMagnitude(input, 1f);

        bool isMoving = input.sqrMagnitude > 0.01f;
        bool isSprinting = controls.Player.Sprint.IsPressed() && !isCrouching && !isAiming && isMoving;
        bool isWalking = controls.Player.Walk.IsPressed() && !isSprinting && !isCrouching && !isAiming && isMoving;
        bool isRunning = !isWalking && !isSprinting && !isCrouching && !isAiming && isMoving;

        float currentSpeed = runSpeed;

        if (isCrouching && isAiming)
            currentSpeed = crouchAimSpeed;
        else if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isAiming)
            currentSpeed = aimSpeed;
        else if (isSprinting)
            currentSpeed = sprintSpeed;
        else if (isWalking)
            currentSpeed = walkSpeed;

        Vector3 moveDirection = transform.right * input.x + transform.forward * input.y;

        bool jumped = false;

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (controls.Player.Jump.WasPressedThisFrame()
                && !isCrouching)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                jumped = true;
            }
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = moveDirection * currentSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        UpdateAnimator(input, isWalking, isRunning, isSprinting, jumped);
    }

    private void UpdateAnimator(Vector2 input, bool isWalking, bool isRunning, bool isSprinting, bool jumped)
    {
        if (animator == null)
            return;

        Vector2 animationInput = input;

        float maxAxis = Mathf.Max(Mathf.Abs(input.x), Mathf.Abs(input.y));

        if (input.sqrMagnitude >= 0.99f && maxAxis > 0f)
            animationInput /= maxAxis;

        animator.SetFloat("MoveX", animationInput.x, animationDampTime, Time.deltaTime);
        animator.SetFloat("MoveY", animationInput.y, animationDampTime, Time.deltaTime);
        animator.SetBool("IsWalking", isWalking);
        animator.SetBool("IsRunning", isRunning);
        animator.SetBool("IsSprinting", isSprinting);
        animator.SetBool("IsCrouching", isCrouching);
        animator.SetBool("IsAiming", isAiming);
        animator.SetBool("IsGrounded", controller.isGrounded);
        animator.SetBool("IsMoving", input.sqrMagnitude > 0.01f);

        if (jumped)
            animator.SetTrigger("Jump");
    }

    public bool IsCrouching()
    {
        return isCrouching;
    }

    public bool IsAiming()
    {
        return isAiming;
    }
}
