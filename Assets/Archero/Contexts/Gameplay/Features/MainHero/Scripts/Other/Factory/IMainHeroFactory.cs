using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.MainHero
{
    public interface IMainHeroFactory
    {
        public Entity Create(Vector3 position);
    }
}