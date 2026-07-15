using System;

namespace task19
{
    public class TestCommand : ICommand
    {
        private readonly int _id;
        private int _counter;
        private readonly int _maxCalls;

        public TestCommand(int id, int maxCalls = 3)
        {
            _id = id;
            _counter = 0;
            _maxCalls = maxCalls;
        }

        public bool Execute()
        {
            _counter++;
            Console.WriteLine($"Поток {_id} вызов {_counter}");

            if (_counter >= _maxCalls)
            {
                Console.WriteLine($"Поток {_id} завершён!");
                return true;
            }

            return false;
        }

        public int Counter => _counter;
    }
}
