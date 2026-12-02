using System;
using Contexts.Scripts.Utilities.Reactive;
using Game.GameCore.Features.VFX;
using Gameplay.Features.ApplyDamage;
using Persistance.Features.EntityCore;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.EntityCore.Features.ApplyDamage
{
    public class ApplyDamageView : EntityView
    {
        [SerializeField] private VFXType _vfxType;
        [SerializeField] private Transform _effectSpwanPoint;

        private IVFXSystem _vfxSystem;

        private ReactiveEvent<float> _damageEvent;

        private IDisposable _damageEventDisposable;

        [Inject]
        private void Construct(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        protected override void OnEntityStartWork(Entity entity)
        {
            _damageEvent = entity.Get<TakeDamageEvent>();

            _damageEventDisposable = _damageEvent.Subscribe(OnDamaged);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);
            
            _damageEventDisposable.Dispose();
        }

        private void OnDamaged(float obj)
        {
            _vfxSystem.CreateVFX<VFXView>(_vfxType, _effectSpwanPoint);
        }
    }
}