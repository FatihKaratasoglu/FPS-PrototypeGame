using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerWeaponIK : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Animator animator;
    [SerializeField] private TwoBoneIKConstraint leftHandIK;
    [SerializeField] private TwoBoneIKConstraint rightHandIK;
    [SerializeField] private MultiAimConstraint upperBodyAim;

    [Header("IK Settings")]
    [SerializeField] private float ikTransitionSpeed = 10f;

    [Range(0f, 1f)]
    [SerializeField] private float leftHandWeight = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float rightHandAimWeight = 1f;

    [Header("Upper Body Aim Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float upperBodyNormalWeight = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float upperBodyAimWeight = 0.5f;

    private void Awake()
    {
        leftHandIK.weight = leftHandWeight;
        rightHandIK.weight = 0.5f;
        upperBodyAim.weight = upperBodyNormalWeight;
    }

    private void Update()
    {
        HandleWeaponIK();
    }

    private void HandleWeaponIK()
    {
        bool isAiming = playerMovement.IsAiming();
        bool isCrouching = animator.GetBool("IsCrouching");
        bool isRunning = animator.GetBool("IsRunning");
        bool isSprinting = animator.GetBool("IsSprinting");
        bool isGrounded = animator.GetBool("IsGrounded");

        // Right Hand IK
        float targetRightWeight = isAiming ? rightHandAimWeight : 0f;

        rightHandIK.weight = Mathf.MoveTowards(rightHandIK.weight, targetRightWeight, ikTransitionSpeed * Time.deltaTime);

        // Left Hand IK
        leftHandIK.weight = leftHandWeight;

        // Upper Body Aim
        float targetUpperBodyWeight;

        if (!isGrounded)
        {
            targetUpperBodyWeight = 0f;
        }
        else if (isAiming)
        {
            targetUpperBodyWeight = upperBodyAimWeight;
        }
        else if (isCrouching || isRunning || isSprinting)
        {
            targetUpperBodyWeight = 0f;
        }
        else
        {
            targetUpperBodyWeight = upperBodyNormalWeight;
        }

        upperBodyAim.weight = Mathf.MoveTowards(upperBodyAim.weight, targetUpperBodyWeight, ikTransitionSpeed * Time.deltaTime);
    }
}
