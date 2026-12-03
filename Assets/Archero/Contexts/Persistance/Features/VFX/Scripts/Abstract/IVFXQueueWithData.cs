using Cysharp.Threading.Tasks;
using Game.GameCore.Features.VFX;

namespace RivalDom.Scripts.Game.Persistence.Features.VFX.Abstract
{
    public interface IVFXQueueWithData
    {
        public UniTask ExecuteAsync(IVFXSystem vfxSystem);
    }
}
