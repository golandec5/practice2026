using System;
using task11;

namespace task11demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Генерация класса Calculator во время выполнения ===\n");

            try
            {
                var generator = new CalculatorGeneratorRoslyn();
                dynamic calculator = generator.CreateCalculator();

                Console.WriteLine("Класс Calculator создан динамически!");

                int a = 10, b = 3;

                Console.WriteLine($"\nТестирование операций с числами {a} и {b}:");
                Console.WriteLine($"Add: {a} + {b} = {calculator.Add(a, b)}");
                Console.WriteLine($"Minus: {a} - {b} = {calculator.Minus(a, b)}");
                Console.WriteLine($"Mul: {a} * {b} = {calculator.Mul(a, b)}");
                Console.WriteLine($"Div: {a} / {b} = {calculator.Div(a, b)}");

                Console.WriteLine($"\nТестирование с другими числами:");
                Console.WriteLine($"Add(5, 7) = {calculator.Add(5, 7)}");
                Console.WriteLine($"Mul(6, 6) = {calculator.Mul(6, 6)}");

                Console.WriteLine("\nПопытка деления на ноль:");
                try
                {
                    calculator.Div(10, 0);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
