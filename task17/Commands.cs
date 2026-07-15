using System;

namespace task17
{
    // Команда для HardStop (немедленная остановка)
    public class HardStopCommand : ICommand
    {
        private readonly ServerThread _targetThread;

        public HardStopCommand(ServerThread targetThread)
        {
            _targetThread = targetThread;
        }

        public void Execute()
        {
            // Проверяем, что команда выполняется в целевом потоке
            if (Thread.CurrentThread.ManagedThreadId != _targetThread.ThreadId)
            {
                throw new InvalidOperationException("HardStopCommand должен выполняться только в целевом потоке");
            }

            _targetThread.HardStop();
        }
    }

    // Команда для SoftStop (остановка после завершения всех команд)
    public class SoftStopCommand : ICommand
    {
        private readonly ServerThread _targetThread;

        public SoftStopCommand(ServerThread targetThread)
        {
            _targetThread = targetThread;
        }

        public void Execute()
        {
            // Проверяем, что команда выполняется в целевом потоке
            if (Thread.CurrentThread.ManagedThreadId != _targetThread.ThreadId)
            {
                throw new InvalidOperationException("SoftStopCommand должен выполняться только в целевом потоке");
            }

            _targetThread.Stop();
        }
    }

    // Пример команды для тестирования
    public class TestCommand : ICommand
    {
        private readonly Action _action;

        public TestCommand(Action action)
        {
            _action = action;
        }

        public void Execute()
        {
            _action?.Invoke();
        }
    }

    // Команда, выбрасывающая исключение
    public class ExceptionCommand : ICommand
    {
        private readonly Exception _exception;

        public ExceptionCommand(Exception exception)
        {
            _exception = exception;
        }

        public void Execute()
        {
            throw _exception;
        }
    }
}
