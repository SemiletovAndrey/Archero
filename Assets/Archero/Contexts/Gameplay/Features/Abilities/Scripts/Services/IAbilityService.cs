using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities
{
    public interface IAbilityService
    {
        public Ability Give(AbilityConfig config, Entity owner);
        public Ability Give(string id, Entity owner);
        
        public bool Take(Ability ability, Entity owner);
        public bool TakeOne(string id, Entity owner);
        public void TakeAll(Entity owner);
    }
}