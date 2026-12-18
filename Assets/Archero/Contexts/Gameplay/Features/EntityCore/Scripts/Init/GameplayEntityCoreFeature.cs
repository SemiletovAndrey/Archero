using Cysharp.Threading.Tasks;
using Gameplay.Features.Abilities;
using Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes;
using Template.Features.ProjectInit;

namespace Gameplay.Features.EntityCore
{
    public class GameplayEntityCoreFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IEntityConfigService, EntityConfigService>();
            BindAsSingle<IDropAbilityOnMainHeroLevelUpService, DropAbilityOnMainHeroLevelUpService>();
            
            Container.BindInterfacesTo<GhostEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<HeroEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<ProjectileEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<TeleportatorEntityRecipe>().AsSingle();
            Container.BindInterfacesTo<ContactTriggerEntityRecipe>().AsSingle();
        }

        protected override UniTask InitServices()
        {
            ResolveAs<IDropAbilityOnMainHeroLevelUpService, DropAbilityOnMainHeroLevelUpService>().Init();
            return base.InitServices();
        }
    }
}
