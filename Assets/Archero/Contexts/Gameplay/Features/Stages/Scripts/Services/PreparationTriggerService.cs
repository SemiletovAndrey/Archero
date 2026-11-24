using System;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.AI.MainHero;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;
using UnityEngine;

namespace Gameplay.Features.Stages
{
    public class PreparationTriggerService : IPreparationTriggerService
    {
        private ReactiveVariable<bool> _hasMainHeroContact = new ReactiveVariable<bool>();

        private IEntityFactory _entityFactory;

        private Entity _nextStageTrigger;
        private Buffer<Entity> _nextStageTriggerContacts;

        public PreparationTriggerService(IEntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public IReadOnlyVariable<bool> HasMainHeroContact => _hasMainHeroContact;

        public void Create(Vector3 position)
        {
            if (_nextStageTrigger != null)
                throw new InvalidOperationException("Trigger already created");

            _nextStageTrigger = _entityFactory.Create(EntityType.ContactTrigger, position);
            _nextStageTriggerContacts = _nextStageTrigger.Get<ContactEntitiesBuffer>();
        }

        public void Update(float deltaTime)
        {
            if (_nextStageTrigger == null)
                return;

            for (int i = 0; i < _nextStageTriggerContacts.Count; i++)
            {
                Entity contact = _nextStageTriggerContacts.Items[i];

                if (contact.Has<IsMainHero>())
                {
                    _hasMainHeroContact.Value = true;
                    return;
                }
            }

            _hasMainHeroContact.Value = false;
        }

        public void Cleanup()
        {
            _nextStageTrigger.Release();
            _hasMainHeroContact.Value = false;
            _nextStageTrigger = null;
            _nextStageTriggerContacts = null;
        }
    }
}