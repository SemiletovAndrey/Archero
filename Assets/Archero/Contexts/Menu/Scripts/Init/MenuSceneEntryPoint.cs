using System.Threading;
using Cysharp.Threading.Tasks;
using Menu.Features.MainMenu.Scripts;
using Template.Features.GameStateMachine;
using Template.Features.ScreenNavigator;
using Template.Features.UILoader;

namespace Menu.Scripts.Init
{
    public class MenuSceneEntryPoint : ISceneEntryPoint
    {
        private readonly ILoadingSystem _loadingSystem;
        private readonly IScreenNavigator _screenNavigator;

        public MenuSceneEntryPoint(ILoadingSystem loadingSystem, IScreenNavigator screenNavigator)
        {
            _loadingSystem = loadingSystem;
            _screenNavigator = screenNavigator;
        }

        public async UniTask Enter(CancellationToken lifetime)
        {
            try
            {
                await _screenNavigator.NavigateTo<MainMenuItem, MainMenuScreenPayload>(new()).AttachExternalCancellation(lifetime);
                _loadingSystem.Hide().Forget();
            }
            finally
            {
                await _loadingSystem.Hide();
            }
        }
    }
}