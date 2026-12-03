using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    public interface IVFXSystem
    {
        public UniTask InitAsync();

        public UniTask PreloadAsync(VFXType type);

        /// <summary>
        /// Достать VFX (из пула или создать новый). Эффект НЕ запускается и сам не возвращается в пул:
        /// после использования вызовите Release. Вернёт null (и напишет причину в консоль), если
        /// не удалось загрузить префаб или тип T не совпал с компонентом на префабе.
        /// position, если задан, это мировая позиция.
        /// </summary>
        public UniTask<T> Spawn<T>(VFXType type, Transform parent = null, Vector3? position = null) where T : BaseVFXView;

        /// <summary>Вернуть VFX в пул. Безопасно вызывать для уже уничтоженного объекта и null.</summary>
        public void Release(BaseVFXView view);

        /// <summary>Spawn + Play + ожидание длительности + Release. Awaitable, можно не ждать (fire and forget).</summary>
        public UniTask Play(VFXType type, Transform parent = null, VFXPlayOptions options = default, CancellationToken ct = default);

        /// <summary>То же, что Play, но для вью с данными (BaseVFXViewWithData&lt;TData&gt;).</summary>
        public UniTask PlayWithData<TData>(VFXType type, Transform parent, TData data, float duration = 0f, CancellationToken ct = default)
            where TData : BaseVFXData;

        /// <summary>Отменить все активные Play, уничтожить пул и выгрузить Addressables.</summary>
        public void UnloadAll();
    }
}
