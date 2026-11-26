using System.Threading;
using Cysharp.Threading.Tasks;
using Gameplay.Features.GameplayStates;
using Gameplay.Features.Hud;
using Gameplay.Features.MainHero;
using Persistance.Features.GameLoopFeature;
using Template.Features.GameStateMachine;
using Template.Features.ScreenNavigator;
using UnityEngine;

namespace Gameplay.Scripts
{
    public class GameplaySceneEntryPoint : ISceneEntryPoint
    {
        private readonly IScreenNavigator _screenNavigator;
        private readonly IGameplayStatesContext _gameplayStatesContext;
        private readonly GameplayLoopService _gameplayLoopService;
        private readonly IMainHeroFactory _mainHeroFactory;

        public GameplaySceneEntryPoint(IScreenNavigator screenNavigator, GameplayLoopService gameplayLoopService, IGameplayStatesContext gameplayStatesContext, IMainHeroFactory mainHeroFactory)
        {
            _screenNavigator = screenNavigator;
            _gameplayLoopService = gameplayLoopService;
            _gameplayStatesContext = gameplayStatesContext;
            _mainHeroFactory = mainHeroFactory;
        }

        public UniTask Enter(CancellationToken lifetime)
        {
            _mainHeroFactory.Create(Vector3.zero);
            
            _screenNavigator.NavigateTo<HudItem, HudScreenPayload>(new());
            _gameplayStatesContext.Run();
            _gameplayLoopService.Run();
            
            return UniTask.CompletedTask;
        }
    }
}