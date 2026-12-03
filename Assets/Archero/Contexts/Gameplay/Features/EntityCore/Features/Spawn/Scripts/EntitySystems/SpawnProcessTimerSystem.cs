using Contexts.Scripts.Utilities.Reactive;
using Persistance.Features.EntityCore;

namespace Gameplay.Features.EntityCore.Features.Spawn
{
    public class SpawnProcessTimerSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<float> _initialTime;
        private ReactiveVariable<float> _currentTime;

        private ReactiveVariable<bool> _inSpawnProcess;
        
        public void OnInit(Entity entity)
        {
            _initialTime = entity.Get<SpawnInitialTime>();
            _currentTime = entity.Get<SpawnCurrentTime>();
            _inSpawnProcess = entity.Get<InSpawnProcess>();

            _currentTime.Value = 0;
            _inSpawnProcess.Value = true;
        }


        public void OnUpdate(float deltaTime)
        {
            if(!_inSpawnProcess.Value)
                return;
            
            _currentTime.Value += deltaTime;
            
            if(_currentTime.Value >= _initialTime.Value)
                _inSpawnProcess.Value = false;
        }
    }
}