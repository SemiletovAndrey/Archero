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
        private readonly IVFXService _vFXService;
        private readonly IClassFactory _classFactory;

        private readonly Dictionary<VFXType, AddressableLoadResult> _loaded = new();

        private readonly Dictionary<VFXType, UniTaskCompletionSource<GameObject>> _loading = new();
        private readonly Dictionary<VFXType, Queue<BaseVFXView>> _pool = new();

        private CancellationTokenSource _lifetimeCts = new();
        private Transform _poolRoot;
        private bool _unloaded;
        private int _generation;

        public VFXSystem(IVFXService vfxService, IClassFactory classFactory)
        {
            _vFXService = vfxService;
            _classFactory = classFactory;
        }

        #region Lifecycle

        public async UniTask InitAsync()
        {
            EnsureAlive();

            VFXConfigContainer config = _vFXService.GetConfig();
            if (config == null)
            {
                Debug.LogWarning("[VFX] Config_VFX_Container не загружен, WarmUp пропущен.");
                return;
            }

            var warmUp = new List<UniTask>();
            foreach (VFXConfig vfxConfig in config.VFXConfigs)
            {
                if (vfxConfig.WarmUp)
                    warmUp.Add(PreloadAsync(vfxConfig.VFXType));
            }

            if (warmUp.Count > 0)
                await UniTask.WhenAll(warmUp);
        }

        public void Dispose()
        {
            UnloadAll();
        }

        public void UnloadAll()
        {
            _unloaded = true;
            _generation++;
            _lifetimeCts.Cancel();

            foreach (Queue<BaseVFXView> queue in _pool.Values)
            {
                foreach (BaseVFXView view in queue)
                {
                    if (view != null)
                        UnityEngine.Object.Destroy(view.gameObject);
                }
            }

            _pool.Clear();

            if (_poolRoot != null)
                UnityEngine.Object.Destroy(_poolRoot.gameObject);
            _poolRoot = null;

            foreach (AddressableLoadResult result in _loaded.Values)
                Addressables.Release(result.Handle);

            _loaded.Clear();
            _loading.Clear();
        }

        // После UnloadAll система продолжает работать: первый же Spawn/Play запускает её заново.
        private void EnsureAlive()
        {
            if (!_unloaded)
                return;

            _lifetimeCts = new CancellationTokenSource();
            _unloaded = false;
        }

        #endregion

        #region Spawn / Release

        public UniTask<T> Spawn<T>(VFXType type, Transform parent = null, Vector3? position = null)
            where T : BaseVFXView
        {
            EnsureAlive();
            return SpawnInternal<T>(type, parent, position, true);
        }

        public void Release(BaseVFXView view)
        {
            if (view == null)
                return;

            if (_unloaded)
            {
                UnityEngine.Object.Destroy(view.gameObject);
                return;
            }

            // Защита от двойного Release: уже лежащий в пуле объект выключен
            if (!view.gameObject.activeSelf)
                return;

            view.ResetState();
            view.gameObject.SetActive(false);
            // Уводим из-под родителя: если родитель уничтожится, VFX в пуле не пропадёт
            view.transform.SetParent(GetPoolRoot(), false);
            GetQueue(view.VFXType).Enqueue(view);
        }

        private async UniTask<T> SpawnInternal<T>(VFXType type, Transform parent, Vector3? position, bool usePool)
            where T : BaseVFXView
        {
            BaseVFXView view = usePool ? TakeFromPool(type) : null;
            bool fromPool = view != null;

            if (!fromPool)
            {
                int generation = _generation;
                GameObject prefab = await GetPrefabAsync(type);

                if (prefab == null || generation != _generation)
                    return null;

                view = CreateNew(prefab, parent, type);
                if (view == null)
                    return null;
            }

            var typed = view as T;
            if (typed == null)
            {
                Debug.LogError(
                    $"[VFX] На префабе {type} компонент {view.GetType().Name}, а запрошен {typeof(T).Name}. " +
                    "Укажите правильный тип в Spawn<T>/PlayWithData.");

                if (fromPool)
                    GetQueue(type).Enqueue(view);
                else
                    UnityEngine.Object.Destroy(view.gameObject);

                return null;
            }

            Transform viewTransform = view.transform;

            if (fromPool)
                viewTransform.SetParent(parent, false);

            if (position.HasValue)
                viewTransform.position = position.Value;

            view.gameObject.SetActive(true);
            return typed;
        }

        private BaseVFXView CreateNew(GameObject prefab, Transform parent, VFXType type)
        {
            // Фабрика не обязана уметь работать с parent == null, поэтому создаём под корнем пула и отвязываем.
            Transform spawnParent = parent != null ? parent : GetPoolRoot();

            BaseVFXView view = _classFactory.CreateMonoBehaviour<BaseVFXView>(prefab, spawnParent);
            if (view == null)
            {
                Debug.LogError($"[VFX] На префабе {prefab.name} ({type}) нет компонента, наследующего BaseVFXView.");
                return null;
            }

            if (parent == null)
                view.transform.SetParent(null, false);

            view.VFXType = type;
            return view;
        }

        private BaseVFXView TakeFromPool(VFXType type)
        {
            if (!_pool.TryGetValue(type, out Queue<BaseVFXView> queue))
                return null;

            while (queue.Count > 0)
            {
                BaseVFXView view = queue.Dequeue();
                if (view != null) // уничтоженные (смена сцены и т.п.) пропускаем
                    return view;
            }

            return null;
        }

        private Queue<BaseVFXView> GetQueue(VFXType type)
        {
            if (!_pool.TryGetValue(type, out Queue<BaseVFXView> queue))
            {
                queue = new Queue<BaseVFXView>();
                _pool[type] = queue;
            }

            return queue;
        }

        private Transform GetPoolRoot()
        {
            if (_poolRoot == null)
                _poolRoot = new GameObject("[VFX Pool]").transform;

            return _poolRoot;
        }

        #endregion

        #region Play

        public async UniTask Play(VFXType type, Transform parent = null, VFXPlayOptions options = default,
            CancellationToken ct = default)
        {
            EnsureAlive();
            CancellationToken life = _lifetimeCts.Token;

            BaseVFXView view = await SpawnInternal<BaseVFXView>(type, parent, options.Position, !options.NoPool);
            if (view == null)
                return;

            if (options.Color.HasValue)
                view.SetColor(options.Color.Value);

            if (options.Scale.HasValue)
                view.SetScale(options.Scale.Value);

            view.Play();

            await WaitAndRelease(view, options.Duration, ct, life, options.NoPool);
        }

        public async UniTask PlayWithData<TData>(VFXType type, Transform parent, TData data, float duration = 0f,
            CancellationToken ct = default) where TData : BaseVFXData
        {
            EnsureAlive();
            CancellationToken life = _lifetimeCts.Token;

            var view = await SpawnInternal<BaseVFXViewWithData<TData>>(type, parent, null, true);
            if (view == null)
                return;

            view.PlayWithData(data);

            await WaitAndRelease(view, duration, ct, life, false);
        }

        private async UniTask WaitAndRelease(BaseVFXView view, float duration, CancellationToken ct,
            CancellationToken life, bool destroyInsteadOfPool)
        {
            if (duration <= 0f)
                duration = view.GetDuration();

            if (duration <= 0f)
                duration = VFXConstants.DefaultDuration;

            TimeSpan delay = TimeSpan.FromSeconds(duration);

            // SuppressCancellationThrow: отмена не бросает исключение, а просто завершает ожидание
            if (ct.CanBeCanceled)
            {
                using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(ct, life);
                await UniTask.Delay(delay, cancellationToken: linked.Token).SuppressCancellationThrow();
            }
            else
            {
                await UniTask.Delay(delay, cancellationToken: life).SuppressCancellationThrow();
            }

            // Родитель мог уничтожиться вместе с VFX
            if (view == null)
                return;

            if (destroyInsteadOfPool || life.IsCancellationRequested)
                UnityEngine.Object.Destroy(view.gameObject);
            else
                Release(view);
        }

        #endregion

        #region Addressables

        public async UniTask PreloadAsync(VFXType type)
        {
            EnsureAlive();
            await GetPrefabAsync(type);
        }

        private async UniTask<GameObject> GetPrefabAsync(VFXType type)
        {
            if (_loaded.TryGetValue(type, out AddressableLoadResult loaded))
                return loaded.Prefab;

            if (!_loading.TryGetValue(type, out UniTaskCompletionSource<GameObject> source))
            {
                // UniTaskCompletionSource можно ждать из нескольких мест одновременно
                // (UniTask.Preserve() для ещё не завершённой задачи этого не позволяет).
                source = new UniTaskCompletionSource<GameObject>();
                _loading[type] = source;
                LoadIntoSource(type, source).Forget();
            }

            GameObject prefab = await source.Task;

            // Неудачу не кэшируем: следующий вызов попробует снова
            if (prefab == null && _loading.TryGetValue(type, out var current) && ReferenceEquals(current, source))
                _loading.Remove(type);

            return prefab;
        }

        private async UniTaskVoid LoadIntoSource(VFXType type, UniTaskCompletionSource<GameObject> source)
        {
            GameObject prefab = null;

            try
            {
                prefab = await LoadPrefabAsync(type);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            source.TrySetResult(prefab);
        }

        private async UniTask<GameObject> LoadPrefabAsync(VFXType type)
        {
            VFXConfigContainer config = _vFXService.GetConfig();
            string address = config != null ? config[type] : null;

            if (string.IsNullOrEmpty(address))
            {
                Debug.LogError($"[VFX] Для {type} нет записи с префабом в Config_VFX_Container.");
                return null;
            }

            int generation = _generation;

            try
            {
                AddressableLoadResult result = await AddressableObjectLoader.LoadAsset(address);

                if (generation != _generation)
                {
                    // Систему выгрузили, пока шла загрузка
                    Addressables.Release(result.Handle);
                    return null;
                }

                if (result.Prefab == null)
                {
                    Debug.LogError($"[VFX] Addressable '{address}' ({type}) загрузился без префаба.");
                    return null;
                }

                _loaded[type] = result;
                return result.Prefab;
            }
            catch (Exception exception)
            {
                Debug.LogError($"[VFX] Не удалось загрузить '{address}' ({type}): {exception}");
                return null;
            }
        }

        #endregion
    }
}