using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.EntityCore.Features.LevelUp
{
    public class Experience : ReactiveVariable<float>
    {
        public Experience() { }
        public Experience(float value) : base(value) { }
    }
    
    public class Level : ReactiveVariable<int>
    {
        public Level() { }
        public Level(int value) : base(value) { }
    }
}