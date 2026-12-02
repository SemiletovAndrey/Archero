using Cysharp.Threading.Tasks;
using Game.Persistence.Features.VFX.Abstract;
using RivalDom.Scripts.Game.Persistence.Features.VFX.Abstract;

namespace Game.GameCore.Features.VFX
{
    public class VFXQueueWithData<TData> : VFXQueueData, IVFXQueueWithData 
        where TData : BaseVFXData
    {
        public TData Data { get; set; }

        public async UniTask ExecuteAsync(IVFXSystem vfxSystem)
        {
            await vfxSystem.PlayVFXWithData<BaseVFXView, TData>(VFXType, Parent, Duration, Data);
        }
    }
}