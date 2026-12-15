using System.Collections.Generic;
using System.Linq;
using Template.Features.Config.Local;
using UnityEngine;

namespace Gameplay.Features.Abilities
{
    [CreateAssetMenu(fileName = "Config_AbilitiesConfigsContainer", menuName = "SO/Gameplay/Abilities/Container")]
    public class AbilitiesConfigsContainer : BaseLocalFeatureConfig
    {
        [SerializeField] private List<AbilityConfig> _abilitiesConfigs;
        
        public IReadOnlyList<AbilityConfig> AbilitiesConfigs => _abilitiesConfigs;

        public AbilityConfig GetConfigBy(string ID) => _abilitiesConfigs.First(config => config.ID == ID);
    }
}