using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore
{
    public readonly struct ProjectileArgs
    {
        public readonly Entity Owner;
        public readonly Vector3 Direction;
        public readonly float Damage;

        public ProjectileArgs(Vector3 direction, float damage, Entity owner)
        {
            Direction = direction;
            Damage = damage;
            Owner = owner;
        }
    }
}