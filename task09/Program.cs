using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.IO;
using task07;

namespace task09
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Анализатор метаданных библиотеки ===\n");

            if (args.Length < 1)
            {
                Console.WriteLine("Использование:");
                Console.WriteLine("  task09.exe <путь_к_библиотеке>");
                Console.WriteLine();
                Console.WriteLine("Пример:");
                Console.WriteLine("  task09.exe C:\\MyLibrary.dll");
                return;
            }

            string dllPath = args[0];

            if (!File.Exists(dllPath))
            {
                Console.WriteLine($"Ошибка: Файл '{dllPath}' не найден!");
                return;
            }

            try
            {
                Assembly assembly = Assembly.LoadFrom(dllPath);
                Console.WriteLine($"Загружена сборка: {assembly.FullName}");
                Console.WriteLine(new string('=', 60));

                Type[] types = assembly.GetTypes();
                var classes = types.Where(t => t.IsClass && !t.IsAbstract && !t.IsInterface).ToList();

                if (classes.Count == 0)
                {
                    Console.WriteLine("В сборке нет публичных классов.");
                    return;
                }

                Console.WriteLine($"Найдено классов: {classes.Count}\n");

                foreach (Type type in classes)
                {
                    PrintClassInfo(type);
                    Console.WriteLine(new string('-', 60));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке библиотеки: {ex.Message}");
            }
        }

        static void PrintClassInfo(Type type)
        {
            Console.WriteLine($"Класс: {type.FullName}");
            Console.WriteLine($"  Пространство имен: {type.Namespace ?? "без пространства имен"}");

            PrintAttributes(type);
            PrintConstructors(type);
            PrintMethods(type);
        }

        static void PrintAttributes(MemberInfo member)
        {
            var attributes = member.GetCustomAttributes().ToList();

            if (attributes.Count == 0)
            {
                Console.WriteLine("  Атрибуты: нет");
                return;
            }

            Console.WriteLine("  Атрибуты:");
            foreach (var attr in attributes)
            {
                string attrName = attr.GetType().Name;

                if (attr is DisplayNameAttribute displayNameAttr)
                {
                    Console.WriteLine($"    - {attrName}: DisplayName = '{displayNameAttr.DisplayName}'");
                }
                else if (attr is VersionAttribute versionAttr)
                {
                    Console.WriteLine($"    - {attrName}: Version = {versionAttr.Major}.{versionAttr.Minor}");
                }
                else
                {
                    Console.WriteLine($"    - {attrName}");
                }
            }
        }

        static void PrintConstructors(Type type)
        {
            var constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance);

            if (constructors.Length == 0)
            {
                Console.WriteLine("  Конструкторы: нет публичных конструкторов");
                return;
            }

            Console.WriteLine("  Конструкторы:");
            foreach (var ctor in constructors)
            {
                var parameters = ctor.GetParameters();
                string paramList = parameters.Length == 0 ? "()" : "(" + string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}")) + ")";
                Console.WriteLine($"    - {type.Name}{paramList}");
                PrintAttributes(ctor);
            }
        }

        static void PrintMethods(Type type)
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                             .Where(m => !m.IsSpecialName);

            if (!methods.Any())
            {
                Console.WriteLine("  Методы: нет публичных методов");
                return;
            }

            Console.WriteLine("  Методы:");
            foreach (var method in methods)
            {
                var parameters = method.GetParameters();
                string paramList = parameters.Length == 0 ? "()" : "(" + string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}")) + ")";

                string returnType = method.ReturnType.Name;
                Console.WriteLine($"    - {returnType} {method.Name}{paramList}");
                PrintAttributes(method);
            }
        }
    }
}