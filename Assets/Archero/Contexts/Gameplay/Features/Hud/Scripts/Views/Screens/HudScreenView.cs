using Cysharp.Threading.Tasks;
using Gameplay.Features.EntityCore.Features.LifeCycle;
using Template.Features.ScreenNavigator;
using Template.Features.UIExtensions;
using UnityEngine;

namespace Gameplay.Features.Hud
{
    public class HudScreenView : AnimatedActivatableScreen<HudScreenPayload>, IHudView
    {
        [field: SerializeField] public IconTextView StageIconTextView { get; private set; }
        [field: SerializeField] public EntitiesHealthDisplay EntitiesHealthDisplay { get; private set; }

        public override UniTask Activate(HudScreenPayload data)
        {
            return UniTask.CompletedTask;
        }

        public override UniTask Open(NavigationItemOpenPayload payload)
        {
            return base.Open(payload);
        }
    }
}