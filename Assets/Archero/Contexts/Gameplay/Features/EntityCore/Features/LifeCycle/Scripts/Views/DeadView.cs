using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.LifeCycle;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LifeCycle
{
    [RequireComponent(typeof(Animator))]
    public class DeadView : EntityView
    {
        private readonly int IsDeadKey = Animator.StringToHash("IsDead");

        [SerializeField] private Animator _animator;

        private IReadOnlyVariable<bool> _isDead;

        private IDisposable _isDeadChangedDisposable;

        protected override void OnEntityStartWork(Entity entity)
        {
            _isDead = entity.Get<IsDead>();

            _isDeadChangedDisposable = _isDead.Subscribe(OnIsDeadChanged);

            UpdateIsDead(_isDead.Value);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _isDeadChangedDisposable.Dispose();
        }

        private void OnIsDeadChanged(bool arg1, bool isMoving)
        {
            UpdateIsDead(isMoving);
        }

        private void UpdateIsDead(bool value)
        {
            _animator.SetBool(IsDeadKey, value);
        }
    }
}