namespace Gameplay.Features.AI
{
    public class StateMachineBrain : IBrain
    {
        private AiStateMachine _stateMachine;

        private bool _isEnabled;

        public StateMachineBrain(AiStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Dispose()
        {
            _stateMachine.Dispose();
            _isEnabled = false;
        }

        public void Enable()
        {
            if (_isEnabled) return;
            _stateMachine.Enter();
            _isEnabled = true;
        }

        public void Disable()
        {
            if (!_isEnabled) return;
            _stateMachine.Exit();
            _stateMachine.Dispose();
            _isEnabled = false;
        }

        public void Update(float deltaTime)
        {
            if(!_isEnabled)
                return;
            
            _stateMachine.Update(deltaTime);
        }
    }
}