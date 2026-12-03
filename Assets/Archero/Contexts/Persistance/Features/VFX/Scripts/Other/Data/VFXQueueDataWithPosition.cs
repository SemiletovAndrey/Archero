using UnityEngine;
using Game.Persistence.Features.VFX.Abstract;

namespace Game.GameCore.Features.VFX
{
    public class VFXQueueDataWithPosition: VFXQueueData
    {
        public Vector3 Position { get; set; }
    }
}
