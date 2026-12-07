using Gameplay.Features.Stages;
using Gameplay.Features.Stages.Presenters;
using Gameplay.Features.StateMachine;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using Template.Features.Popups;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class DefeatState : EndGameState, IUpdatableState
    {
        private readonly IGameStateMachine _gameStateMachine;
        private readonly IPopupSystem _popupSystem;

        public DefeatState(IInputProviderManager inputProviderManager,
            IGameStateMachine gameStateMachine, IPopupSystem popupSystem) : base(inputProviderManager)
        {
            _gameStateMachine = gameStateMachine;
            _popupSystem = popupSystem;
        }

        public override void Enter()
        {
            base.Enter();
            
            _popupSystem.Open<DefeatPopup, EmptyPopupPayload, IDefeatPopupView, DefeatPopupPresenter>(new());
        }

        public void Update(float deltaTime)
        {
        }
    }
}