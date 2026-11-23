using Gameplay.Features.ApplyDamage;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.EntityCore
{
    public class EntitiesHelper
    {
        public static bool TryTakeDamageFrom(Entity source, Entity damageable, float damage)
        {
            if (damageable.TryGet<TakeDamageRequest>(out TakeDamageRequest request) == false)
            {
                return false;
            }

            if (source.TryGet<Team>(out var sourceTeam) && damageable.TryGet<Team>(out var damageTeam))
            {
                if (sourceTeam.Value == damageTeam.Value)
                {
                    return false;
                }
            }
            
            request.Invoke(damage);
            return true;
        }
    }
}