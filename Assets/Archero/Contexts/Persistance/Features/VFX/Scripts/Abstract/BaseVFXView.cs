using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public abstract class BaseVFXView : MonoBehaviour
    {
        public abstract VFXType VFXType { get; set; }

        public abstract void PlayVFX();

        public abstract void SetColor(Color color);

        public abstract void Pause();

        public abstract void Reset();
        public abstract float GetDuration();
    }
}