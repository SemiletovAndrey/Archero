namespace Gameplay.Features.GameplayStates
{
    public interface IGameplayStatesFactory
    {
        public PreparationState CreatePreparationState();
        public StageProcessState CreateStageProcessState();
        public WinState CreateWinState();
        public DefeatState CreateDefeatState();
        public GameplayStateMachine CreateGameplayStateMachine();
        public GameplayStateMachine CreateCoreLoopState();
    }
}