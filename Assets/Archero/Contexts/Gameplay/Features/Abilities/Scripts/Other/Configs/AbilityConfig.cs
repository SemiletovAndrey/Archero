using Template.Features.Config.Local;
using UnityEngine;

namespace Gameplay.Features.Abilities
{
    public abstract class AbilityConfig : BaseLocalFeatureConfig
    {
        [field: SerializeField] public string ID { get; private set; }
        
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}