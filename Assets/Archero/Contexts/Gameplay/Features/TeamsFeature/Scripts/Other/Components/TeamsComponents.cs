using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.TeamsFeature
{
    public class Team : ReactiveVariable<TeamsType>
    {
        public Team() { }
        public Team(TeamsType value) : base(value) { }
    }
}