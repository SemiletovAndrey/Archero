using System;
using Contexts.Scripts.Utilities.Reactive;
using Game.GameCore.Features.VFX;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.EntityCore.Features.Spawn
{
    [RequireComponent(typeof(Animator))]
    public class SpawnProcessView : EntityView
    {
        private readonly int _spawnProcessKey = Animator.StringToHash("InSpawnProcess");

        [SerializeField] private Animator _animator;
        [SerializeField] private VFXType _vfxType;

        private IVFXSystem _vfxSystem;

        private ReactiveVariable<bool> _inSpawnProcess;
        private Transform _entityTransform;

        private IDisposable _inSpawnProcessDisposable;

        [Inject]
        private void Construct(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        protected override void OnEntityStartWork(Entity entity)
        {
            _inSpawnProcess = entity.Get<InSpawnProcess>();
            _entityTransform = entity.Get<BodyTransform>().Transform;

            _inSpawnProcessDisposable = _inSpawnProcess.Subscribe(OnSpawnProcessChanged);
            UpdateSpawnProcessKey(_inSpawnProcess.Value);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _inSpawnProcessDisposable.Dispose();
        }

        private void OnSpawnProcessChanged(bool arg1, bool newValue)
        {
            UpdateSpawnProcessKey(newValue);
        }

        private void UpdateSpawnProcessKey(bool value)
        {
            _animator.SetBool(_spawnProcessKey, value);

            if (value)
                _vfxSystem.CreateVFX<VFXView>(_vfxType, null, _entityTransform.position);
        }
    }
}