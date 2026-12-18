using Template.Features.ProjectInit;

namespace Gameplay.Features.Pause
{
    public class PauseFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IPauseService, TimeScalePauseService>();
        }
    }
}