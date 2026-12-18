using Gameplay.Features.Pause;
using Gameplay.Features.StateMachine;
using Template.Features.NewInputFeature;
using Template.Features.NewInputFeature.Scripts.Example;

namespace Gameplay.Features.GameplayStates
{
    public abstract class EndGameState : State
    {
        private readonly IInputProviderManager _inputProviderManager;
        private readonly IPauseService _pauseService;

        protected EndGameState(IInputProviderManager inputProviderManager, IPauseService pauseService)
        {
            _inputProviderManager = inputProviderManager;
            _pauseService = pauseService;
        }

        public override void Enter()
        {
            base.Enter();
            _inputProviderManager.GetProvider<ArcheroInputProvider>().Disable();
            _pauseService.Pause();
        }

        public override void Exit()
        {
            _inputProviderManager.GetProvider<ArcheroInputProvider>().Enable();
            _pauseService.Resume();
        }
    }
}