using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task19
{
    public class SchedulerThread
    {
        private readonly ConcurrentQueue<ICommand> _newCommands;
        private readonly IScheduler _scheduler;
        private readonly Thread _thread;
        private volatile bool _isRunning;
        private volatile bool _stopRequested;
        private volatile bool _hardStopRequested;
        private readonly ManualResetEventSlim _newCommandEvent;

        public int ThreadId => _thread.ManagedThreadId;

        public SchedulerThread(IScheduler scheduler)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _newCommands = new ConcurrentQueue<ICommand>();
            _thread = new Thread(Run);
            _isRunning = false;
            _stopRequested = false;
            _hardStopRequested = false;
            _newCommandEvent = new ManualResetEventSlim(false);
        }

        public void Start()
        {
            if (_isRunning)
                return;

            _isRunning = true;
            _thread.Start();
        }

        public void AddCommand(ICommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (_hardStopRequested)
                throw new InvalidOperationException("Поток остановлен, невозможно добавить команду");

            _newCommands.Enqueue(command);
            _newCommandEvent.Set();
        }

        public void AddLongRunningCommand(ICommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (_hardStopRequested)
                throw new InvalidOperationException("Поток остановлен, невозможно добавить команду");

            _scheduler.Add(command);
            _newCommandEvent.Set();
        }

        public void Stop()
        {
            _stopRequested = true;
            _newCommandEvent.Set();
        }

        public void HardStop()
        {
            _hardStopRequested = true;
            if (_thread.IsAlive)
            {
                _thread.Interrupt();
            }
        }

        public void Join()
        {
            if (_thread.IsAlive)
            {
                _thread.Join();
            }
        }

        public bool IsAlive => _thread.IsAlive;

        private void Run()
        {
            while (_isRunning && !_hardStopRequested)
            {
                if (_stopRequested && _newCommands.IsEmpty && !_scheduler.HasCommand())
                {
                    break;
                }

                if (_newCommands.IsEmpty && !_scheduler.HasCommand())
                {
                    _newCommandEvent.Wait(100);
                    _newCommandEvent.Reset();
                    continue;
                }

                while (_newCommands.TryDequeue(out ICommand newCommand))
                {
                    if (newCommand is LongRunningCommand)
                    {
                        _scheduler.Add(newCommand);
                    }
                    else
                    {
                        try
                        {
                            newCommand.Execute();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка выполнения команды: {ex.Message}");
                        }
                    }
                }

                if (_scheduler.HasCommand())
                {
                    ICommand selected = _scheduler.Select();
                    if (selected != null)
                    {
                        try
                        {
                            bool completed = selected.Execute();
                            
                            if (completed)
                            {
                                if (_scheduler is RoundRobinScheduler rrScheduler)
                                {
                                    rrScheduler.RemoveCompleted(selected);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка выполнения долгой команды: {ex.Message}");
                            if (_scheduler is RoundRobinScheduler rrScheduler)
                            {
                                rrScheduler.RemoveCompleted(selected);
                            }
                        }
                    }
                }
            }

            _isRunning = false;
            _newCommandEvent.Set();
        }

        public int GetSchedulerCount()
        {
            if (_scheduler is RoundRobinScheduler rrScheduler)
                return rrScheduler.Count;
            return 0;
        }
    }
}
