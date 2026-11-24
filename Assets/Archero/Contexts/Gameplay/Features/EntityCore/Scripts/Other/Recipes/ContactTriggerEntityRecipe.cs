using Contexts.Scripts.Utilities;
using Gameplay.Features.Sensers;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes
{
    public class ContactTriggerEntityRecipe : IEntityRecipe
    {
        public EntityType Type => EntityType.ContactTrigger;

        private IColliderRegistryService _colliderRegistryService;

        public ContactTriggerEntityRecipe(IColliderRegistryService colliderRegistryService)
        {
            _colliderRegistryService = colliderRegistryService;
        }

        public void Build(Entity entity)
        {
            entity
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_colliderRegistryService));
            
            entity
                .Add(new ContactDetectingMask(Layers.CharactersMask))
                .Add(new ContactCollidersBuffer(64))
                .Add(new ContactEntitiesBuffer(64));
        }
    }
}