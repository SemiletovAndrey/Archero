namespace Gameplay.Features.Stages
{
    public interface IStagesFactory
    {
        public IStage Create(StageConfig stageConfig);
    }
}