using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Template.Features.DataStorage
{
    public abstract class DataProvider<TData> : IDataProvider<TData> where TData : ISaveData
    {
        private readonly ISaveLoadService _saveLoadService;
        
        private readonly List<IDataWriter<TData>> _writers = new();
        private readonly List<IDataReader<TData>> _readers = new();
        
        public TData Data { get; private set; }

        protected DataProvider(ISaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService;
        }

        public void RegisterWriter(IDataWriter<TData> writer)
        {
            if (_writers.Contains(writer))
                throw new ArgumentException(nameof(writer));
            
            _writers.Add(writer);
        }
        
        public void RegisterReader(IDataReader<TData> reader)
        {
            if (_readers.Contains(reader))
                throw new ArgumentException(nameof(reader));
            
            _readers.Add(reader);
        }
        
        public void UnRegisterWriter(IDataWriter<TData> writer)
        {
            if (_writers.Contains(writer))
                _writers.Remove(writer);
        }
        
        public void UnRegisterReader(IDataReader<TData> reader)
        {
            if (_readers.Contains(reader))
                _readers.Remove(reader);
        }

        public async UniTask<bool> TryLoadAsync()
        {
            var (success, data) = await _saveLoadService.TryLoad<TData>();
            Data = success ? data : GetOriginData();

            SendDataToReaders();
            
            return success;
        }
        
        public async UniTask<bool> ExistsAsync()
        {
            return await _saveLoadService.Exists<TData>();
        }
        
        public async UniTask SaveAsync()
        {
            UpdateDataToWriters();
            
            await _saveLoadService.Save(Data);
        }

        public async UniTask ResetAsync()
        {
            Data = GetOriginData();
            
            SendDataToReaders();
            
            await SaveAsync();
        }

        protected abstract TData GetOriginData();
        
        private void SendDataToReaders()
        {
            foreach (IDataReader<TData> reader in _readers)
            {
                reader.ReadFrom(Data);
            }
        }
        
        private void UpdateDataToWriters()
        {
            foreach (IDataWriter<TData> writer in _writers)
            {
                writer.WriteTo(Data);
            }
        }
    }
}