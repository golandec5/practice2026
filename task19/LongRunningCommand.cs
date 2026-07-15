using System;

namespace task19
{
    public class LongRunningCommand : ICommand
    {
        private readonly Action _work;
        private readonly int _maxSteps;
        private int _currentStep;
        private bool _isCompleted;

        public LongRunningCommand(Action work, int maxSteps = 10)
        {
            _work = work ?? throw new ArgumentNullException(nameof(work));
            _maxSteps = maxSteps;
            _currentStep = 0;
            _isCompleted = false;
        }

        public bool IsCompleted => _isCompleted;

        public bool Execute()
        {
            if (_isCompleted)
                return true;

            _work?.Invoke();
            _currentStep++;

            if (_currentStep >= _maxSteps)
            {
                _isCompleted = true;
                return true;
            }

            return false;
        }

        public int Progress => (int)((double)_currentStep / _maxSteps * 100);
    }
}
