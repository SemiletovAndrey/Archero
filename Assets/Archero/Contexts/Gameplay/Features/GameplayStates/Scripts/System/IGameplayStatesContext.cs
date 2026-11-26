namespace Gameplay.Features.GameplayStates
{
    public interface IGameplayStatesContext
    {
        void Run();
        void Update(float deltaTime);
    }
}