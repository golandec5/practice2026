using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task18
{
    public class SchedulerThread
    {
        private readonly ConcurrentQueue<ICommand> _newCommands;
        private readonly IScheduler _scheduler;
        private readonly Thread _thread;
        private volatile bool _isRunning;
        private volatile bool _stopRequested;
        private readonly object _lockObject;
        private readonly ManualResetEventSlim _newCommandEvent;

        public int ThreadId => _thread.ManagedThreadId;

        public SchedulerThread(IScheduler scheduler)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _newCommands = new ConcurrentQueue<ICommand>();
            _thread = new Thread(Run);
            _isRunning = false;
            _stopRequested = false;
            _lockObject = new object();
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

            if (_stopRequested)
                throw new InvalidOperationException("Поток остановлен, невозможно добавить команду");

            // Новые команды помещаем в очередь
            _newCommands.Enqueue(command);
            _newCommandEvent.Set();
        }

        public void AddLongRunningCommand(ICommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (_stopRequested)
                throw new InvalidOperationException("Поток остановлен, невозможно добавить команду");

            // Долгие команды помещаем в планировщик
            _scheduler.Add(command);
            _newCommandEvent.Set();
        }

        public void Stop()
        {
            _stopRequested = true;
            _newCommandEvent.Set();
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
            while (_isRunning && !_stopRequested)
            {
                // Проверяем, есть ли новые команды
                if (_newCommands.IsEmpty && !_scheduler.HasCommand())
                {
                    // Нет работы - ждём с минимальным потреблением CPU
                    _newCommandEvent.Wait(100);
                    _newCommandEvent.Reset();
                    continue;
                }

                // Обрабатываем новые команды из очереди
                while (_newCommands.TryDequeue(out ICommand newCommand))
                {
                    // Проверяем, является ли команда долгой
                    if (newCommand is LongRunningCommand)
                    {
                        // Помещаем в планировщик
                        _scheduler.Add(newCommand);
                    }
                    else
                    {
                        // Выполняем короткую команду сразу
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

                // Выполняем команды из планировщика (Round Robin)
                if (_scheduler.HasCommand())
                {
                    ICommand selected = _scheduler.Select();
                    if (selected != null)
                    {
                        try
                        {
                            bool completed = selected.Execute();
                            
                            // Если команда завершена - удаляем её из планировщика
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
        }

        public int GetSchedulerCount()
        {
            if (_scheduler is RoundRobinScheduler rrScheduler)
                return rrScheduler.Count;
            return 0;
        }
    }
}
