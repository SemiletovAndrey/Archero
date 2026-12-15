using Gameplay.Features.EntityCore.Features.StatsFeature;
using UnityEngine;

namespace Gameplay.Features.Abilities
{
    [CreateAssetMenu(fileName = "Config_StatChangeAbility", menuName = "SO/Gameplay/Abilities/StatChangeAbilityConfig")]
    public class StatChangeAbilityConfig : AbilityConfig
    {
        [field: SerializeField] public StatType StatType { get; private set; }
        [field: SerializeField] public ModifierType Operation { get; private set; }
        [field: SerializeField] public float Value { get; private set; }

        public StatModifier CreateModifier() => new StatModifier(Operation, Value);
    }
}