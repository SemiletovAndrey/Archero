using Game.GameCore.Features.VFX;
using UnityEngine;

namespace Game.Persistence.Features.VFX.Abstract
{
    public abstract class VFXQueueData
    {
        public VFXType VFXType { get; set; }
        public Transform Parent { get; set; }
        public float Duration { get; set; }
    }
}
