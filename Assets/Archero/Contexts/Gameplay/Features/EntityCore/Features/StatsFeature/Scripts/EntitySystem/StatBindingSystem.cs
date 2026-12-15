using System;
using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.EntityCore.Features.StatsFeature
{
    public class StatBindingSystem : IInitializableSystem, IDisposableSystem
    {
        private readonly StatType _type;
        private readonly Func<Entity, ReactiveVariable<float>> _target;
        private IDisposable _subscription;

        public StatBindingSystem(StatType type, Func<Entity, ReactiveVariable<float>> target)
        {
            _type = type;
            _target = target;
        }

        public void OnInit(Entity entity)
        {
            Stat stat = entity.Get<Stats>().Get(_type);
            ReactiveVariable<float> target = _target(entity);

            target.Value = stat.Value.Value;
            _subscription = stat.Value.Subscribe((_, newValue) => target.Value = newValue);
        }
        
        public void OnDispose()
        {
            _subscription?.Dispose();
        }
    }
}