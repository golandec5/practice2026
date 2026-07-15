using System;
using System.Collections.Generic;
using System.IO;
using task13;

namespace task13demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Сериализация и десериализация JSON ===\n");

            var service = new StudentService();

            var student = new Student
            {
                FirstName = "Иван",
                LastName = "Петров",
                BirthDate = new DateTime(2000, 1, 15),
                Grades = new List<Subject>
                {
                    new Subject { Name = "Математика", Grade = 5 },
                    new Subject { Name = "Физика", Grade = 4 },
                    new Subject { Name = "Программирование", Grade = 5 }
                }
            };

            Console.WriteLine("Исходный студент:");
            Console.WriteLine($"  Имя: {student.FirstName}");
            Console.WriteLine($"  Фамилия: {student.LastName}");
            Console.WriteLine($"  Дата рождения: {student.BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"  Оценок: {student.Grades.Count}");
            Console.WriteLine();

            Console.WriteLine("Сериализация в JSON:");
            string json = service.SerializeStudent(student);
            Console.WriteLine(json);
            Console.WriteLine();

            string tempFile = Path.Combine(Path.GetTempPath(), "student.json");
            service.SaveToFile(student, tempFile);
            Console.WriteLine($"Сохранено в файл: {tempFile}");
            Console.WriteLine();

            Console.WriteLine("Загрузка из файла:");
            var loaded = service.LoadFromFile(tempFile);
            Console.WriteLine($"  Имя: {loaded.FirstName}");
            Console.WriteLine($"  Фамилия: {loaded.LastName}");
            Console.WriteLine($"  Дата рождения: {loaded.BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"  Оценок: {loaded.Grades.Count}");
            Console.WriteLine();

            bool isValid = service.ValidateStudent(loaded);
            Console.WriteLine($"Валидация: {(isValid ? "✅ Успешно" : "❌ Ошибка")}");

            if (File.Exists(tempFile))
                File.Delete(tempFile);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
