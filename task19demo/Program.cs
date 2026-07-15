using System;
using System.Threading;
using task19;

namespace task19demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы планировщика с длительными операциями ===\n");

            // Создаём планировщик и поток
            var scheduler = new RoundRobinScheduler();
            var thread = new SchedulerThread(scheduler);

            Console.WriteLine("Запуск потока...");
            thread.Start();

            Console.WriteLine("Добавление 5 команд TestCommand (каждая требует 3 вызова для завершения)...\n");

            // Создаём 5 команд TestCommand
            for (int i = 1; i <= 5; i++)
            {
                var cmd = new TestCommand(i, 3);
                thread.AddLongRunningCommand(cmd);
                Console.WriteLine($"Добавлена команда TestCommand {i}");
            }

            Console.WriteLine("\nОжидание выполнения команд (Round Robin)...\n");
            Console.WriteLine("Каждая команда выполняется по одному шагу за раз в циклическом порядке:");
            Console.WriteLine("------------------------------------------------------------\n");

            // Ждём, пока команды выполнятся
            while (thread.GetSchedulerCount() > 0)
            {
                Thread.Sleep(100);
            }

            Console.WriteLine("\n------------------------------------------------------------");
            Console.WriteLine("Все команды TestCommand завершены!");

            // Демонстрация HardStop
            Console.WriteLine("\nДобавление новых команд...");
            for (int i = 6; i <= 8; i++)
            {
                var cmd = new TestCommand(i, 5);
                thread.AddLongRunningCommand(cmd);
                Console.WriteLine($"Добавлена команда TestCommand {i}");
            }

            Console.WriteLine("\nВыполнение HardStop через 1 секунду...");
            Thread.Sleep(1000);
            thread.HardStop();
            thread.Join();

            Console.WriteLine("\nПоток остановлен. Команды не завершены.");
            Console.WriteLine($"Осталось команд в планировщике: {thread.GetSchedulerCount()}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
