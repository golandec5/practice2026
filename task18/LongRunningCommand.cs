using System;

namespace task18
{
    public class LongRunningCommand : ICommand
    {
        private readonly Action _work;
        private readonly int _maxSteps;
        private int _currentStep;

        public LongRunningCommand(Action work, int maxSteps = 10)
        {
            _work = work ?? throw new ArgumentNullException(nameof(work));
            _maxSteps = maxSteps;
            _currentStep = 0;
            IsCompleted = false;
        }

        public bool IsCompleted { get; private set; }

        public bool Execute()
        {
            if (IsCompleted)
                return true;

            // Выполняем один шаг работы
            _work?.Invoke();
            _currentStep++;

            if (_currentStep >= _maxSteps)
            {
                IsCompleted = true;
                return true;
            }

            return false; // Работа ещё не завершена
        }

        public int Progress => (int)((double)_currentStep / _maxSteps * 100);
    }
}
