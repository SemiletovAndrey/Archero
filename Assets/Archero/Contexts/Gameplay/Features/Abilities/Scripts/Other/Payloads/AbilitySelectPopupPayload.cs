using Template.Features.Popups;

namespace Gameplay.Features.Abilities
{
    public struct AbilitySelectPopupPayload : IPopupPayload
    {
        public int Level { get; }

        public AbilitySelectPopupPayload(int level)
        {
            Level = level;
        }
    }
}