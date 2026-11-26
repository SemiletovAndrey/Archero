using Cysharp.Threading.Tasks;
using Gameplay.Features.StateMachine;
using Template.Features.GameStateMachine;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class DefeatState : EndGameState, IUpdatableState
    {
        private readonly IGameStateMachine _gameStateMachine;
        
        public DefeatState(IInputProviderManager inputProviderManager,
            IGameStateMachine gameStateMachine) : base(inputProviderManager)
        {
            _gameStateMachine = gameStateMachine;
        }

        public override void Enter()
        {
            base.Enter();
            
            Debug.Log($"LOOSE");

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