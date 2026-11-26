using Gameplay.Features.Stages;
using Gameplay.Features.StateMachine;
using Template.Features.NewInputFeature;
using Template.Features.NewInputFeature.Scripts.Example;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class PreparationState : State, IUpdatableState
    {
        private readonly IPreparationTriggerService _preparationTriggerService;
        private readonly IInputProviderManager _inputProviderManager;

        public PreparationState(IPreparationTriggerService preparationTriggerService, IInputProviderManager inputProviderManager)
        {
            _preparationTriggerService = preparationTriggerService;
            _inputProviderManager = inputProviderManager;
        }

        public override void Enter()
        {
            base.Enter();
            
            _inputProviderManager.EnableProvider<ArcheroInputProvider>();
            
            Vector3 nextStageTriggerPosition = Vector3.zero + Vector3.forward * 4;
            _preparationTriggerService.Create(nextStageTriggerPosition);
        }

        public void Update(float deltaTime)
        {
            _preparationTriggerService.Update(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();
            _preparationTriggerService.Cleanup();
        }
    }
}