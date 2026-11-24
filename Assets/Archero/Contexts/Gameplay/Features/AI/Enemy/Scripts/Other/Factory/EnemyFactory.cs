using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.AI.Enemy
{
    public sealed class EnemyFactory : IEnemyFactory
    {
        private readonly IEntityFactory _entityFactory;
        private readonly IBrainsFactory _brainsFactory;

        public EnemyFactory(IEntityFactory entityFactory, IBrainsFactory brainsFactory)
        {
            _entityFactory = entityFactory;
            _brainsFactory = brainsFactory;
        }

        public Entity Create(EntityType type, Vector3 position)
        {
            Entity enemy = _entityFactory.Create(type, position);
            _brainsFactory.Create(enemy, type);

            return enemy;
        }
    }
}