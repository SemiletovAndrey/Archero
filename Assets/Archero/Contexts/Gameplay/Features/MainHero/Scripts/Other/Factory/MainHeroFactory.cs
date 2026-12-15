using Gameplay.Features.Abilities;
using Gameplay.Features.AI;
using Persistance.Features.EntityCore;
using Template.Features.Config.Local;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.MainHero
{
    public sealed class MainHeroFactory : IMainHeroFactory
    {
        private readonly IEntityFactory _entityFactory;
        private readonly IBrainsFactory _brainsFactory;
        private readonly IInputProviderManager _inputProviderManager;
        private readonly IAbilityService _abilityService;
        private readonly ILocalConfigService _localConfigService;

        public MainHeroFactory(IEntityFactory entityFactory, IBrainsFactory brainsFactory, IInputProviderManager inputProviderManager, IAbilityService abilityService, ILocalConfigService localConfigService)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
            _inputProviderManager = inputProviderManager;
            _abilityService = abilityService;
            _localConfigService = localConfigService;
        }

        public Entity Create(Vector3 position)
        {
            Entity hero = _entityFactory.Create(EntityType.Hero, position);
            _brainsFactory.Create(hero, EntityType.Hero);
            
            AbilitiesConfigsContainer abilitiesConfigsContainer = _localConfigService.GetConfig<AbilitiesConfigsContainer>();

            _abilityService.Give(abilitiesConfigsContainer.AbilitiesConfigs[0], hero);
            _abilityService.Give(abilitiesConfigsContainer.AbilitiesConfigs[0], hero);
            _abilityService.Give(abilitiesConfigsContainer.AbilitiesConfigs[0], hero);
            _abilityService.Give(abilitiesConfigsContainer.AbilitiesConfigs[0], hero);
            
            return hero;
        }
    }
}