using Cysharp.Threading.Tasks;
using Gameplay.Features.StateMachine;
using Gameplay.Scripts;
using Persistance.Features.LevelProgression;
using Persistance.Features.User.Features.JsonUser;
using Template.Features.DataStorage;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly ILevelProgressionService _levelProgressionService;
        private readonly IGameplaySessionService _gameplaySessionService;
        private readonly IDataProvider<PlayerData> _dataProvider;
        private readonly IGameStateMachine _gameStateMachine;
        
        public WinState(IInputProviderManager inputProviderManager, ILevelProgressionService levelProgressionService,
            IGameplaySessionService gameplaySessionService, IDataProvider<PlayerData> dataProvider,
            IGameStateMachine gameStateMachine) : base(inputProviderManager)
        {
            _levelProgressionService = levelProgressionService;
            _gameplaySessionService = gameplaySessionService;
            _dataProvider = dataProvider;
            _gameStateMachine = gameStateMachine;
        }

        public override void Enter()
        {
            base.Enter();
            
            Debug.Log($"WIN");
            
            _levelProgressionService.AddLevelToCompleted(_gameplaySessionService.Level);

            _dataProvider.SaveAsync().Forget();

            ResetToMenu().Forget();
        }

        public void Update(float deltaTime)
        {
        }

        private async UniTask ResetToMenu()
        {
            await UniTask.WaitForSeconds(5);
            _gameStateMachine.Enter<MenuState>();
        }
    }
}