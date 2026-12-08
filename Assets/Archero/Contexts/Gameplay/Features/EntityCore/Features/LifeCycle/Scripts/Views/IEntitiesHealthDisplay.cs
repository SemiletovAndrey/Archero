using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.EntityCore.Features.LifeCycle
{
    public interface IEntitiesHealthDisplay
    {
        public BarWithText CreateFor(BarType type, Transform followTarget);
        public void Release(BarWithText bar);
    }
}