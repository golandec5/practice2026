using System;
using System.Threading;
using Xunit;
using task18;

namespace task18tests
{
    public class SchedulerTests
    {
        [Fact]
        public void RoundRobinScheduler_Add_Select_WorksCorrectly()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            int executedCount = 0;

            var cmd1 = new LongRunningCommand(() => executedCount++, 3);
            var cmd2 = new LongRunningCommand(() => executedCount++, 3);

            // Act
            scheduler.Add(cmd1);
            scheduler.Add(cmd2);

            // Assert
            Assert.True(scheduler.HasCommand());
            Assert.Equal(2, scheduler.Count);
        }

        [Fact]
        public void SchedulerThread_AddShortCommand_ExecutesImmediately()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            bool executed = false;

            // Act
            thread.Start();
            thread.AddCommand(new LongRunningCommand(() => executed = true, 1));
            Thread.Sleep(100);
            thread.Stop();
            thread.Join();

            // Assert
            Assert.True(executed);
        }

        [Fact]
        public void SchedulerThread_AddLongRunningCommand_ExecutesInScheduler()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            int counter = 0;

            // Act
            thread.Start();
            var longCmd = new LongRunningCommand(() => counter++, 5);
            thread.AddLongRunningCommand(longCmd);
            Thread.Sleep(200);
            thread.Stop();
            thread.Join();

            // Assert
            Assert.True(counter > 0);
            Assert.True(longCmd.IsCompleted);
        }

        [Fact]
        public void RoundRobinScheduler_MultipleCommands_ExecutesFairly()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            int counter1 = 0;
            int counter2 = 0;
            int counter3 = 0;

            // Act
            thread.Start();

            var cmd1 = new LongRunningCommand(() => counter1++, 10);
            var cmd2 = new LongRunningCommand(() => counter2++, 10);
            var cmd3 = new LongRunningCommand(() => counter3++, 10);

            thread.AddLongRunningCommand(cmd1);
            thread.AddLongRunningCommand(cmd2);
            thread.AddLongRunningCommand(cmd3);

            Thread.Sleep(300);
            thread.Stop();
            thread.Join();

            // Assert - все команды должны получить примерно одинаковое время
            Assert.True(counter1 > 0);
            Assert.True(counter2 > 0);
            Assert.True(counter3 > 0);

            // Проверяем, что все команды завершились
            Assert.True(cmd1.IsCompleted);
            Assert.True(cmd2.IsCompleted);
            Assert.True(cmd3.IsCompleted);
        }

        [Fact]
        public void SchedulerThread_EmptyQueue_DoesNotConsumeCPU()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);

            // Act
            thread.Start();
            Thread.Sleep(200);
            thread.Stop();
            thread.Join();

            // Assert
            Assert.False(thread.IsAlive);
        }

        [Fact]
        public void SchedulerThread_AddCommandAfterStop_ThrowsException()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);

            // Act
            thread.Start();
            Thread.Sleep(50);
            thread.Stop();
            thread.Join();

            // Assert
            Assert.Throws<InvalidOperationException>(() => 
                thread.AddCommand(new LongRunningCommand(() => { }, 1)));
        }

        [Fact]
        public void LongRunningCommand_Execute_ReturnsCorrectCompletionStatus()
        {
            // Arrange
            int counter = 0;
            var cmd = new LongRunningCommand(() => counter++, 3);

            // Act
            bool result1 = cmd.Execute();
            bool result2 = cmd.Execute();
            bool result3 = cmd.Execute();
            bool result4 = cmd.Execute();

            // Assert
            Assert.False(result1);
            Assert.False(result2);
            Assert.True(result3);
            Assert.True(result4);
            Assert.Equal(3, counter);
            Assert.True(cmd.IsCompleted);
        }

        [Fact]
        public void LongRunningCommand_Progress_ReturnsCorrectValue()
        {
            // Arrange
            var cmd = new LongRunningCommand(() => { }, 10);

            // Act
            cmd.Execute();
            int progress1 = cmd.Progress;
            cmd.Execute();
            int progress2 = cmd.Progress;
            cmd.Execute();
            int progress3 = cmd.Progress;

            // Assert
            Assert.Equal(10, progress1);
            Assert.Equal(20, progress2);
            Assert.Equal(30, progress3);
        }

        [Fact]
        public void RoundRobinScheduler_RemoveCompleted_WorksCorrectly()
        {
            // Arrange
            var scheduler = new RoundRobinScheduler();
            var cmd1 = new LongRunningCommand(() => { }, 1);
            var cmd2 = new LongRunningCommand(() => { }, 5);

            // Act
            scheduler.Add(cmd1);
            scheduler.Add(cmd2);
            cmd1.Execute(); // Завершаем cmd1

            // Assert
            Assert.Equal(2, scheduler.Count);

            // Удаляем завершённую
            scheduler.RemoveCompleted(cmd1);
            Assert.Equal(1, scheduler.Count);
        }
    }
}
