using Gameplay.Features.LifeCycle;
using Gameplay.Features.MainHero;
using Gameplay.Features.Pause;
using Gameplay.Features.Stages;
using Gameplay.Scripts;
using Persistance.Features.LevelProgression;
using Persistance.Features.User.Features.JsonUser;
using Template.Features.DataStorage;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using Template.Features.Popups;
using Template.Scripts.Utils;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStatesFactory : IGameplayStatesFactory
    {
        private readonly IPreparationTriggerService _preparationTriggerService;
        private readonly IStageProviderService _stageProviderService;
        private readonly ILevelProgressionService _levelProgressionService;
        private readonly ILevelSelectionService _levelSelectionService;
        private readonly IDataProvider<PlayerData> _dataProvider;
        private readonly IGameStateMachine _gameStateMachine;
        private readonly IInputProviderManager _inputProviderManager;
        private readonly IPauseService _pauseService;
        private readonly IMainHeroHolderService _mainHeroHolderService;
        private readonly IPopupSystem _popupSystem;

        public GameplayStatesFactory(IPreparationTriggerService preparationTriggerService,
            IStageProviderService stageProviderService, ILevelProgressionService levelProgressionService,
            IDataProvider<PlayerData> dataProvider,
            IGameStateMachine gameStateMachine, IInputProviderManager inputProviderManager,
            IMainHeroHolderService mainHeroHolderService, ILevelSelectionService levelSelectionService,
            IPopupSystem popupSystem, IPauseService pauseService)
        {
            _preparationTriggerService = preparationTriggerService;
            _stageProviderService = stageProviderService;
            _dataProvider = dataProvider;
            _gameStateMachine = gameStateMachine;
            _inputProviderManager = inputProviderManager;
            _mainHeroHolderService = mainHeroHolderService;
            _levelSelectionService = levelSelectionService;
            _popupSystem = popupSystem;
            _pauseService = pauseService;
            _levelProgressionService = levelProgressionService;
        }

        public PreparationState CreatePreparationState()
        {
            return new PreparationState(_preparationTriggerService, _inputProviderManager);
        }

        public StageProcessState CreateStageProcessState()
        {
            return new StageProcessState(_stageProviderService);
        }

        public WinState CreateWinState()
        {
            return new WinState(_inputProviderManager, _pauseService, _levelProgressionService, _levelSelectionService,
                _dataProvider, _popupSystem);
        }

        public DefeatState CreateDefeatState()
        {
            return new DefeatState(_inputProviderManager, _pauseService, _gameStateMachine, _popupSystem);
        }

        public GameplayStateMachine CreateGameplayStateMachine()
        {
            GameplayStateMachine coreLoopState = CreateCoreLoopState();

            DefeatState defeatState = CreateDefeatState();
            WinState winState = CreateWinState();

            ICompositeCondition coreLoopToWinStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() => _preparationTriggerService.HasMainHeroContact.Value))
                .Add(new FuncCondition(() => _stageProviderService.CurrentStageResult.Value == StageResults.Completed))
                .Add(new FuncCondition(() => _stageProviderService.HasNextStage() == false));

            ICompositeCondition coreLoopToDefeatStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() =>
                {
                    if (_mainHeroHolderService.MainHero != null)
                        return _mainHeroHolderService.MainHero.Get<IsDead>().Value;

                    return false;
                }));

            GameplayStateMachine gameplayCycle = new GameplayStateMachine();

            gameplayCycle.AddState(coreLoopState);
            gameplayCycle.AddState(defeatState);
            gameplayCycle.AddState(winState);

            gameplayCycle.AddTransition(coreLoopState, winState, coreLoopToWinStateCondition);
            gameplayCycle.AddTransition(coreLoopState, defeatState, coreLoopToDefeatStateCondition);

            return gameplayCycle;
        }

        public GameplayStateMachine CreateCoreLoopState()
        {
            PreparationState preparationState = CreatePreparationState();
            StageProcessState stageProcessState = CreateStageProcessState();

            ICompositeCondition preparationStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() => _preparationTriggerService.HasMainHeroContact.Value))
                .Add(new FuncCondition(() => _stageProviderService.HasNextStage()));

            FuncCondition stageProcessToPreparationCondition = new FuncCondition(() =>
                _stageProviderService.CurrentStageResult.Value == StageResults.Completed);

            GameplayStateMachine coreLoopState = new GameplayStateMachine();

            coreLoopState.AddState(preparationState);
            coreLoopState.AddState(stageProcessState);

            coreLoopState.AddTransition(preparationState, stageProcessState, preparationStateCondition);
            coreLoopState.AddTransition(stageProcessState, preparationState, stageProcessToPreparationCondition);

            return coreLoopState;
        }
    }
}