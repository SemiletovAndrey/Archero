using UnityEngine;

namespace Game.GameCore.Features.VFX
{
    /// <summary>
    /// Базовый класс любого VFX. Все методы виртуальные с пустой реализацией по умолчанию,
    /// поэтому наследник переопределяет только то, что ему нужно (через override!).
    /// </summary>
    public abstract class BaseVFXView : MonoBehaviour
    {
        private Vector3 _baseScale;
        private bool _baseScaleCaptured;

        /// <summary>Тип VFX. Выставляется системой при создании, ключ для пула.</summary>
        public VFXType VFXType { get; set; }

        /// <summary>Запустить эффект.</summary>
        public virtual void Play() { }

        /// <summary>Приостановить эмиссию.</summary>
        public virtual void Pause() { }

        public virtual void SetColor(Color color) { }

        /// <summary>Длительность эффекта в секундах. 0 = неизвестна (например, looping).</summary>
        public virtual float GetDuration() => 0f;

        /// <summary>Множитель к исходному масштабу префаба. Исходный масштаб восстанавливается в ResetState().</summary>
        public virtual void SetScale(float scale)
        {
            if (!_baseScaleCaptured)
            {
                _baseScale = transform.localScale;
                _baseScaleCaptured = true;
            }

            transform.localScale = _baseScale * scale;
        }

        /// <summary>
        /// Вернуть эффект в исходное состояние перед возвратом в пул (масштаб, цвет, частицы).
        /// В наследниках обязательно вызывать base.ResetState().
        /// (Раньше назывался Reset(): это имя зарезервировано Unity для редактора.)
        /// </summary>
        public virtual void ResetState()
        {
            if (_baseScaleCaptured)
                transform.localScale = _baseScale;
        }
    }
}
