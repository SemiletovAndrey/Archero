using System;
using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.MainHero
{
    public class MainHeroHolderService : IMainHeroHolderService, IDisposable
    {
        private IEntityWorld _entityWorld;
        private ReactiveEvent<Entity> _heroRegisteredEvent = new ReactiveEvent<Entity>();

        private Entity _mainHero;

        public MainHeroHolderService(IEntityWorld entityWorld)
        {
            _entityWorld = entityWorld;
        }

        public IReadOnlyEvent<Entity> HeroRegisteredEvent => _heroRegisteredEvent;
        public Entity MainHero => _mainHero;

        public void Init()
        {
            _entityWorld.Added += OnEntityAdded;
        }

        public void Dispose()
        {
            _entityWorld.Added -= OnEntityAdded;
        }

        private void OnEntityAdded(Entity entity)
        {
            if (entity.Has<IsMainHero>())
            {
                _entityWorld.Added -= OnEntityAdded;
                _mainHero = entity;
                _heroRegisteredEvent?.Invoke(_mainHero);
            }
        }
    }
}