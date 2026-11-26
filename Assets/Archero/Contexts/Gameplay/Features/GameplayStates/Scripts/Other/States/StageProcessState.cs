using Gameplay.Features.Stages;
using Gameplay.Features.StateMachine;

namespace Gameplay.Features.GameplayStates
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly IStageProviderService _stageProviderService;

        public StageProcessState(IStageProviderService stageProviderService)
        {
            _stageProviderService = stageProviderService;
        }

        public override void Enter()
        {
            base.Enter();
            
            _stageProviderService.SwitchToNextStage();
            _stageProviderService.StartCurrent();
        }

        public void Update(float deltaTime)
        {
            _stageProviderService.UpdateCurrent(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();
            
            _stageProviderService.CleanupCurrent();
        }
    }
}