using Gameplay.Features.EntityCore.Features.LifeCycle;
using Template.Features.UIExtensions;

namespace Gameplay.Features.Hud
{
    public interface IHudView
    {
        public IconTextView StageIconTextView { get; }
        public EntitiesHealthDisplay EntitiesHealthDisplay { get; }
        public BarWithText ExperienceBarWithText { get; }
    }
}