using System.Collections.Generic;
using System.Linq;
using Persistance.Features.EntityCore;
using Template.Features.Config.Local;
using UnityEngine;

namespace Gameplay.Features.Abilities.Scripts.Other.Features.AbilitiesDroping
{
    public class AbilityDropService : IAbilityDropService
    {
        private readonly AbilitiesConfigsContainer _configs;
        private readonly IAbilityDroppingRulesService _abilityRules;

        public AbilityDropService(ILocalConfigService localConfigService, IAbilityDroppingRulesService abilityRules)
        {
            _abilityRules = abilityRules;
            _configs = localConfigService.GetConfig<AbilitiesConfigsContainer>();
        }

        public List<AbilityConfig> Drop(int count, Entity entity)
        {
            List<AbilityConfig> available = _configs.AbilitiesConfigs
                .Where(option => _abilityRules.IsAvailable(option, entity))
                .ToList();

            int amount = Mathf.Min(count, available.Count);
            List<AbilityConfig> selected = new(amount);

            for (int i = 0; i < amount; i++)
            {
                int index = Random.Range(0, available.Count);
                selected.Add(available[index]);
                available.RemoveAt(index);
            }

            return selected;
        }
    }
}