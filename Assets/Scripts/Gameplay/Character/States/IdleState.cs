namespace LowPolyGame.Gameplay.Character.States
{
    public sealed class IdleState : PlayerState
    {
        public IdleState(PlayerController playerController) : base(playerController)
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

            if (PlayerController.HasMovementInput)
            {
                PlayerController.ChangeToMoveState();
                return;
            }

            PlayerController.ApplyGroundedGravity();
            PlayerController.Move(deltaTime);
        }
    }
}
