using System.Collections.Generic;
using UnityEngine;

namespace Persistance.Features.EntityCore
{
    public class MonoEntity : MonoBehaviour
    {
        [SerializeField] private Component[] _exposed;

        [SerializeField] private MonoEntityRegistrator[] _registrators;

        [SerializeField] private EntityView[] _views;

        private Entity _linkedEntity;

        public Entity LinkedEntity => _linkedEntity;

        public void Setup(Entity entity)
        {
            _linkedEntity = entity;

            entity.Add(this);
            entity.Add(transform);

            if (_exposed != null)
            {
                foreach (Component component in _exposed)
                {
                    if (component == null || component == this || component is Transform)
                        continue;

                    entity.Add(component.GetType(), component);
                }
            }

            if (_registrators != null)
            {
                foreach (MonoEntityRegistrator registrator in _registrators)
                    registrator.Register(entity);
            }

            if (_views != null)
            {
                foreach (EntityView view in _views)
                    view.Link(entity);
            }

#if UNITY_EDITOR
            WarnIfBakedListsAreStale();
#endif
        }

        public void Cleanup()
        {
            if (_linkedEntity != null && _views != null)
            {
                foreach (EntityView view in _views)
                    view.Cleanup(_linkedEntity);
            }

            _linkedEntity = null;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
                return;

            RebuildChildrenLists();
        }

        private void Reset()
        {
            RebuildChildrenLists();
        }

        [ContextMenu("Rebuild Children Lists")]
        private void RebuildChildrenLists()
        {
            BakeChildren(ref _registrators);
            BakeChildren(ref _views);
        }

        [ContextMenu("Expose Rigidbody / Colliders / Animator")]
        private void ExposeCommon()
        {
            var list = new List<Component>();
            list.AddRange(GetComponentsInChildren<Rigidbody>(true));
            list.AddRange(GetComponentsInChildren<Collider>(true));
            list.AddRange(GetComponentsInChildren<Animator>(true));

            UnityEditor.Undo.RecordObject(this, "Expose components");
            _exposed = list.ToArray();
            UnityEditor.EditorUtility.SetDirty(this);
        }

        private void BakeChildren<T>(ref T[] field) where T : Component
        {
            T[] found = GetComponentsInChildren<T>(true);

            if (SameContent(field, found))
                return;

            field = found;
            UnityEditor.EditorUtility.SetDirty(this);
        }

        private void WarnIfBakedListsAreStale()
        {
            int registrators = GetComponentsInChildren<MonoEntityRegistrator>(true).Length;
            int views = GetComponentsInChildren<EntityView>(true).Length;

            if (registrators != (_registrators?.Length ?? 0) || views != (_views?.Length ?? 0))
            {
                Debug.LogWarning(
                    $"{name}: списки registrators/views устарели. Выбери 'Rebuild Children Lists' в меню компонента MonoEntity.",
                    this);
            }
        }

        private static bool SameContent<T>(T[] a, T[] b) where T : Component
        {
            if (a == null || a.Length != b.Length)
                return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                    return false;
            }

            return true;
        }
#endif
    }
}
