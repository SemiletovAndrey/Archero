using Cysharp.Threading.Tasks;

namespace Template.Features.DataStorage
{
    public interface IDataProvider
    {
        public UniTask<bool> TryLoadAsync();
        public UniTask SaveAsync();
        public UniTask ResetAsync();
        public UniTask<bool> ExistsAsync();
        
    }

    public interface IDataProvider<TData> : IDataProvider where TData : ISaveData
    {
        public TData Data { get; }
        
        public void RegisterWriter(IDataWriter<TData> writer);
        public void RegisterReader(IDataReader<TData> reader);
        public void UnRegisterWriter(IDataWriter<TData> writer);
        public void UnRegisterReader(IDataReader<TData> reader);
    }
}