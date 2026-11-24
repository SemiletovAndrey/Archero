using Contexts.Scripts.Utilities.Reactive;
using UnityEngine;

namespace Gameplay.Features.Stages
{
    public interface IPreparationTriggerService
    {
        public IReadOnlyVariable<bool> HasMainHeroContact { get; }
        public void Create(Vector3 position);
        public void Update(float deltaTime);
        public void Cleanup();
    }
}