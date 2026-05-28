using LowPolyGame.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LowPolyGame.Gameplay.Input
{
    public sealed class PlayerInputProvider : MonoBehaviour, IInputProvider
    {
        [SerializeField] private InputActionReference movementAction;
        [SerializeField] private InputActionReference jumpAction;

        public Vector2 Movement { get; private set; }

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
            JumpPressed = jumpAction != null && jumpAction.action.WasPressedThisFrame();
            JumpReleased = jumpAction != null && jumpAction.action.WasReleasedThisFrame();
        }
    }
}
