using System;
using System.Collections.Generic;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.MainHero;
using Persistance.Features.EntityCore;
using Persistance.Features.GameLoopFeature;
using Template.Features.Presenters;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LifeCycle
{
    public class EntityHealthDisplayPresenter : IDisposable
    {
        private readonly IEntityWorld _entityWorld;
        private readonly IEntitiesHealthDisplay _view;
        private readonly IPresenterFactory _presenterFactory;
        
        private Dictionary<Entity, EntityHealthBarInfo> _entitiesHealthBarInfos = new();

        public EntityHealthDisplayPresenter(IEntityWorld entityWorld, IEntitiesHealthDisplay view, IPresenterFactory presenterFactory)
        {
            _entityWorld = entityWorld;
            _view = view;
            _presenterFactory = presenterFactory;
            
            _entityWorld.Added += OnEntityAdded;
            _entityWorld.Released += OnEntityReleased;

            foreach (var entity in _entityWorld.Entities)
            {
                OnEntityAdded(entity);
            }
        }

        public void Dispose()
        {
            _entityWorld.Added -= OnEntityAdded;
            _entityWorld.Released -= OnEntityReleased;

            foreach (var info in _entitiesHealthBarInfos.Values)
            {
                DisposeFor(info);
            }
            
            _entitiesHealthBarInfos.Clear();
        }
        
        private void OnEntityAdded(Entity entity)
        {
            if (entity.TryGet<HealthBarPoint>(out HealthBarPoint healthBarPoint))
            {
                BarWithText healtBarView = null;

                if (entity.Has<IsMainHero>())
                    healtBarView = _view.CreateFor(BarType.MainHero, healthBarPoint.Transform);
                else
                    healtBarView = _view.CreateFor(BarType.Enemy, healthBarPoint.Transform);

                EntityHealthPresenter entityHealthPresenter = new EntityHealthPresenter(healtBarView, entity);
                entityHealthPresenter.Init();

                IDisposable removeReason = entity.Get<IsDead>().Subscribe((oldValue, isDead) =>
                {
                    if (isDead)
                        RemoveHealthBarFor(entity);
                });
                
                _entitiesHealthBarInfos.Add(entity, new EntityHealthBarInfo(healthBarPoint.Transform, removeReason,entityHealthPresenter));
            }
        }

        private void OnEntityReleased(Entity entity)
        {
            if(_entitiesHealthBarInfos.ContainsKey(entity))
                RemoveHealthBarFor(entity);
        }
        
        private void RemoveHealthBarFor(Entity entity)
        {
            EntityHealthBarInfo entityHealthBarInfo = _entitiesHealthBarInfos[entity];
            DisposeFor(entityHealthBarInfo);
            _entitiesHealthBarInfos.Remove(entity);
        }

        private void DisposeFor(EntityHealthBarInfo entityHealthBarInfo)
        {
            entityHealthBarInfo.RemoveReason.Dispose();
            entityHealthBarInfo.HealthPresenter.Dispose();
            _view.Release(entityHealthBarInfo.HealthPresenter.Bar);
        }

        private class EntityHealthBarInfo
        {
            public EntityHealthBarInfo(Transform healthBarPoint, IDisposable removeReason, EntityHealthPresenter healthPresenter)
            {
                HealthBarPoint = healthBarPoint;
                RemoveReason = removeReason;
                HealthPresenter = healthPresenter;
            }

            public Transform HealthBarPoint { get; }
            public IDisposable RemoveReason { get; }
            public EntityHealthPresenter HealthPresenter { get; }
        }
    }

}