using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities
{
    public interface IAbilityFactory
    {
        public Ability Create(AbilityConfig config, Entity owner);
    }
}