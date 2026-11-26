using Cysharp.Threading.Tasks;
using Template.Features.ProjectInit;

namespace Gameplay.Features.MainHero
{
    public class MainHeroFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IMainHeroFactory, MainHeroFactory>();
            BindAsSingle<IMainHeroHolderService, MainHeroHolderService>();
            Container.BindInterfacesAndSelfTo<HeroBrainBuilder>().AsSingle();
        }

        protected override UniTask InitServices()
        {
            ResolveAs<IMainHeroHolderService, MainHeroHolderService>().Init();
            return base.InitServices();
        }
    }
}