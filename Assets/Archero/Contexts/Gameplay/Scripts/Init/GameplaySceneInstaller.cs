using Gameplay.Features.Abilities;
using Gameplay.Features.AI;
using Gameplay.Features.EntityCore;
using Gameplay.Features.GameplayStates;
using Gameplay.Features.MainHero;
using Gameplay.Features.Pause;
using Gameplay.Features.Stages;
using Persistance.Features.EntityCore;
using Persistance.Features.GameLoopFeature;
using Template.Features.ClassFactory;
using Template.Features.GameFlow.Scripts;
using Template.Features.Popups;
using Template.Features.ProjectInit;

namespace Gameplay.Scripts
{
    public class GameplaySceneInstaller : BaseInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IClassFactory>().To<ClassFactory>().AsSingle();

            base.InstallBindings();

            Container.BindInstance(new SceneFeatureSet(GetFeatures())).AsSingle();

            Container.BindInterfacesAndSelfTo<GameplaySceneEntryPoint>().AsSingle().NonLazy();
        }

        protected override void AddFeatures()
        {
            AddFeature<GameplayNavigationFeature>();
            AddFeature<EntityCoreFeature>();
            AddFeature<GameLoopFeature>();
            AddFeature<GameplayEntityCoreFeature>();
            AddFeature<AiBrainFeature>();
            AddFeature<AbilitiesFeature>();
            AddFeature<MainHeroFeature>();
            AddFeature<GameplayStatesFeature>();
            AddFeature<StageFeature>();
            AddFeature<PopupsFeature>();
            AddFeature<PauseFeature>();
        }
    }
}