using LowPolyGame.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LowPolyGame.Gameplay.Input
{
    public sealed class PlayerInputProvider : MonoBehaviour, IInputProvider
    {
        [SerializeField] private InputActionReference movementAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private Transform cameraTransform;

        public Vector2 Movement { get; private set; }

        public Vector3 MovementDirection { get; private set; }

        public bool JumpPressed { get; private set; }

        public bool JumpReleased { get; private set; }

        private void OnEnable()
        {
            movementAction?.action?.Enable();
            jumpAction?.action?.Enable();
        }

        private void OnDisable()
        {
            movementAction?.action?.Disable();
            jumpAction?.action?.Disable();
        }

        private void Update()
        {
            Movement = movementAction != null ? movementAction.action.ReadValue<Vector2>() : Vector2.zero;
            MovementDirection = GetCameraRelativeMovement();
            JumpPressed = jumpAction != null && jumpAction.action.WasPressedThisFrame();
            JumpReleased = jumpAction != null && jumpAction.action.WasReleasedThisFrame();
        }

        public Vector3 GetCameraRelativeMovement()
        {
            if (Movement.sqrMagnitude <= 0f)
            {
                return Vector3.zero;
            }

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;

            forward.y = 0f;
            right.y = 0f;

            if (forward.sqrMagnitude <= Mathf.Epsilon)
            {
                forward = Vector3.forward;
            }

            if (right.sqrMagnitude <= Mathf.Epsilon)
            {
                right = Vector3.right;
            }

            forward.Normalize();
            right.Normalize();

            Vector3 movement = right * Movement.x + forward * Movement.y;

            if (movement.sqrMagnitude > 1f)
            {
                movement.Normalize();
            }

            return movement;
        }
    }
}
