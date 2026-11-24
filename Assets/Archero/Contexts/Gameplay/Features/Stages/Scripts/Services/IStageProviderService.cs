using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.Stages
{
    public interface IStageProviderService
    {
        public IReadOnlyVariable<int> CurrentStageNumber { get; }
        public int StagesCount { get; }
        public bool HasNextStage();
        public void SwitchToNextStage();
        public void StartCurrent();
        public void UpdateCurrent(float deltaTime);
        public void CleanupCurrent();
    }
}