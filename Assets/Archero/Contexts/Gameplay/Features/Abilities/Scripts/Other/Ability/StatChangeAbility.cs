using System;
using Gameplay.Features.EntityCore.Features.StatsFeature;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities
{
    public class StatChangeAbility : Ability
    {
        private readonly Entity _entity;
        private readonly StatChangeAbilityConfig _config;
        private IDisposable _handle;

        public StatChangeAbility(Entity entity, StatChangeAbilityConfig config) : base(config.ID)
        {
            _entity = entity;
            _config = config;
        }

        protected override void OnActivate()
        {
            Stat stat = _entity.Get<Stats>().Get(_config.StatType);
            _handle = stat.AddModifier(_config.CreateModifier());
        }

        protected override void OnDeactivate()
        {
            _handle?.Dispose();
            _handle = null;
        }
    }
}