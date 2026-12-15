using System;
using System.Collections.Generic;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities
{
    public class AbilityFactory : IAbilityFactory
    {
        private readonly Dictionary<Type, Func<AbilityConfig, Entity, Ability>> _creators = new();

        public AbilityFactory(IEntityFactory entityFactory)
        {
            Register<StatChangeAbilityConfig>((c, owner) => new StatChangeAbility(owner, c));
        }

        private void Register<T>(Func<T, Entity, Ability> creator) where T : AbilityConfig
        {
            _creators[typeof(T)] = (config, owner) => creator((T)config, owner);
        }

        public Ability Create(AbilityConfig config, Entity owner)
        {
            if (_creators.TryGetValue(config.GetType(), out var creator))
                return creator(config, owner);

            throw new ArgumentException($"No creator for {config.GetType().Name}");
        }
    }
}