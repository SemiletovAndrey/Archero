using Gameplay.Features.Stages;
using Gameplay.Features.StateMachine;
using UnityEngine;

namespace Gameplay.Features.GameplayStates
{
    public class PreparationState : State, IUpdatableState
    {
        private readonly IPreparationTriggerService _preparationTriggerService;

        public PreparationState(IPreparationTriggerService preparationTriggerService)
        {
            _preparationTriggerService = preparationTriggerService;
        }

        public override void Enter()
        {
            base.Enter();
            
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