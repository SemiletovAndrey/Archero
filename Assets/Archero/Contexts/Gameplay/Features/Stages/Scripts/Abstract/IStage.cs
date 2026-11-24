using System;
using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.Stages
{
    public interface IStage : IDisposable
    {
        public IReadOnlyEvent CompletedEvent { get; }


        public void Start();
        public void Update(float deltaTime);
        public void Cleanup();
    }
}