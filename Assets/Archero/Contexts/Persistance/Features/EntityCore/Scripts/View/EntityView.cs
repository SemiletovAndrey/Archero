using UnityEngine;

namespace Persistance.Features.EntityCore
{
    public abstract class EntityView : MonoBehaviour
    {
        public void Link(Entity entity)
        {
            entity.Initialized += OnEntityStartWork;
        }

        public virtual void Cleanup(Entity entity)
        {
            entity.Initialized -= OnEntityStartWork;
        }

        protected abstract void OnEntityStartWork(Entity entity);
    }
}