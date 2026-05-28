namespace LowPolyGame.Gameplay.Character.States
{
    public sealed class MoveState : PlayerState
    {
        public MoveState(PlayerController playerController) : base(playerController)
        {
        }

        public override void Tick(float deltaTime)
        {
            if (!PlayerController.IsGrounded)
            {
                PlayerController.ChangeToFallState();
                return;
            }

            if (PlayerController.JumpPressed)
            {
                PlayerController.ChangeToJumpState();
                return;
            }

            if (!PlayerController.HasMovementInput)
            {
                PlayerController.ChangeToIdleState();
                return;
            }

            PlayerController.ApplyGroundedGravity();
            PlayerController.Move(deltaTime);
        }
    }
}
