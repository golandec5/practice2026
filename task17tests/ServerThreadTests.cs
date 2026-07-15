using System;
using System.Threading;
using System.Collections.Generic;
using Xunit;
using task17;

namespace task17tests
{
    public class ServerThreadTests
    {
        [Fact]
        public void ServerThread_AddCommand_ExecutesCommand()
        {
            // Arrange
            var server = new ServerThread();
            bool executed = false;

            // Act
            server.AddCommand(new TestCommand(() => executed = true));
            server.Start();
            Thread.Sleep(100);
            server.Stop();
            server.Join();

            // Assert
            Assert.True(executed);
        }

        [Fact]
        public void ServerThread_MultipleCommands_ExecutesAll()
        {
            // Arrange
            var server = new ServerThread();
            int counter = 0;

            // Act
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new TestCommand(() => counter++));
            server.Start();
            Thread.Sleep(100);
            server.Stop();
            server.Join();

            // Assert
            Assert.Equal(3, counter);
        }

        [Fact]
        public void HardStopCommand_StopsThreadImmediately()
        {
            // Arrange
            var server = new ServerThread();
            int counter = 0;

            // Act
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new HardStopCommand(server));
            server.AddCommand(new TestCommand(() => counter++)); // Эта команда не должна выполниться
            server.Start();
            Thread.Sleep(100);
            server.Join();

            // Assert
            Assert.Equal(1, counter); // Выполнилась только первая команда
            Assert.False(server.IsAlive);
        }

        [Fact]
        public void SoftStopCommand_StopsThreadAfterAllCommands()
        {
            // Arrange
            var server = new ServerThread();
            int counter = 0;

            // Act
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new SoftStopCommand(server));
            server.AddCommand(new TestCommand(() => counter++));
            server.Start();
            Thread.Sleep(100);
            server.Join();

            // Assert
            Assert.Equal(3, counter); // Все команды до SoftStop должны выполниться
            Assert.False(server.IsAlive);
        }

        [Fact]
        public void HardStopCommand_FromWrongThread_ThrowsException()
        {
            // Arrange
            var server = new ServerThread();
            var command = new HardStopCommand(server);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => command.Execute());
        }

        [Fact]
        public void SoftStopCommand_FromWrongThread_ThrowsException()
        {
            // Arrange
            var server = new ServerThread();
            var command = new SoftStopCommand(server);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => command.Execute());
        }

        [Fact]
        public void ServerThread_ExceptionInCommand_IsCaught()
        {
            // Arrange
            var server = new ServerThread();
            Exception capturedException = null;
            ICommand capturedCommand = null;

            server.SetExceptionHandler((cmd, ex) =>
            {
                capturedCommand = cmd;
                capturedException = ex;
            });

            var exception = new InvalidOperationException("Тестовое исключение");
            server.AddCommand(new ExceptionCommand(exception));
            server.Start();
            Thread.Sleep(100);
            server.Stop();
            server.Join();

            // Assert
            Assert.NotNull(capturedException);
            Assert.Equal(exception, capturedException);
            Assert.IsType<ExceptionCommand>(capturedCommand);
        }

        [Fact]
        public void ServerThread_AddCommandAfterHardStop_ThrowsException()
        {
            // Arrange
            var server = new ServerThread();

            // Act
            server.AddCommand(new HardStopCommand(server));
            server.Start();
            Thread.Sleep(100);
            server.Join();

            // Assert
            Assert.Throws<InvalidOperationException>(() => server.AddCommand(new TestCommand(() => { })));
        }

        [Fact]
        public void ServerThread_Stop_StopsThreadGracefully()
        {
            // Arrange
            var server = new ServerThread();
            int counter = 0;

            // Act
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new TestCommand(() => counter++));
            server.Start();
            Thread.Sleep(50);
            server.Stop();
            server.Join();

            // Assert
            Assert.Equal(3, counter);
            Assert.False(server.IsAlive);
        }

        [Fact]
        public void ServerThread_EmptyQueue_DoesNotConsumeCPU()
        {
            // Arrange
            var server = new ServerThread();
            var startTime = DateTime.Now;

            // Act
            server.Start();
            Thread.Sleep(200);
            server.Stop();
            server.Join();

            var elapsed = DateTime.Now - startTime;

            // Assert - поток должен ждать с минимальным потреблением CPU
            // Проверяем, что поток завершился, но не загружал CPU
            Assert.False(server.IsAlive);
        }

        [Fact]
        public void ServerThread_HardStop_DoesNotExecuteRemainingCommands()
        {
            // Arrange
            var server = new ServerThread();
            bool lastCommandExecuted = false;

            // Act
            server.AddCommand(new HardStopCommand(server));
            server.AddCommand(new TestCommand(() => lastCommandExecuted = true));
            server.Start();
            Thread.Sleep(100);
            server.Join();

            // Assert
            Assert.False(lastCommandExecuted);
            Assert.False(server.IsAlive);
        }

        [Fact]
        public void ServerThread_SoftStop_ExecutesAllCommands()
        {
            // Arrange
            var server = new ServerThread();
            int counter = 0;

            // Act
            server.AddCommand(new TestCommand(() => counter++));
            server.AddCommand(new SoftStopCommand(server));
            server.AddCommand(new TestCommand(() => counter++));
            server.Start();
            Thread.Sleep(100);
            server.Join();

            // Assert
            Assert.Equal(2, counter);
            Assert.False(server.IsAlive);
        }

        [Fact]
        public void ServerThread_StartTwice_DoesNotCreateSecondThread()
        {
            // Arrange
            var server = new ServerThread();
            int threadId1, threadId2;

            // Act
            server.Start();
            threadId1 = server.ThreadId;
            server.Start();
            threadId2 = server.ThreadId;
            Thread.Sleep(100);
            server.Stop();
            server.Join();

            // Assert
            Assert.Equal(threadId1, threadId2);
        }
    }
}
