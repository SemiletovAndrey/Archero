using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities.Scripts.Other.Features.AbilitiesDroping
{
    public interface IAbilityDroppingRulesService
    {
        bool IsAvailable(AbilityConfig config, Entity entity);
    }
}