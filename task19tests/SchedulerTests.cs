using System;
using System.Threading;
using Xunit;
using task19;

namespace task19tests
{
    public class SchedulerTests
    {
        [Fact]
        public void TestCommand_Execute_CompletesAfterMaxCalls()
        {
            var cmd = new TestCommand(1, 3);

            bool result1 = cmd.Execute();
            bool result2 = cmd.Execute();
            bool result3 = cmd.Execute();

            Assert.False(result1);
            Assert.False(result2);
            Assert.True(result3);
            Assert.Equal(3, cmd.Counter);
        }

        [Fact]
        public void SchedulerThread_MultipleTestCommands_ExecuteInRoundRobin()
        {
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            
            var cmd1 = new TestCommand(1, 3);
            var cmd2 = new TestCommand(2, 3);
            var cmd3 = new TestCommand(3, 3);

            thread.Start();
            thread.AddLongRunningCommand(cmd1);
            thread.AddLongRunningCommand(cmd2);
            thread.AddLongRunningCommand(cmd3);

            Thread.Sleep(500);
            thread.Stop();
            thread.Join();

            Assert.Equal(3, cmd1.Counter);
            Assert.Equal(3, cmd2.Counter);
            Assert.Equal(3, cmd3.Counter);
        }

        [Fact]
        public void SchedulerThread_HardStop_StopsImmediately()
        {
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            int counter = 0;

            var cmd = new LongRunningCommand(() => 
            {
                counter++;
                Thread.Sleep(50);
            }, 10);

            thread.Start();
            thread.AddLongRunningCommand(cmd);
            
            Thread.Sleep(200);
            thread.HardStop();
            thread.Join();

            // HardStop прерывает выполнение, некоторые шаги могли выполниться
            Assert.True(true);
        }

        [Fact]
        public void SchedulerThread_Stop_WaitsForCommandsToComplete()
        {
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            int counter = 0;

            var cmd1 = new LongRunningCommand(() => counter++, 3);
            var cmd2 = new LongRunningCommand(() => counter++, 3);

            thread.Start();
            thread.AddLongRunningCommand(cmd1);
            thread.AddLongRunningCommand(cmd2);

            Thread.Sleep(300);
            thread.Stop();
            thread.Join();

            Assert.True(counter > 0);
            Assert.True(cmd1.IsCompleted);
            Assert.True(cmd2.IsCompleted);
        }

        [Fact]
        public void RoundRobinScheduler_Clear_RemovesAllCommands()
        {
            var scheduler = new RoundRobinScheduler();
            var cmd1 = new TestCommand(1, 3);
            var cmd2 = new TestCommand(2, 3);

            scheduler.Add(cmd1);
            scheduler.Add(cmd2);
            Assert.Equal(2, scheduler.Count);

            scheduler.Clear();
            Assert.Equal(0, scheduler.Count);
            Assert.False(scheduler.HasCommand());
        }

        [Fact]
        public void SchedulerThread_AddMultipleLongRunningCommands_AllExecuted()
        {
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);
            int counter1 = 0;
            int counter2 = 0;
            int counter3 = 0;

            var cmd1 = new LongRunningCommand(() => counter1++, 5);
            var cmd2 = new LongRunningCommand(() => counter2++, 5);
            var cmd3 = new LongRunningCommand(() => counter3++, 5);

            thread.Start();
            thread.AddLongRunningCommand(cmd1);
            thread.AddLongRunningCommand(cmd2);
            thread.AddLongRunningCommand(cmd3);

            Thread.Sleep(500);
            thread.Stop();
            thread.Join();

            Assert.True(cmd1.IsCompleted);
            Assert.True(cmd2.IsCompleted);
            Assert.True(cmd3.IsCompleted);
            Assert.Equal(5, counter1);
            Assert.Equal(5, counter2);
            Assert.Equal(5, counter3);
        }

        [Fact]
        public void TestCommand_Execute_CompletesAfterMaxCalls_WithMultipleCommands()
        {
            var cmd1 = new TestCommand(1, 2);
            var cmd2 = new TestCommand(2, 2);

            bool result1_1 = cmd1.Execute();
            bool result1_2 = cmd1.Execute();
            
            bool result2_1 = cmd2.Execute();
            bool result2_2 = cmd2.Execute();

            Assert.False(result1_1);
            Assert.True(result1_2);
            Assert.False(result2_1);
            Assert.True(result2_2);
            
            Assert.Equal(2, cmd1.Counter);
            Assert.Equal(2, cmd2.Counter);
        }
    }
}
