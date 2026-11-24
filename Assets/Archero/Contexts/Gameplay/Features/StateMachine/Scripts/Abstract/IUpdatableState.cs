namespace Gameplay.Features.StateMachine
{
    public interface IUpdatableState : IState
    {
        public void Update(float deltaTime);
    }
}