using Gameplay.Features.AI;
using Persistance.Features.EntityCore;
using Template.Features.NewInputFeature;
using UnityEngine;

namespace Gameplay.Features.MainHero
{
    public sealed class MainHeroFactory : IMainHeroFactory
    {
        private readonly IEntityFactory _entityFactory;
        private readonly IBrainsFactory _brainsFactory;
        private readonly IInputProviderManager _inputProviderManager;

        public MainHeroFactory(IEntityFactory entityFactory, IBrainsFactory brainsFactory, IInputProviderManager inputProviderManager)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
            _inputProviderManager = inputProviderManager;
        }

        public Entity Create(Vector3 position)
        {
            Entity hero = _entityFactory.Create(EntityType.Hero, position);
            _brainsFactory.Create(hero, EntityType.Hero);
            
            return hero;
        }
    }
}