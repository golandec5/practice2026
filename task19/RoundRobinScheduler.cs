using System;
using System.Collections.Generic;

namespace task19
{
    public class RoundRobinScheduler : IScheduler
    {
        private readonly List<ICommand> _commands;
        private int _currentIndex;
        private readonly object _lockObject;

        public RoundRobinScheduler()
        {
            _commands = new List<ICommand>();
            _currentIndex = 0;
            _lockObject = new object();
        }

        public void Add(ICommand cmd)
        {
            if (cmd == null)
                throw new ArgumentNullException(nameof(cmd));

            lock (_lockObject)
            {
                _commands.Add(cmd);
            }
        }

        public bool HasCommand()
        {
            lock (_lockObject)
            {
                return _commands.Count > 0;
            }
        }

        public ICommand Select()
        {
            lock (_lockObject)
            {
                if (_commands.Count == 0)
                    return null;

                if (_currentIndex >= _commands.Count)
                    _currentIndex = 0;

                ICommand selected = _commands[_currentIndex];
                _currentIndex++;

                return selected;
            }
        }

        public void RemoveCompleted(ICommand command)
        {
            lock (_lockObject)
            {
                _commands.Remove(command);
                if (_currentIndex >= _commands.Count)
                    _currentIndex = 0;
            }
        }

        public int Count
        {
            get
            {
                lock (_lockObject)
                {
                    return _commands.Count;
                }
            }
        }

        public void Clear()
        {
            lock (_lockObject)
            {
                _commands.Clear();
                _currentIndex = 0;
            }
        }
    }
}
