using System;
using Persistance.Features.GameLoopFeature;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStatesContext : IGameplayStatesContext, IGameUpdatable, IDisposable
    {
        private GameplayStateMachine _gameplayStateMachine;

        private bool _isRunning;

        public GameplayStatesContext(IGameplayStatesFactory statesFactory)
        {
            _gameplayStateMachine = statesFactory.CreateGameplayStateMachine();
        }

        public void Run()
        {
            _gameplayStateMachine.Enter();
            _isRunning = true;
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            _gameplayStateMachine.Update(deltaTime);
        }

        public void Dispose()
        {
            _isRunning = false;
            _gameplayStateMachine.Exit();
            _gameplayStateMachine.Dispose();
        }
    }
}