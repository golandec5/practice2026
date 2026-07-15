using System;
using System.Threading;
using System.Threading.Tasks;

namespace task14
{
    public static class DefiniteIntegral
    {
        public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
        {
            if (threadsNumber <= 0)
                throw new ArgumentException("Количество потоков должно быть больше 0", nameof(threadsNumber));
            
            if (step <= 0)
                throw new ArgumentException("Шаг должен быть больше 0", nameof(step));

            if (a >= b)
                throw new ArgumentException("Левая граница должна быть меньше правой");

            if (function == null)
                throw new ArgumentNullException(nameof(function));

            // Массив для хранения результатов каждого потока
            double[] results = new double[threadsNumber];

            // Вычисляем длину отрезка
            double totalLength = b - a;
            
            // Длина отрезка для каждого потока
            double segmentLength = totalLength / threadsNumber;

            // Создаём и запускаем задачи
            Task[] tasks = new Task[threadsNumber];
            
            for (int i = 0; i < threadsNumber; i++)
            {
                int threadIndex = i;
                
                tasks[i] = Task.Run(() =>
                {
                    // Вычисляем границы для текущего потока
                    double left = a + segmentLength * threadIndex;
                    double right = left + segmentLength;

                    // Вычисляем интеграл на отрезке [left, right]
                    results[threadIndex] = CalculateIntegral(left, right, function, step);
                });
            }

            // Ожидаем завершения всех задач
            Task.WaitAll(tasks);

            // Суммируем результаты
            double totalSum = 0;
            foreach (double result in results)
            {
                totalSum += result;
            }

            return totalSum;
        }

        private static double CalculateIntegral(double a, double b, Func<double, double> function, double step)
        {
            double sum = 0;
            double x = a;

            while (x < b)
            {
                double nextX = Math.Min(x + step, b);
                double y1 = function(x);
                double y2 = function(nextX);
                
                // Формула трапеции: (y1 + y2) / 2 * (nextX - x)
                sum += (y1 + y2) / 2.0 * (nextX - x);
                
                x = nextX;
            }

            return sum;
        }
    }
}
