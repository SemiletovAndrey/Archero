using Gameplay.Features.AI;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.MainHero;
using Gameplay.Features.Stages;
using Persistance.Features.EntityCore;
using Template.Features.NewInputFeature;
using UnityEngine;
using Zenject;

namespace Gameplay.Scripts
{
    public class TestGameplay : MonoBehaviour
    {
        [SerializeField] private StageConfig _stageConfig;
        
        private IBrainsFactory _brainsFactory;
        private IMainHeroFactory _mainHeroFactory;
        private IInputBus _inputBus;
        private IStagesFactory _stagesFactory;

        private bool _isRunning;
        private Entity _testEntity;
        private Entity _ghost;
        private Entity _teleportator;
        private IStage _stage;

        [Inject]
        private void Construct(IBrainsFactory brainsFactory, IInputBus inputBus,
            IStagesFactory stagesFactory, IMainHeroFactory mainHeroFactory)
        {
            _brainsFactory = brainsFactory;
            _inputBus = inputBus;
            _stagesFactory = stagesFactory;
            _mainHeroFactory = mainHeroFactory;
        }

        public void Run()
        {
            _testEntity = _mainHeroFactory.Create( Vector3.zero - Vector3.forward * 2);
            
            _stage = _stagesFactory.Create(_stageConfig);
            _stage.CompletedEvent.Subscribe(OnCompleted);
            _stage.Start();

            _inputBus.Subscribe<AttackSignal>(OnAttackSignal);
            _isRunning = true;
        }

        private void OnCompleted()
        {
            Debug.Log($"VICTORY");
            _stage.Cleanup();
        }

        private void OnDestroy()
        {
            _inputBus.Unsubscribe<AttackSignal>(OnAttackSignal);
        }

        private void Update()
        {
            if(!_isRunning)
                return;
            
            _stage.Update(Time.deltaTime);
        }

        private void OnAttackSignal(AttackSignal signal)
        {
        }

        [ContextMenu("AddBrainFor Ghost")]
        private void AddBrainForGhost()
        {
            _brainsFactory.Create(_ghost, EntityType.Ghost);
        }
        
        [ContextMenu("AddBrainFor Teleportator")]
        private void AddBrainForTeleportator()
        {
            _brainsFactory.Create(_teleportator, EntityType.Teleportator);
        }
        
        [ContextMenu("AddBrainFor Main hero")]
        private void AddBrainForMainHero()
        {
            _brainsFactory.Create(_testEntity,EntityType.Hero);
        }
    }
}