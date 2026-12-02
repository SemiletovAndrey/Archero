using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public interface IVFXSystem
    {
        public UniTask InitAsync();
        public UniTask<T> CreateVFX<T>(VFXType vfxType, Transform parent) where T : BaseVFXView;
        public UniTask<T> CreateVFX<T>(VFXType vfxType,Transform parent, Vector3 position) where T : BaseVFXView;
        public void PauseAndDestroyVFX(BaseVFXView vfxView);
        public UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, float duration = 0f);
        public UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, Color color, float duration = 0f);
        public UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, Vector3 position, float duration);
        public void UnloadAllVFXDispose();

        public UniTask<BaseVFXView> PlayVFXWithData<TBaseVFX, TData>(VFXType type, Transform parent,float duration, TData data)
            where TBaseVFX : BaseVFXView
            where TData : BaseVFXData;

        public UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, float duration, float scale);
        public UniTask PlayVFXWithoutPool(VFXType type, Transform parent, CancellationToken cancellationToken, float duration = 0f);
    }
}