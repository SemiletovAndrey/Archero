using Contexts.Scripts.Utilities;
using Contexts.Scripts.Utilities.Reactive;
using Gameplay.Features.ContactTakeDamage;
using Gameplay.Features.LifeCycle;
using Gameplay.Features.MovementFeature;
using Gameplay.Features.Sensers;
using Gameplay.Features.TeamsFeature;
using Persistance.Features.EntityCore;
using Template.Scripts.Utils;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.Scripts.Other.Recipes
{
    public sealed class ProjectileEntityRecipe : IEntityRecipe<ProjectileArgs>
    {
        public EntityType Type => EntityType.Projectile;
        
        private ProjectileEntityConfig _projectileEntityConfig;
        
        private IColliderRegistryService _colliderRegistryService;

        public ProjectileEntityRecipe(IColliderRegistryService colliderRegistryService, IEntityConfigService entityConfigService)
        {
            _colliderRegistryService = colliderRegistryService;
            
            _projectileEntityConfig = entityConfigService.Get<ProjectileEntityConfig>(Type);
        }

        public void Build(Entity entity, ProjectileArgs args)
        {
            entity
                .Add(new MoveDirection(args.Direction))
                .Add(new MoveSpeed(_projectileEntityConfig.MoveSpeed))
                .Add(new RotationDirection(args.Direction))
                .Add(new RotationSpeed(_projectileEntityConfig.RotationSpeed))
                .Add(new IsMoving())
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                .AddSystem(new BodyContactsDetectingSystem())
                .AddSystem(new BodyContactsEntitiesFilterSystem(_colliderRegistryService));
            
            entity
                .Add(new IsDead(false))
                .Add(new InDeathProcess())
                .Add(new ContactDetectingMask(Layers.CharactersMask | Layers.EnvironmentMask))
                .Add(new ContactCollidersBuffer(64))
                .Add(new ContactEntitiesBuffer(64))
                .Add(new BodyContactDamage(args.Damage))
                .Add(new DeathMask(Layers.EnvironmentMask))
                .Add(new IsTouchDeathMask())
                .Add(new Team(args.Owner.Get<Team>().Value))
                .Add(new IsTouchAnotherTeam())
                .AddSystem(new DeathSystem())
                .AddSystem(new DealDamageContactSystem())
                .AddSystem(new DeathMaskTouchDetectorSystem())
                .AddSystem(new AnotherTeamTouchDetectorSystem())
                .AddSystem(new DisableCollidersOnDeathSystem())
                .AddSystem(new SelfReleaseSystem());
            
            IsDead isDead = entity.Get<IsDead>();
            IsTouchDeathMask isTouchDeathMask = entity.Get<IsTouchDeathMask>();
            IsTouchAnotherTeam isTouchAnotherTeam = entity.Get<IsTouchAnotherTeam>();

            CanMove canMove = new CanMove();
            canMove.Add(new FuncCondition(() => !isDead.Value));

            CanRotate canRotate = new CanRotate();
            canRotate.Add(new FuncCondition(() => !isDead.Value));
            
            MustDie mustDie = new MustDie(LogicOperation.Or);
            mustDie.Add(new FuncCondition(() => isTouchDeathMask.Value));
            mustDie.Add(new FuncCondition(() => isTouchAnotherTeam.Value));
            
            MustSelfRelease mustSelfRelease = new MustSelfRelease();
            mustSelfRelease.Add(new FuncCondition(() => isDead.Value));
            
            MustDieTriggers mustDieTriggers = new MustDieTriggers();
            mustDieTriggers.On(isTouchDeathMask);
            mustDieTriggers.On(isTouchAnotherTeam);

            MustSelfReleaseTriggers mustSelfReleaseTriggers = new MustSelfReleaseTriggers();
            mustSelfReleaseTriggers.On(isDead);

            entity
                .Add(canMove)
                .Add(canRotate)
                .Add(mustDie)
                .Add(mustSelfRelease)
                .Add(mustDieTriggers)
                .Add(mustSelfReleaseTriggers);
        }
    }
}