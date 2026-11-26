using System;
using System.Collections.Generic;
using Gameplay.Features.StateMachine;

namespace Gameplay.Features.GameplayStates
{
    public class GameplayStateMachine : StateMachine<IUpdatableState>
    {
        public GameplayStateMachine() : base(new List<IDisposable>())
        {
            
        }
        public GameplayStateMachine(List<IDisposable> disposables) : base(disposables)
        {
        }

        protected override void UpdateLogic(float deltaTime)
        {
            base.UpdateLogic(deltaTime);
            
            CurrentState?.Update(deltaTime);
        }
    }
}