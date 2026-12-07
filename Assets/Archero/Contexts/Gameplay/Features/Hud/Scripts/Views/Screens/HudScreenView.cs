using Cysharp.Threading.Tasks;
using Template.Features.ScreenNavigator;
using Template.Features.UIExtensions;
using Template.Features.UILoader;
using UnityEngine;
using Zenject;

namespace Gameplay.Features.Hud
{
    public class HudScreenView : AnimatedActivatableScreen<HudScreenPayload>, IHudView
    {
        [field: SerializeField] public IconTextView StageIconTextView { get; private set; }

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