using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.AI.MainHero
{
    public interface IHeroFactory
    {
        public Entity Create(Vector3 position);
    }
}