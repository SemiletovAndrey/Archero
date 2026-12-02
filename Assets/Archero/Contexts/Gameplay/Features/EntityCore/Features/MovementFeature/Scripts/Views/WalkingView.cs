using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.MovementFeature;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.MovementFeature
{
    [RequireComponent(typeof(Animator))]
    public class WalkingView : EntityView
    {
        private readonly int IsMovingKey = Animator.StringToHash("IsMoving");

        [SerializeField] private Animator _animator;

        private IReadOnlyVariable<bool> _isMoving;

        private IDisposable _isMovingChangedDisposable;

        protected override void OnEntityStartWork(Entity entity)
        {
            _isMoving = entity.Get<IsMoving>();

            _isMovingChangedDisposable = _isMoving.Subscribe(OnIsMovingChanged);

            UpdateIsMoving(_isMoving.Value);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _isMovingChangedDisposable.Dispose();
        }

        private void OnIsMovingChanged(bool arg1, bool isMoving)
        {
            UpdateIsMoving(isMoving);
        }

        private void UpdateIsMoving(bool value)
        {
            _animator.SetBool(IsMovingKey, value);
        }
    }
}