using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;
using UnityEngine;

namespace Gameplay.Features.Sensers
{
    public class AnotherTeamTouchDetectorSystem : IInitializableSystem, IUpdatableSystem
    {
        private Buffer<Entity> _contacts;
        private ReactiveVariable<bool> _isTouchAnotherTeam;
        private ReactiveVariable<TeamsType> _sourceTeam;
        
        public void OnInit(Entity entity)
        {
            _contacts = entity.Get<ContactEntitiesBuffer>();
            _isTouchAnotherTeam = entity.Get<IsTouchAnotherTeam>();
            _sourceTeam = entity.Get<Team>();
        }


        public void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < _contacts.Count; i++)
            {
                Entity contact = _contacts.Items[i];

                if (contact.TryGet<Team>(out var anotherTeam))
                {
                    if (_sourceTeam.Value != anotherTeam.Value)
                    {
                        _isTouchAnotherTeam.Value = true;
                        return;
                    }
                }
            }
            
            _isTouchAnotherTeam.Value = false;
        }
    }
}