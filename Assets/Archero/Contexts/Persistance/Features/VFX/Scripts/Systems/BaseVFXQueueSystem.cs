using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public abstract class BaseVFXQueueSystem : IVFXQueueSystem, IDisposable
    {
        protected readonly IVFXSystem _vfxSystem;
        
        protected const float DefaultVfxDuration = 3.0f;

        public BaseVFXQueueSystem(IVFXSystem vfxSystem)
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
                BaseVFXView vfxView;
                if (position.HasValue)
                {
                    vfxView = await _vfxSystem.CreateVFX<BaseVFXView>(vfxType, parent, position.Value);
                }
                else
                {
                    vfxView = await _vfxSystem.CreateVFX<BaseVFXView>(vfxType, parent);
                }

                float duration = vfxView.GetDuration();
                _vfxSystem.PauseAndDestroyVFX(vfxView);
                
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