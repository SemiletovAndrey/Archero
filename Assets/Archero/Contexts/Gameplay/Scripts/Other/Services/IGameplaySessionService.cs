namespace Gameplay.Scripts
{
    public interface IGameplaySessionService
    {
        public int Level { get; }
        public void SetLevel(int level);
    }
}