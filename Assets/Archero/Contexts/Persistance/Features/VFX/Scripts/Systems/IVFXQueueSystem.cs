using Cysharp.Threading.Tasks;
using Game.Persistence.Features.VFX.Abstract;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public interface IVFXQueueSystem
    {
        public void Init();
        public void ClearQueue(int compressedPlayerId);
        public void StopCurrentVFX(int compressedPlayerId);
        public bool IsQueueEmpty(int compressedPlayerId);
        public int GetQueueCount(int compressedPlayerId);
    }
}