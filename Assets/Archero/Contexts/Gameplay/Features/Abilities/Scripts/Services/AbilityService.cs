using System.Linq;
using Persistance.Features.EntityCore;
using Template.Features.Config.Local;

namespace Gameplay.Features.Abilities
{
    public class AbilityService : IAbilityService
    {
        private readonly IAbilityFactory _factory;
        private readonly AbilitiesConfigsContainer _container;

        public AbilityService(IAbilityFactory factory, ILocalConfigService localConfigService)
        {
            _factory = factory;
            _container = localConfigService.GetConfig<AbilitiesConfigsContainer>();
        }

        public Ability Give(AbilityConfig config, Entity owner)
        {
            Ability ability = _factory.Create(config, owner);
            owner.Get<AbilitiesList>().Add(ability);
            return ability;
        }

        public Ability Give(string id, Entity owner) => Give(_container.GetConfigBy(id), owner);
        
        public bool Take(Ability ability, Entity owner)
        {
            return owner.Get<AbilitiesList>().Remove(ability);
        }

        public bool TakeOne(string id, Entity owner)
        {
            AbilitiesList list = owner.Get<AbilitiesList>();
            Ability found = list.All.FirstOrDefault(a => a.ID == id);
            return found != null && list.Remove(found);
        }

        public void TakeAll(Entity owner)
        {
            owner.Get<AbilitiesList>().Clear();
        }
    }
}