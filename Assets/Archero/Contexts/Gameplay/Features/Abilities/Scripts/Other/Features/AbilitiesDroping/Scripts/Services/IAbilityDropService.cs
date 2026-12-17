using System.Collections.Generic;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.Abilities.Scripts.Other.Features.AbilitiesDroping
{
    public interface IAbilityDropService
    {
        public List<AbilityConfig> Drop(int count, Entity entity);
    }
}