using System.Collections.Generic;
using UnityEngine;

namespace Template.Features.UIExtensions
{
    public class PooledSpawnableElementsListView<TElement> : SpawnableElementsListView<TElement>
        where TElement : MonoBehaviour, IView
    {
        private readonly Dictionary<TElement, TElement> _prefabOf = new();
        private readonly Dictionary<TElement, Stack<TElement>> _free = new();

        protected override TElement Acquire(TElement prefab)
        {
            if (!_free.TryGetValue(prefab, out Stack<TElement> pool))
                _free[prefab] = pool = new Stack<TElement>();

            while (pool.Count > 0)
            {
                TElement pooled = pool.Pop();
                if (pooled == null)
                    continue;

                pooled.gameObject.SetActive(true);
                pooled.transform.SetAsLastSibling();
                return pooled;
            }

            TElement created = Spawn(prefab);
            _prefabOf[created] = prefab;
            return created;
        }

        protected override void Recycle(TElement element)
        {
            if (!_prefabOf.TryGetValue(element, out TElement prefab))
            {
                base.Recycle(element);
                return;
            }

            OnReleased(element);
            element.gameObject.SetActive(false);
            _free[prefab].Push(element);
        }
        
        protected virtual void OnReleased(TElement element) { }
    }
}