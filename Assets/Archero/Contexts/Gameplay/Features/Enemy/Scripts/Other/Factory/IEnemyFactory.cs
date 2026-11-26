using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.AI.Enemy
{
    public interface IEnemyFactory
    {
        public Entity Create(EntityType type, Vector3 position);
    }
}