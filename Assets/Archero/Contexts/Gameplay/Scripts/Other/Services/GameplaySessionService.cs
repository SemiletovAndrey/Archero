namespace Gameplay.Scripts
{
    public class GameplaySessionService : IGameplaySessionService
    {
        public int Level { get; private set; }
        public void SetLevel(int level) => Level = level;
    }
}