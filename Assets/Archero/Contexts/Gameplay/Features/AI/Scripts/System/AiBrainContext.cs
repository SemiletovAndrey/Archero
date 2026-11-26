using System;
using System.Collections.Generic;
using Persistance.Features.EntityCore;
using Persistance.Features.GameLoopFeature;

namespace Gameplay.Features.AI
{
    public class AiBrainContext : IDisposable, IAiBrainContext, IGameUpdatable
    {
        private readonly List<Entity> _entities = new();
        private readonly Dictionary<Entity, IBrain> _brains = new();

        public void SetFor(Entity entity, IBrain brain)
        {
            if (_brains.TryGetValue(entity, out IBrain old))
                Release(old);
            else
                _entities.Add(entity);

            _brains[entity] = brain;
            brain.Enable();
        }

        public void Remove(Entity entity)
        {
            int index = _entities.IndexOf(entity);
            if (index >= 0) RemoveAt(index);
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < _entities.Count; i++)
            {
                Entity entity = _entities[i];

                if (!entity.IsAlive)
                {
                    RemoveAt(i--);
                    continue;
                }

                _brains[entity].Update(deltaTime);
            }
        }

        private void RemoveAt(int index)
        {
            Entity entity = _entities[index];
            IBrain brain = _brains[entity];

            int last = _entities.Count - 1;
            _entities[index] = _entities[last];
            _entities.RemoveAt(last);
            _brains.Remove(entity);

            Release(brain);
        }

        private static void Release(IBrain brain)
        {
            brain.Disable();
            brain.Dispose();
        }

        public void Dispose()
        {
            foreach (IBrain brain in _brains.Values) Release(brain);
            _brains.Clear();
            _entities.Clear();
        }
    }
}