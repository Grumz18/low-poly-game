using LowPolyGame.Core.Input;
using LowPolyGame.Gameplay.Character.States;
using UnityEngine;

namespace LowPolyGame.Gameplay.Character
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        private const float GroundedVerticalVelocity = -2f;
        private const float MovementInputThreshold = 0.01f;

        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private MonoBehaviour inputProviderBehaviour;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpHeight = 1.5f;
        [SerializeField] private float gravity = -24f;

        private readonly StateMachine stateMachine = new StateMachine();

        private IInputProvider inputProvider;
        private IdleState idleState;
        private MoveState moveState;
        private JumpState jumpState;
        private FallState fallState;

        public bool IsGrounded => characterController.isGrounded;

        public bool HasMovementInput => InputProvider.MovementDirection.sqrMagnitude > MovementInputThreshold;

        public bool JumpPressed => InputProvider.JumpPressed;

        public float VerticalVelocity { get; private set; }

        public Vector3 CurrentVelocity { get; private set; }

        public float MoveSpeed => moveSpeed;

        private IInputProvider InputProvider => inputProvider;

        private void Awake()
        {
            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }

            inputProvider = inputProviderBehaviour as IInputProvider;

            if (inputProvider == null)
            {
                Debug.LogError("PlayerController requires an input provider.", this);
                enabled = false;
                return;
            }

            idleState = new IdleState(this);
            moveState = new MoveState(this);
            jumpState = new JumpState(this);
            fallState = new FallState(this);
        }

        private void Start()
        {
            stateMachine.ChangeState(IsGrounded ? idleState : fallState);
        }

        private void Update()
        {
            stateMachine.Tick(Time.deltaTime);
        }

        public void ChangeToIdleState()
        {
            stateMachine.ChangeState(idleState);
        }

        public void ChangeToMoveState()
        {
            stateMachine.ChangeState(moveState);
        }

        public void ChangeToJumpState()
        {
            stateMachine.ChangeState(jumpState);
        }

        public void ChangeToFallState()
        {
            stateMachine.ChangeState(fallState);
        }

        public void StartJump()
        {
            VerticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        public void ApplyGroundedGravity()
        {
            if (IsGrounded && VerticalVelocity < 0f)
            {
                VerticalVelocity = GroundedVerticalVelocity;
            }
        }

        public void ApplyGravity(float deltaTime)
        {
            VerticalVelocity += gravity * deltaTime;
        }

        public void Move(float deltaTime)
        {
            Move(InputProvider.MovementDirection, deltaTime);
        }

        public void Move(Vector3 cameraRelativeMovement, float deltaTime)
        {
            Vector3 horizontalMovement = cameraRelativeMovement;
            horizontalMovement.y = 0f;

            if (horizontalMovement.sqrMagnitude > MovementInputThreshold)
            {
                transform.rotation = Quaternion.LookRotation(horizontalMovement);
            }

            Vector3 velocity = horizontalMovement * moveSpeed;
            velocity.y = VerticalVelocity;

            CollisionFlags collisionFlags = characterController.Move(velocity * deltaTime);

            if ((collisionFlags & CollisionFlags.Above) != 0 && VerticalVelocity > 0f)
            {
                VerticalVelocity = 0f;
                velocity.y = VerticalVelocity;
            }

            CurrentVelocity = velocity;
        }
    }
}
