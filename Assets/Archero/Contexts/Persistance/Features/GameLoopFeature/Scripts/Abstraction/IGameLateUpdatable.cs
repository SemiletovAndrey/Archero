namespace Persistance.Features.GameLoopFeature
{
    public interface IGameLateUpdatable
    {
        public void LateUpdate(float deltaTime);
    }
}