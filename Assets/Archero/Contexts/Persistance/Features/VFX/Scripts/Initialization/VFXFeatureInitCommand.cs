using Cysharp.Threading.Tasks;
using Template.Features.ProjectInit;

namespace Game.GameCore.Features.VFX
{
    public class VFXFeatureInitCommand : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IVFXService, VFXService>();
            BindAsSingle<IVFXSystem, VFXSystem>();
        }

        protected override UniTask InitServices()
        {
            Container.Resolve<IVFXService>().Init();
            return UniTask.CompletedTask;
        }

        protected override UniTask InitSystems()
        {
            Container.Resolve<IVFXSystem>().InitAsync();
            return UniTask.CompletedTask;
        }
    }
}