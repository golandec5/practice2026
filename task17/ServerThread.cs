using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task17
{
    public class ServerThread
    {
        private readonly ConcurrentQueue<ICommand> _commandQueue;
        private readonly Thread _thread;
        private volatile bool _isRunning;
        private volatile bool _softStopRequested;
        private volatile bool _hardStopRequested;
        private Action<ICommand, Exception> _exceptionHandler;

        public int ThreadId => _thread.ManagedThreadId;

        public ServerThread()
        {
            _commandQueue = new ConcurrentQueue<ICommand>();
            _thread = new Thread(Run);
            _isRunning = false;
            _softStopRequested = false;
            _hardStopRequested = false;
            _exceptionHandler = (cmd, ex) => { };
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
            if (_hardStopRequested)
                throw new InvalidOperationException("Поток остановлен, невозможно добавить команду");

            _commandQueue.Enqueue(command);
        }

        public void Stop()
        {
            _softStopRequested = true;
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

        public void SetExceptionHandler(Action<ICommand, Exception> handler)
        {
            _exceptionHandler = handler ?? throw new ArgumentNullException(nameof(handler));
        }

        private void Run()
        {
            while (_isRunning)
            {
                if (_hardStopRequested)
                {
                    break;
                }

                if (_softStopRequested && _commandQueue.IsEmpty)
                {
                    break;
                }

                if (_commandQueue.IsEmpty)
                {
                    Thread.Sleep(10);
                    continue;
                }

                if (_commandQueue.TryDequeue(out ICommand command))
                {
                    try
                    {
                        if (command is HardStopCommand)
                        {
                            _hardStopRequested = true;
                            break;
                        }

                        if (command is SoftStopCommand)
                        {
                            _softStopRequested = true;
                            continue;
                        }

                        command.Execute();
                    }
                    catch (Exception ex)
                    {
                        _exceptionHandler?.Invoke(command, ex);
                    }
                }
            }

            _isRunning = false;
        }
    }
}
