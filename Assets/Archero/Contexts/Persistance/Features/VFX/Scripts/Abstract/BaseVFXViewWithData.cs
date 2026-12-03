namespace Game.GameCore.Features.VFX
{
    public abstract class BaseVFXViewWithData<TData> : BaseVFXView where TData : BaseVFXData
    {
        public abstract void PlayWithData(TData data);

        public override void Play() { }
    }
}
