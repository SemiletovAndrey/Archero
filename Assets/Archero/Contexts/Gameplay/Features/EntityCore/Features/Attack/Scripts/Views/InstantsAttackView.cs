using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.MovementFeature;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.Attack
{
    [RequireComponent(typeof(Animator))]
    public class InstantsAttackView : EntityView
    {
        private readonly int IsMovingKey = Animator.StringToHash("IsAttack");

        [SerializeField] private Animator _animator;

        private IReadOnlyVariable<bool> _inAttackProcess;

        private IDisposable _isAttackChangedDisposable;

        protected override void OnEntityStartWork(Entity entity)
        {
            _inAttackProcess = entity.Get<InAttackProcess>();

            _isAttackChangedDisposable = _inAttackProcess.Subscribe(OnIsAttackChanged);

            UpdateIsAttack(_inAttackProcess.Value);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _isAttackChangedDisposable.Dispose();
        }

        private void OnIsAttackChanged(bool arg1, bool isMoving)
        {
            UpdateIsAttack(isMoving);
        }

        private void UpdateIsAttack(bool value)
        {
            _animator.SetBool(IsMovingKey, value);
        }
    }
}