using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public class BaseVFXViewWithData<TData> : BaseVFXView where TData : BaseVFXData
    {
        public virtual void PlayVFXWithData(TData data)
        {
            
        }

        public override VFXType VFXType { get; set; }

        public override void PlayVFX()
        {
            
        }

        public override void SetColor(Color color)
        {
            
        }

        public override void Pause()
        {
            
        }

        public override void Reset()
        {
            
        }

        public override float GetDuration()
        {
            return 0f;
        }
    }
}