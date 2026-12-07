using Contexts.Gameplay;
using Cysharp.Threading.Tasks;
using Persistance.Features.LevelProgression;
using Template.Features.GameStateMachine;
using Template.Features.Popups;
using Template.Gameplay;

namespace Gameplay.Features.Stages.Presenters
{
    public class DefeatPopupPresenter : IPopupPresenter<EmptyPopupPayload>
    {
        private const string TitleName = "YOU LOSE!";

        private readonly IDefeatPopupView _view;
        private readonly IGameStateMachine _gameStateMachine;
        private readonly ILevelSelectionService _levelSelectionService;

        public DefeatPopupPresenter(IDefeatPopupView view, IGameStateMachine gameStateMachine, ILevelSelectionService levelSelectionService)
        {
            _view = view;
            _gameStateMachine = gameStateMachine;
            _levelSelectionService = levelSelectionService;
        }

        public void Init()
        {
            _view.RestartClicked += OnRestartClicked;
            _view.ExitClicked += OnExitClicked;

            _view.SetTitle(TitleName);
        }

        public UniTask Activate(EmptyPopupPayload payload)
        {
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            _view.RestartClicked -= OnRestartClicked;
            _view.ExitClicked -= OnExitClicked;
        }

        private void OnRestartClicked()
        {
            _gameStateMachine.Enter<GameplayState, GamePlayStatePayloads>(
                new GamePlayStatePayloads(_levelSelectionService.Level));
        }

        private void OnExitClicked()
        {
            _gameStateMachine.Enter<MenuState>();
        }
    }
}