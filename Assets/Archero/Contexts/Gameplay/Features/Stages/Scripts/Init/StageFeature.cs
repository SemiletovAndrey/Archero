using Template.Features.ProjectInit;

namespace Gameplay.Features.Stages
{
    public class StageFeature : BaseFeature
    {
        protected override void InstallBindings()
        {
            BindAsSingle<IStagesFactory, StagesFactory>();
            BindAsSingle<IStageProviderService, StageProviderService>();
            BindAsSingle<IPreparationTriggerService, PreparationTriggerService>();
        }
    }
}