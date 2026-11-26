namespace Persistance.Features.LevelProgression
{
    public class LevelSelectionService: ILevelSelectionService
    {
        public int Level { get; private set; }
        public void Select(int level) => Level = level;
    }
}