using Cysharp.Threading.Tasks;
using Gameplay.Features.Stages;
using Gameplay.Features.Stages.Presenters;
using Gameplay.Features.StateMachine;
using Gameplay.Scripts;
using Persistance.Features.LevelProgression;
using Persistance.Features.User.Features.JsonUser;
using Template.Features.DataStorage;
using Template.Features.NewInputFeature;
using Template.Features.Popups;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly ILevelProgressionService _levelProgressionService;
        private readonly ILevelSelectionService _levelSelectionService;
        private readonly IDataProvider<PlayerData> _dataProvider;
        private readonly IPopupSystem _popupSystem;

        public WinState(IInputProviderManager inputProviderManager, ILevelProgressionService levelProgressionService,
            ILevelSelectionService levelSelectionService, IDataProvider<PlayerData> dataProvider,
            IPopupSystem popupSystem) : base(inputProviderManager)
        {
            _levelProgressionService = levelProgressionService;
            _levelSelectionService = levelSelectionService;
            _dataProvider = dataProvider;
            _popupSystem = popupSystem;
        }

        public override void Enter()
        {
            base.Enter();
            
            _levelProgressionService.AddLevelToCompleted(_levelSelectionService.Level);

            _dataProvider.SaveAsync().Forget();

            _popupSystem.Open<WinPopup, EmptyPopupPayload, IWinPopupView, WinPopupPresenter>(new());
        }

        public void Update(float deltaTime)
        {
        }
    }
}