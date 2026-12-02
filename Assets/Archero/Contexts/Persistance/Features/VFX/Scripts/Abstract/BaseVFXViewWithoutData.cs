using UnityEngine;

namespace Game.GameCore.Features.VFX.Abstract
{
    public class BaseVFXViewWithoutData : BaseVFXView
    {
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

        public void SetScale(float scale)
        {
            transform.localScale = Vector3.one * scale;
        }
    }
}