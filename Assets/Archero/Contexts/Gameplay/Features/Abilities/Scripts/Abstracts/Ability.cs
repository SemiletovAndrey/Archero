using System;

namespace Gameplay.Features.Abilities
{
    public abstract class Ability : IDisposable
    {
        protected Ability(string id) => ID = id;

        public string ID { get; }
        public bool IsActive { get; private set; }

        public void Activate()
        {
            if (IsActive) return;
            OnActivate();
            IsActive = true;
        }

        public void Deactivate()
        {
            if (!IsActive) return;
            OnDeactivate();
            IsActive = false;
        }

        public void Dispose() => Deactivate();

        protected abstract void OnActivate();
        protected abstract void OnDeactivate();
    }
}