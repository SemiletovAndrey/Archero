using Cysharp.Threading.Tasks;
using Template.Features.GameStateMachine;
using Template.Features.Popups;

namespace Gameplay.Features.Stages.Presenters
{
    public class WinPopupPresenter : IPopupPresenter<EmptyPopupPayload>
    {
        private const string TitleName = "YOU WIN!";
        
        private readonly IWinPopupView _view;
        private readonly IGameStateMachine _gameStateMachine;

        public WinPopupPresenter(IWinPopupView view, IGameStateMachine gameStateMachine)
        {
            _view = view;
            _gameStateMachine = gameStateMachine;
        }

        public void Init()
        {
            _view.ContinueClicked += OnContinueClicked;
            
            _view.SetTitle(TitleName);
        }

        public UniTask Activate(EmptyPopupPayload payload)
        {
            return UniTask.CompletedTask;
        }
        
        public void Dispose()
        {
            _view.ContinueClicked -= OnContinueClicked;
        }
        
        private void OnContinueClicked()
        {
            _gameStateMachine.Enter<MenuState>();
        }
    }
}