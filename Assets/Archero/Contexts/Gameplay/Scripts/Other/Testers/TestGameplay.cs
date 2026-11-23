using Gameplay.Features.AI;
using Gameplay.Features.LifeCycle;
using Persistance.Features.EntityCore;
using Template.Features.NewInputFeature;
using UnityEngine;
using Zenject;

namespace Gameplay.Scripts
{
    public class TestGameplay : MonoBehaviour
    {
        private IEntityFactory _entityFactory;
        private IBrainsFactory _brainsFactory;
        private IInputBus _inputBus;

        private bool _isRunning;
        private Entity _testEntity;
        private Entity _ghost;
        private Entity _teleportator;

        [Inject]
        private void Construct(IEntityFactory entityFactory, IBrainsFactory brainsFactory, IInputBus inputBus)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
            _inputBus = inputBus;
        }

        public void Run()
        {
            _testEntity = _entityFactory.Create(EntityType.Hero, Vector3.zero - Vector3.forward * 10);
            _ghost = _entityFactory.Create(EntityType.Ghost, Vector3.zero + Vector3.forward * 5);
            _testEntity.Add(new CurrentTarget());

            _inputBus.Subscribe<AttackSignal>(OnAttackSignal);
            _isRunning = true;
        }

        private void OnDestroy()
        {
            _inputBus.Unsubscribe<AttackSignal>(OnAttackSignal);
        }

        private void Update()
        {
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