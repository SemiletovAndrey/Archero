using Gameplay.Features.Abilities.Scripts.Other.Features.AbilitiesDroping;
using Template.Features.ProjectInit;

namespace Gameplay.Features.Abilities
{
    public class AbilitiesFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IAbilityFactory, AbilityFactory>();
            BindAsSingle<IAbilityService, AbilityService>();
            
            BindAsSingle<IAbilityDroppingRulesService, AbilityDroppingRulesService>();
            BindAsSingle<IAbilityDropService, AbilityDropService>();
        }
    }
}