namespace Persistance.Features.LevelProgression
{
    public interface ILevelSelectionService
    {
        public int Level { get; }
        public void Select(int level);
    }
}