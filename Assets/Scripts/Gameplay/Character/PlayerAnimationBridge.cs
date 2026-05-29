using UnityEngine;

namespace LowPolyGame.Gameplay.Character
{
    [DisallowMultipleComponent]
    public sealed class PlayerAnimationBridge : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private PlayerController playerController;

        [Header("Smoothing")]
        [SerializeField, Min(0f)] private float speedDampTime = 0.1f;

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }

            if (playerController == null)
            {
                playerController = GetComponent<PlayerController>();
            }

            if (animator == null)
            {
                Debug.LogError("PlayerAnimationBridge requires an Animator reference.", this);
                enabled = false;
                return;
            }

            if (playerController == null)
            {
                Debug.LogError("PlayerAnimationBridge requires a PlayerController reference.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            Vector3 velocity = playerController.CurrentVelocity;
            Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
            float maxSpeed = Mathf.Max(playerController.MoveSpeed, Mathf.Epsilon);
            float normalizedSpeed = Mathf.Clamp01(horizontalVelocity.magnitude / maxSpeed);

            animator.applyRootMotion = false;
            animator.SetFloat(SpeedHash, normalizedSpeed, speedDampTime, Time.deltaTime);
            animator.SetBool(IsGroundedHash, playerController.IsGrounded);
            animator.SetFloat(VerticalVelocityHash, playerController.VerticalVelocity);
        }
    }
}
