using System.Collections.Generic;
using Template.Features.ClassFactory;
using UnityEngine;
using Zenject;

namespace Template.Features.UIExtensions
{
    public class SpawnableElementsListView<TElement> : ElementsListView<TElement> where TElement : MonoBehaviour, IView
    {
        [SerializeField] private TElement _prefab;

        private IClassFactory _classFactory;

        [Inject]
        private void Construct(IClassFactory classFactory) => _classFactory = classFactory;

        public TElement Create() => Create(_prefab);

        public TElement Create(TElement prefab)
        {
            TElement element = Acquire(prefab);
            Add(element);
            return element;
        }

        public void Release(TElement element)
        {
            if (element == null)
                return;

            Remove(element);
            Recycle(element);
        }

        public void Clear()
        {
            for (int i = Elements.Count - 1; i >= 0; i--)
                Release(Elements[i]);
        }

        protected virtual TElement Spawn(TElement prefab) =>
            _classFactory.CreateMonoBehaviour(prefab, Parent);

        protected virtual TElement Acquire(TElement prefab) => Spawn(prefab);

        protected virtual void Recycle(TElement element) => Destroy(element.gameObject);
    }
}