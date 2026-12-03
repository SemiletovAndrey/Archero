namespace Game.GameCore.Features.VFX
{
    public interface IVFXService
    {
        public void Init();
        
        public VFXConfigContainer GetConfig();
    }
}
