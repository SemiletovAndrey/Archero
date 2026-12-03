using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public abstract class BaseVFXQueueSystem : IVFXQueueSystem, IDisposable
    {
        protected readonly IVFXSystem _vfxSystem;

        protected const float DefaultVfxDuration = VFXConstants.DefaultDuration;

        protected BaseVFXQueueSystem(IVFXSystem vfxSystem)
        {
            _vfxSystem = vfxSystem;
        }

        public void Init()
        {
        }

        public abstract void ClearQueue(int compressedPlayerId);
        public abstract void StopCurrentVFX(int compressedPlayerId);
        public abstract bool IsQueueEmpty(int compressedPlayerId);
        public abstract int GetQueueCount(int compressedPlayerId);
        public abstract void Dispose();

        protected async UniTask<float> GetVFXDuration(VFXType vfxType, Transform parent, Vector3? position = null)
        {
            try
            {
                BaseVFXView vfxView = await _vfxSystem.Spawn<BaseVFXView>(vfxType, parent, position);
                if (vfxView == null)
                    return DefaultVfxDuration;

                float duration = vfxView.GetDuration();
                _vfxSystem.Release(vfxView);

                return duration > 0 ? duration : DefaultVfxDuration;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to get VFX duration for {vfxType}: {ex.Message}. Using default duration.");
                return DefaultVfxDuration;
            }
        }
    }
}
