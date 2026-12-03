using System;
using Contexts.Scripts.Utilities.Reactive;
using Game.GameCore.Features.VFX;
using Gameplay.Features.AI;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.EntityCore.Features.Attack
{
    public class CurrentTargetView : EntityView
    {
        [SerializeField] private VFXType _vfxType;

        private IVFXSystem _vfxSystem;
        private VFXView _backLightVfxView;

        private ReactiveVariable<Entity> _currentTarget;
        private Transform _currentTargetTransform;
        private IDisposable _currentTargetChangedDisposable;

        private bool _isCleanedUp;

        [Inject]
        private void Construct(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        protected override async void OnEntityStartWork(Entity entity)
        {
            _isCleanedUp = false;
            _currentTarget = entity.Get<CurrentTarget>();

            VFXView createdView = await _vfxSystem.CreateVFX<VFXView>(_vfxType, null);

            if (_isCleanedUp || this == null)
            {
                if (createdView != null)
                    createdView.gameObject.SetActive(false);
                return;
            }

            _backLightVfxView = createdView;

            if (_backLightVfxView == null)
            {
                Debug.LogWarning($"[{nameof(CurrentTargetView)}] CreateVFX returned null for {_vfxType}", this);
                return;
            }

            _backLightVfxView.gameObject.SetActive(false);

            _currentTargetChangedDisposable = _currentTarget.Subscribe(OnCurrentTargetChanged);
            UpdateBacklightFor(_currentTarget.Value);
        }

        public override void Cleanup(Entity entity)
        {
            _isCleanedUp = true;
            base.Cleanup(entity);

            _currentTargetChangedDisposable?.Dispose();
            _currentTargetChangedDisposable = null;
            _currentTargetTransform = null;

            if (_backLightVfxView != null)
            {
                _backLightVfxView.gameObject.SetActive(false);
            }
        }

        private void LateUpdate()
        {
            if (_currentTargetTransform == null || _backLightVfxView == null)
                return;

            _backLightVfxView.transform.position = _currentTargetTransform.position;
        }

        private void OnCurrentTargetChanged(Entity oldEntity, Entity newEntity)
        {
            UpdateBacklightFor(newEntity);
        }

        private void UpdateBacklightFor(Entity newTarget)
        {
            if (_backLightVfxView == null)
                return;

            if (newTarget == null)
            {
                _backLightVfxView.gameObject.SetActive(false);
                _currentTargetTransform = null;
                return;
            }

            BodyTransform bodyTransform = newTarget.Get<BodyTransform>();
            if (bodyTransform == null || bodyTransform.Transform == null)
            {
                _backLightVfxView.gameObject.SetActive(false);
                _currentTargetTransform = null;
                return;
            }

            _currentTargetTransform = bodyTransform.Transform;
            _backLightVfxView.gameObject.SetActive(true);
        }
    }
}