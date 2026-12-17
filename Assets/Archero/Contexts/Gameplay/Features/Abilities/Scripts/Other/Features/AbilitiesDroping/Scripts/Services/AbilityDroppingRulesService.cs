using System.Linq;
using Gameplay.Features.EntityCore.Features.StatsFeature;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities.Scripts.Other.Features.AbilitiesDroping
{
    public class AbilityDroppingRulesService : IAbilityDroppingRulesService
    {
        public bool IsAvailable(AbilityConfig config, Entity entity)
        {
            if (!entity.TryGet<AbilitiesList>(out AbilitiesList list))
                return false;

            if (list.All.Any(a => a.ID == config.ID))
                return false;

            return config switch
            {
                StatChangeAbilityConfig c => IsStatChangeAvailable(c, entity),
                _ => true
            };
        }

        private bool IsStatChangeAvailable(StatChangeAbilityConfig config, Entity entity)
        {
            return entity.TryGet<Stats>(out Stats stats) && stats.TryGet(config.StatType, out _);
        }
    }
}