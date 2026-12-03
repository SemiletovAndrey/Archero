using Contexts.Scripts.Utilities.Reactive;

namespace Gameplay.Features.EntityCore.Features.Spawn
{
    public class SpawnInitialTime : ReactiveVariable<float>
    {
        public SpawnInitialTime() { }
        public SpawnInitialTime(float value) : base(value) { }
    }
    
    public class SpawnCurrentTime : ReactiveVariable<float>
    {
        public SpawnCurrentTime() { }
        public SpawnCurrentTime(float value) : base(value) { }
    }
    
    public class InSpawnProcess : ReactiveVariable<bool>
    {
        public InSpawnProcess() { }
        public InSpawnProcess(bool value) : base(value) { }
    }
}