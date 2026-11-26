using Template.Features.ProjectInit;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStatesFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IGameplayStatesFactory, GameplayStatesFactory>();

            Container.BindInterfacesAndSelfTo<GameplayStatesContext>().AsSingle();
        }
    }
}