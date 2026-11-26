using Gameplay.Features.AI;
using Gameplay.Features.EntityCore;
using Gameplay.Features.GameplayStates;
using Gameplay.Features.MainHero;
using Gameplay.Features.Stages;
using Persistance.Features.EntityCore;
using Persistance.Features.GameLoopFeature;
using Template.Features.ClassFactory;
using Template.Features.GameFlow.Scripts;
using Template.Features.ProjectInit;
using UnityEngine;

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
            
            Container.Bind<IGameplaySessionService>().To<GameplaySessionService>().AsSingle();
        }

        protected override void AddFeatures()
        {
            AddFeature<GameplayNavigationFeature>();
            AddFeature<EntityCoreFeature>();
            AddFeature<GameLoopFeature>();
            AddFeature<GameplayEntityCoreFeature>();
            AddFeature<AiBrainFeature>();
            AddFeature<MainHeroFeature>();
            AddFeature<GameplayStatesFeature>();
            AddFeature<StageFeature>();
        }
    }
}