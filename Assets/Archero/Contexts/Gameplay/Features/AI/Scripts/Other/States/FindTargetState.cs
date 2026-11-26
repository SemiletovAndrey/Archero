using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.StateMachine;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.AI
{
    public class FindTargetState : State, IUpdatableState
    {
        private ITargetSelector _targetSelector;
        private IEntityWorld _entityWorld;
        private ReactiveVariable<Entity> _currentTarget;
        
        private const float RetargetInterval = 0.2f;
        private float _timer;

        public FindTargetState(ITargetSelector targetSelector, IEntityWorld entityWorld,
            Entity entity)
        {
            _targetSelector = targetSelector;
            _entityWorld = entityWorld;
            _currentTarget = entity.Get<CurrentTarget>();
        }
        
        public override void Enter()
        {
            base.Enter();
            _timer = 0f;
        }
        

        public void Update(float deltaTime)
        {
            Entity current = _currentTarget.Value;
            if (current != null && !current.IsAlive)
                _currentTarget.Value = null;

            _timer -= deltaTime;
            if (_timer > 0f) return;
            _timer = RetargetInterval;

            Entity target = _targetSelector.SelectTargetFrom(_entityWorld.Entities);
            if (_currentTarget.Value != target)
                _currentTarget.Value = target;
        }
    }
}