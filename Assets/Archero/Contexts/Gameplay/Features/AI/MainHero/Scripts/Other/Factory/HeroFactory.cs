using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.AI.MainHero
{
    public sealed class HeroFactory : IHeroFactory
    {
        private readonly IEntityFactory _entityFactory;
        private readonly IBrainsFactory _brainsFactory;

        public HeroFactory(IEntityFactory entityFactory, IBrainsFactory brainsFactory)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
        }

        public Entity Create(Vector3 position)
        {
            Entity hero = _entityFactory.Create(EntityType.Hero, position);
            _brainsFactory.Create(hero, EntityType.Hero);

            return hero;
        }
    }
}