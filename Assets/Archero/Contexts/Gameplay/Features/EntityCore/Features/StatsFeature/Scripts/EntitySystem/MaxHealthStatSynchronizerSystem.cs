using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.LifeCycle;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.StatsFeature
{
    public class MaxHealthStatSynchronizerSystem : IInitializableSystem, IDisposableSystem
    {
        private ReactiveVariable<float> _max, _current;
        private IDisposable _subscription;

        public void OnInit(Entity entity)
        {
            _max = entity.Get<MaxHealth>();
            _current = entity.Get<CurrentHealth>();
            Stat stat = entity.Get<Stats>().Get(StatType.MaxHealth);

            Apply(stat.Value.Value);
            _subscription = stat.Value.Subscribe((_, newMax) => Apply(newMax));
        }

        private void Apply(float newMax)
        {
            float ratio = _max.Value > 0f ? _current.Value / _max.Value : 1f;
            _max.Value = newMax;
            _current.Value = newMax * ratio;
        }

        public void OnDispose()
        {
            _subscription?.Dispose();
        }
    }
}