using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Scripts;
using Persistance.Features.LevelProgression;
using Template.Features.Config.Local;
using Template.Features.NewInputFeature;

namespace Gameplay.Features.Stages
{
    public class StageProviderService : IStageProviderService, IDisposable
    {
        private ReactiveVariable<int> _currentStageNumber = new ReactiveVariable<int>();
        private LevelConfig _levelConfig;

        private IStagesFactory _stagesFactory;

        private IStage _currentStage;

        public StageProviderService(IGameplaySessionService session, IStagesFactory stagesFactory,
            ILocalConfigService localConfigService)
        {
            _stagesFactory = stagesFactory;
            _levelConfig = localConfigService.GetConfig<LevelsListConfig>().GetBy(session.Level);
        }

        public IReadOnlyVariable<int> CurrentStageNumber => _currentStageNumber;
        public int StagesCount => _levelConfig.StageConfigs.Count;

        public bool HasNextStage() => CurrentStageNumber.Value < StagesCount;

        public void Dispose()
        {
            _currentStage?.Dispose();
        }

        public void SwitchToNextStage()
        {
            if (HasNextStage() == false)
                throw new ArgumentException("Does not have next stage");

            if (_currentStage != null)
                CleanupCurrent();

            _currentStageNumber.Value++;

            _currentStage = _stagesFactory.Create(_levelConfig.StageConfigs[_currentStageNumber.Value - 1]);
        }

        public void StartCurrent()
        {
            _currentStage.Start();
        }

        public void UpdateCurrent(float deltaTime)
        {
            _currentStage.Update(deltaTime);
        }

        public void CleanupCurrent()
        {
            _currentStage.Cleanup();
        }
    }
}