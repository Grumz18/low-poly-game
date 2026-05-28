namespace LowPolyGame.Gameplay.Character.States
{
    public sealed class JumpState : PlayerState
    {
        public JumpState(PlayerController playerController) : base(playerController)
        {
        }

        public override void Enter()
        {
            PlayerController.StartJump();
        }

        public override void Tick(float deltaTime)
        {
            PlayerController.ApplyGravity(deltaTime);
            PlayerController.Move(deltaTime);

            if (PlayerController.VerticalVelocity <= 0f)
            {
                PlayerController.ChangeToFallState();
            }
        }
    }
}
