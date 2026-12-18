namespace Gameplay.Features.Pause
{
    public interface IPauseService
    {
        public bool IsPaused { get; }
        
        public void Pause();
        public void Resume();
    }
}