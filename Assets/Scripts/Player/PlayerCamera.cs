
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Camera References")]
    [SerializeField] Transform cameraHolder;
    [SerializeField] Transform mainCamera;
    [SerializeField] Transform tpsCameraPoint;

    [Header("Character References")]
    [SerializeField] Transform characterModel;
    [SerializeField] Animator animator;

    [Header("Mouse Settings")]
    [SerializeField] float mouseSensitivity = 0.15f;

    [Header("FPS Pitch Settings")]
    [SerializeField] float fpsMinPitch = -60f;
    [SerializeField] float fpsMaxPitch = 75f;

    [Header("TPS Pitch Settings")]
    [SerializeField] float tpsMinPitch = -45f;
    [SerializeField] float tpsMaxPitch = 50f;

    [Header("Aim Settings")]
    [SerializeField] float aimSensitivityMultiplier = 0.6f;
    [SerializeField] float aimRotationSpeed = 720f;
    [SerializeField] float aimTransitionSpeed = 12f;

    [Header("FPS FOV Settings")]
    [SerializeField] float fpsNormalFOV = 60f;
    [SerializeField] float fpsAimFOV = 45f;

    [Header("TPS FOV Settings")]
    [SerializeField] float tpsNormalFOV = 60f;
    [SerializeField] float tpsAimFOV = 50f;

    [Header("Turn In Place Settings")]
    [SerializeField] float turnThreshold = 45f;
    [SerializeField] float turnSpeed = 180f;
    [SerializeField] float movingRotationSpeed = 720f;
    [SerializeField] float maxBodyAngle = 90f;

    [Header("Camera Mode")]
    [SerializeField] bool isThirdPerson = false;
    [SerializeField] float cameraTransitionSpeed = 12f;

    [Header("Camera Collision")]
    [SerializeField] LayerMask collisionLayers;
    [SerializeField] float collisionRadius = 0.2f;
    [SerializeField] float collisionPadding = 0.1f;

    private PlayerControls controls;
    private Camera cameraComponent;

    private float pitch;
    private float cameraBlend;

    private Vector3 fpsLocalPosition;

    private float bodyYaw;
    private float targetBodyYaw;

    private bool isTurning;
    private bool isAiming;

    private void Awake()
    {
        controls = new PlayerControls();

        cameraComponent = mainCamera.GetComponent<Camera>();

        fpsLocalPosition = mainCamera.localPosition;
        cameraBlend = isThirdPerson ? 1f : 0f;

        bodyYaw = characterModel.eulerAngles.y;
        targetBodyYaw = bodyYaw;

        if (cameraComponent != null)
        {
            cameraComponent.fieldOfView = isThirdPerson ? tpsNormalFOV : fpsNormalFOV;
        }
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

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleAim();
        HandleCameraSwitch();
        HandleLook();
    }

    private void LateUpdate()
    {
        HandleBodyRotation();
        HandleCameraPosition();
        HandleCameraFOV();
    }

    private void HandleAim()
    {
        isAiming = controls.Player.Aim.IsPressed();
    }

    private void HandleLook()
    {
        Vector2 mouseInput = controls.Player.Look.ReadValue<Vector2>();
        float currentSensitivity = mouseSensitivity;

        if (isAiming)
            currentSensitivity *= aimSensitivityMultiplier;

        float mouseX = mouseInput.x * currentSensitivity;
        float mouseY = mouseInput.y * currentSensitivity;

        pitch -= mouseY;

        float currentMinPitch = isThirdPerson ? tpsMinPitch : fpsMinPitch;
        float currentMaxPitch = isThirdPerson ? tpsMaxPitch : fpsMaxPitch;
        pitch = Mathf.Clamp(pitch, currentMinPitch, currentMaxPitch);

        transform.Rotate(Vector3.up * mouseX);
        cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleBodyRotation()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        bool isGrounded = animator.GetBool("IsGrounded");

        float playerYaw = transform.eulerAngles.y;

        // Aim modunda karakter kamera yönünü takip eder.
        if (isAiming)
        {
            isTurning = false;

            animator.ResetTrigger("TurnLeft");
            animator.ResetTrigger("TurnRight");

            bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, playerYaw, aimRotationSpeed * Time.deltaTime);
            targetBodyYaw = bodyYaw;
        }

        // Normal hareket ve havadaki dönüş.
        else if (isMoving || !isGrounded)
        {
            isTurning = false;

            animator.ResetTrigger("TurnLeft");
            animator.ResetTrigger("TurnRight");

            bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, playerYaw, movingRotationSpeed * Time.deltaTime);
            targetBodyYaw = bodyYaw;
        }

        // Normal Turn In Place sistemi.
        else
        {
            float angleDifference = Mathf.DeltaAngle(bodyYaw, playerYaw);

            if (!isTurning && Mathf.Abs(angleDifference) >= turnThreshold && !IsTurnAnimationPlaying() && !animator.IsInTransition(0))
            {
                isTurning = true;
                targetBodyYaw = playerYaw;

                if (angleDifference > 0f)
                {
                    animator.ResetTrigger("TurnLeft");
                    animator.SetTrigger("TurnRight");
                }
                else
                {
                    animator.ResetTrigger("TurnRight");
                    animator.SetTrigger("TurnLeft");
                }
            }

            if (isTurning)
            {
                bodyYaw = Mathf.MoveTowardsAngle(bodyYaw, targetBodyYaw, turnSpeed * Time.deltaTime);

                if (Mathf.Abs(Mathf.DeltaAngle(bodyYaw, targetBodyYaw)) < 0.5f)
                {
                    bodyYaw = targetBodyYaw;
                    isTurning = false;
                }
            }

            float remainingAngle = Mathf.DeltaAngle(bodyYaw, playerYaw);

            if (Mathf.Abs(remainingAngle) > maxBodyAngle)
            {
                bodyYaw = playerYaw - Mathf.Clamp(remainingAngle, -maxBodyAngle, maxBodyAngle);
            }
        }

        characterModel.rotation = Quaternion.Euler(0f, bodyYaw, 0f);
    }

    private bool IsTurnAnimationPlaying()
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        return state.IsName("TurnLeft") || state.IsName("TurnRight") || state.IsName("CrouchingTurnLeft") || state.IsName("CrouchingTurnRight");
    }

    private void HandleCameraSwitch()
    {
        if (controls.Player.SwitchCamera.WasPressedThisFrame())
        {
            isThirdPerson = !isThirdPerson;
        }
    }

    private void HandleCameraPosition()
    {
        float targetBlend = isThirdPerson ? 1f : 0f;

        cameraBlend = Mathf.Lerp(cameraBlend, targetBlend, 1f - Mathf.Exp(-cameraTransitionSpeed * Time.deltaTime));

        if (Mathf.Abs(cameraBlend - targetBlend) < 0.001f)
        {
            cameraBlend = targetBlend;
        }

        Vector3 fpsPosition = cameraHolder.position + transform.TransformVector(fpsLocalPosition);
        Vector3 tpsPosition = tpsCameraPoint.position;
        Vector3 targetPosition = Vector3.Lerp(fpsPosition, tpsPosition, cameraBlend);

        if (cameraBlend > 0f)
        {
            targetPosition = HandleCameraCollision(targetPosition);
        }

        mainCamera.position = targetPosition;
        mainCamera.rotation = cameraHolder.rotation;
    }

    private void HandleCameraFOV()
    {
        if (cameraComponent == null)
            return;

        float fpsTargetFOV = isAiming ? fpsAimFOV : fpsNormalFOV;
        float tpsTargetFOV = isAiming ? tpsAimFOV : tpsNormalFOV;
        float targetFOV = Mathf.Lerp(fpsTargetFOV, tpsTargetFOV, cameraBlend);

        cameraComponent.fieldOfView = Mathf.Lerp(cameraComponent.fieldOfView, targetFOV, 1f - Mathf.Exp(-aimTransitionSpeed * Time.deltaTime));
    }

    private Vector3 HandleCameraCollision(Vector3 targetPosition)
    {
        Vector3 origin = cameraHolder.position;
        Vector3 direction = targetPosition - origin;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return targetPosition;

        direction.Normalize();

        if (Physics.SphereCast(origin, collisionRadius, direction, out RaycastHit hit, distance, collisionLayers, QueryTriggerInteraction.Ignore))
        {
            float safeDistance = Mathf.Max(0f, hit.distance - collisionPadding);

            return origin + direction * safeDistance;
        }

        return targetPosition;
    }

    public bool IsThirdPerson()
    {
        return isThirdPerson;
    }

    public bool IsAiming()
    {
        return isAiming;
    }
}
