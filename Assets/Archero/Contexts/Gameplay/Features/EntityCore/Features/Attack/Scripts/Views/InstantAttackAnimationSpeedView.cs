using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.Attack
{
    [RequireComponent(typeof(Animator))]
    public class InstantAttackAnimationSpeedView : EntityView
    {
        private readonly int _attacknAimationSpeedMultiplierKey = Animator.StringToHash("AttackAnimationSpeedMultiplier");
        
        [SerializeField] private AnimationClip _animationClip;
        [SerializeField] private Animator _animator;

        private ReactiveVariable<float> _attackProcessTime;

        protected override void OnEntityStartWork(Entity entity)
        {
            _attackProcessTime = entity.Get<AttackProcessInitialTime>();
            
            _animator.SetFloat(_attacknAimationSpeedMultiplierKey, _animationClip.length / _attackProcessTime.Value);
        }
    }
}