using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Domain.AddressableLoading;
using Template.Features.ClassFactory;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.GameCore.Features.VFX
{
    public class VFXSystem : IVFXSystem, IDisposable
    {
        private Dictionary<VFXType, AddressableLoadResult> _vFXHandles = new();
        private Dictionary<VFXType, Queue<BaseVFXView>> _vfxPool = new();
        private Dictionary<VFXType, CancellationTokenSource> _activeVFXTokens;
        
        private readonly HashSet<VFXType> _perParentScope = new()
        {
            
        };
        
        private readonly Dictionary<int, CancellationTokenSource> _perParentTokens = new();

        private static int ParentKey(Transform parent) => parent ? parent.GetInstanceID() : 0;

        private IVFXService _vFXService;
        private IClassFactory _classFactory;

        public VFXSystem(IVFXService vfxService, IClassFactory classFactory)
        {
            _vFXService = vfxService;
            _classFactory = classFactory;
        }

        public UniTask InitAsync()
        {
            InitContainer();
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            UnloadAllVFX();
        }

        public void UnloadAllVFXDispose()
        {
            UnloadAllVFX();
        }

        public void InitContainer()
        {
            _vFXHandles = new Dictionary<VFXType, AddressableLoadResult>();
            _vfxPool = new Dictionary<VFXType, Queue<BaseVFXView>>();

            _activeVFXTokens = new Dictionary<VFXType, CancellationTokenSource>();
            _perParentTokens.Clear();
        }

        public async UniTask<T> CreateVFX<T>(VFXType vfxType, Transform parent) where T : BaseVFXView
        {
            if (_vfxPool.TryGetValue(vfxType, out var pool) && pool.Count > 0)
            {
                var pooledVFX = pool.Dequeue();
                pooledVFX.gameObject.SetActive(true);
                pooledVFX.transform.SetParent(parent, false);
                pooledVFX.Reset();
                return pooledVFX as T;
            }

            if (_vFXHandles.TryGetValue(vfxType, out var vfxHandle))
            {
                return InstantiateVFX(vfxHandle.Prefab, parent, vfxType) as T;
            }

            var vfxView = await LoadVFX(vfxType, parent);
            return vfxView as T;
        }

        public async UniTask<T> CreateVFX<T>(VFXType vfxType, Transform parent, Vector3 positionVFX)
            where T : BaseVFXView
        {
            if (_vFXHandles.TryGetValue(vfxType, out var vfxHandle))
            {
                return InstantiateVFX(vfxHandle.Prefab, parent, positionVFX, vfxType) as T;
            }

            var vfxView = await LoadVFX(vfxType, parent, positionVFX);
            return vfxView as T;
        }
        
        private void BeginToken(VFXType type, Transform parent, CancellationTokenSource cts)
        {
            if (_perParentScope.Contains(type))
            {
                int key = ParentKey(parent);
                if (_perParentTokens.TryGetValue(key, out var old)) old.Cancel();
                _perParentTokens[key] = cts;
            }
            else
            {
                if (_activeVFXTokens.TryGetValue(type, out var old)) old.Cancel();
                _activeVFXTokens[type] = cts;
            }
        }

        private void EndToken(VFXType type, Transform parent, CancellationTokenSource cts)
        {
            if (_perParentScope.Contains(type))
            {
                int key = ParentKey(parent);
                if (_perParentTokens.TryGetValue(key, out var cur) && ReferenceEquals(cur, cts))
                    _perParentTokens.Remove(key);
                else
                    cts.Dispose();
            }
            else
            {
                if (_activeVFXTokens.TryGetValue(type, out var cur) && ReferenceEquals(cur, cts))
                    _activeVFXTokens.Remove(type);
                else
                    cts.Dispose();
            }
        }

        public async UniTask PlayVFXWithoutPool(VFXType type, Transform parent, CancellationToken cancellationToken,float duration = 0f)
        {
            BaseVFXView vfxView = await LoadAndInstantiateVFX(type, parent);
            if (vfxView == null)
            {
                return;
            }
    
            vfxView.PlayVFX();

            if (duration <= 0)
                duration = vfxView.GetDuration();
            
            await UniTask.Delay(TimeSpan.FromSeconds(duration));
        }
        
        public async UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, float duration)
        {
            var cts = new CancellationTokenSource();
            BeginToken(type, parent, cts);

            var vfxView = await CreateVFX<VFXView>(type, parent);
            if (vfxView == null)
            {
                return;
            }
            vfxView.PlayVFX();

            try
            {
                if (duration <= 0)
                {
                    duration = vfxView.GetDuration();
                }

                await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cts.Token);
                PauseAndDestroyVFX(vfxView);
            }
            catch (OperationCanceledException)
            {
                PauseAndDestroyVFX(vfxView);
            }
            finally
            {
                EndToken(type, parent, cts);
            }
        }

        public async UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, Color color, float duration = 0)
        {
            var cts = new CancellationTokenSource();
            BeginToken(type, parent, cts);

            var vfxView = await CreateVFX<VFXView>(type, parent);
            vfxView.SetColor(color);
            vfxView.PlayVFX();

            try
            {
                if (duration <= 0)
                {
                    duration = vfxView.GetDuration();
                }

                await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cts.Token);
                PauseAndDestroyVFX(vfxView);
            }
            catch (OperationCanceledException)
            {
                PauseAndDestroyVFX(vfxView);
            }
            finally
            {
                EndToken(type, parent, cts);
            }
        }

        public async UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, Vector3 position, float duration)
        {
            var cts = new CancellationTokenSource();
            BeginToken(type, parent, cts);

            BaseVFXView vfxView = await CreateVFX<BaseVFXView>(type, parent, position);
            vfxView.PlayVFX();

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cts.Token);
                PauseAndDestroyVFX(vfxView);
            }
            catch (OperationCanceledException)
            {
                PauseAndDestroyVFX(vfxView);
            }
            finally
            {
                EndToken(type, parent, cts);
            }
        }

        public async UniTask PlayVFXWithAutoRecycle(VFXType type, Transform parent, float duration, float scale)
        {
            var cts = new CancellationTokenSource();
            BeginToken(type, parent, cts);

            var vfxView = await CreateVFX<VFXView>(type, parent);
            vfxView.SetScale(scale);
            vfxView.PlayVFX();

            try
            {
                if (duration <= 0)
                {
                    duration = vfxView.GetDuration();
                }

                await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cts.Token);
                PauseAndDestroyVFX(vfxView);
            }
            catch (OperationCanceledException)
            {
                PauseAndDestroyVFX(vfxView);
            }
            finally
            {
                EndToken(type, parent, cts);
            }
        }

        public async UniTask<BaseVFXView> PlayVFXWithData<TBaseVFX, TData>(VFXType type, Transform parent,
            float duration, TData data)
            where TBaseVFX : BaseVFXView
            where TData : BaseVFXData
        {
            var cts = new CancellationTokenSource();
            BeginToken(type, parent, cts);

            BaseVFXViewWithData<TData> vfxView = await CreateVFX<BaseVFXViewWithData<TData>>(type, parent);
            vfxView.PlayVFXWithData(data);

            try
            {
                await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: cts.Token);
                PauseAndDestroyVFX(vfxView);
            }
            catch (OperationCanceledException)
            {
                PauseAndDestroyVFX(vfxView);
            }
            finally
            {
                EndToken(type, parent, cts);
            }

            return vfxView;
        }
        
        public void PauseAndDestroyVFX(BaseVFXView vfxView)
        {
            if (vfxView == null)
            {
                return;
            }

            vfxView.Pause();
            vfxView.Reset();
            vfxView.gameObject.SetActive(false);

            VFXType type = vfxView.VFXType;

            if (!_vfxPool.ContainsKey(type))
                _vfxPool[type] = new Queue<BaseVFXView>();

            _vfxPool[type].Enqueue(vfxView);
        }

        private BaseVFXView InstantiateVFX(GameObject prefab, Transform parent, VFXType type)
        {
            if (_classFactory == null || parent == null)
            {
                return null;
            }

            BaseVFXView VFXObject = _classFactory.CreateMonoBehaviour<BaseVFXView>(prefab, parent);
            if (VFXObject == null)
            {
                return null;
            }
            VFXObject.VFXType = type;
            return VFXObject;
        }

        private BaseVFXView InstantiateVFX(GameObject prefab, Transform parent, Vector3 positionVFX, VFXType vfxType)
        {
            GameObject spawnObject = GameObject.Instantiate(prefab, positionVFX, Quaternion.identity);
            BaseVFXView VFXObject = spawnObject.GetComponent<BaseVFXView>();
            VFXObject.transform.SetParent(parent, false);
            VFXObject.VFXType = vfxType;

            return VFXObject;
        }
        
        private async UniTask<BaseVFXView> LoadVFX(VFXType type, Transform parent)
        {
            GameObject prefab = await LoadAddressable(type);
            return InstantiateVFX(prefab, parent, type);
        }

        private async UniTask<BaseVFXView> LoadVFX(VFXType type, Transform parent, Vector3 positionVFX)
        {
            GameObject prefab = await LoadAddressable(type);
            return InstantiateVFX(prefab, parent, positionVFX, type);
        }

        private async UniTask<GameObject> LoadAddressable(VFXType type)
        {
            AddressableLoadResult result = await AddressableObjectLoader.LoadAsset(_vFXService.GetConfig()[type]);
            _vFXHandles[type] = result;
            return result.Prefab;
        }

        private void UnloadAllVFX()
        {
            foreach (var pool in _vfxPool.Values)
            {
                while (pool.Count > 0)
                {
                    var _ = pool.Dequeue();
                }
            }

            _vfxPool.Clear();
            
            foreach (var handle in _vFXHandles)
            {
                Addressables.Release(handle.Value.Handle);
            }

            _vFXHandles.Clear();
            
            foreach (var kv in _activeVFXTokens) kv.Value.Cancel();
            _activeVFXTokens.Clear();

            foreach (var kv in _perParentTokens) kv.Value.Cancel();
            _perParentTokens.Clear();
        }
        
        private async UniTask<BaseVFXView> LoadAndInstantiateVFX(VFXType type, Transform parent)
        {
            GameObject prefab;

            if (_vFXHandles.TryGetValue(type, out var handle))
                prefab = handle.Prefab;
            else
            {
                prefab = await LoadAddressable(type);
            }

            var go = GameObject.Instantiate(prefab, parent);
            var vfx = go.GetComponent<BaseVFXView>();

            if (vfx == null)
            {
                return null;
            }
            vfx.VFXType = type;
            return vfx;
        }
    }
}