using System;
using DG.Tweening;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.Abilities
{
    public class SelectableAbilityListView : SpawnableElementsListView<SelectableAbilityView>
    {
        [SerializeField] private float _stagger = 0.15f;
        
        private Sequence _currentAnimation;

        public void Select(SelectableAbilityView selectableAbilityView)
        {
            foreach (var view in Elements)
            {
                view.Deselect();
            }
            
            selectableAbilityView.Select();
        }

        public Tween BuildShow() => BuildStaggered(view => view.BuildShow());
        public Tween BuildHide() => BuildStaggered(view => view.BuildHide());

        private Tween BuildStaggered(Func<SelectableAbilityView, Tween> build)
        {
            if (Elements.Count == 0)
                return null;

            Sequence sequence = DOTween.Sequence();

            for (int i = 0; i < Elements.Count; i++)
                sequence.Insert(i * _stagger, build(Elements[i]));

            return sequence;
        }
    }
}