namespace LowPolyGame.Gameplay.Character
{
    public abstract class PlayerState
    {
        protected PlayerState(PlayerController playerController)
        {
            PlayerController = playerController;
        }

        protected PlayerController PlayerController { get; }

        public virtual void Enter()
        {
        }

        public virtual void Exit()
        {
        }

        public abstract void Tick(float deltaTime);
    }

    public sealed class StateMachine
    {
        private PlayerState currentState;

        public void ChangeState(PlayerState nextState)
        {
            if (currentState == nextState)
            {
                return;
            }

            currentState?.Exit();
            currentState = nextState;
            currentState.Enter();
        }

        public void Tick(float deltaTime)
        {
            currentState?.Tick(deltaTime);
        }
    }
}
