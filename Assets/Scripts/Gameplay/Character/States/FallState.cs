namespace LowPolyGame.Gameplay.Character.States
{
    public sealed class FallState : PlayerState
    {
        public FallState(PlayerController playerController) : base(playerController)
        {
        }

        public override void Tick(float deltaTime)
        {
            PlayerController.ApplyGravity(deltaTime);
            PlayerController.Move(deltaTime);

            if (!PlayerController.IsGrounded)
            {
                return;
            }

            PlayerController.ApplyGroundedGravity();

            if (PlayerController.HasMovementInput)
            {
                PlayerController.ChangeToMoveState();
                return;
            }

            PlayerController.ChangeToIdleState();
        }
    }
}
