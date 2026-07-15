using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using task10;

namespace task10loader
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система загрузки плагинов ===\n");

            string pluginsPath = args.Length > 0 ? args[0] : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins");

            if (!Directory.Exists(pluginsPath))
            {
                Console.WriteLine($"Папка с плагинами не найдена: {pluginsPath}");
                Console.WriteLine("Создаю папку...");
                Directory.CreateDirectory(pluginsPath);
                Console.WriteLine($"Скопируйте плагины в папку: {pluginsPath}");
                return;
            }

            try
            {
                var loader = new PluginLoader();
                var plugins = loader.LoadPlugins(pluginsPath);

                Console.WriteLine($"Найдено плагинов: {plugins.Count}");
                Console.WriteLine(new string('=', 50));

                foreach (var plugin in plugins)
                {
                    Console.WriteLine($"Выполнение: {plugin.GetType().Name}");
                    plugin.Execute();
                    Console.WriteLine(new string('-', 30));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    public class PluginLoader
    {
        public List<ICommand> LoadPlugins(string pluginsPath)
        {
            var plugins = new List<ICommand>();
            var pluginTypes = new List<Type>();
            var dependencyGraph = new Dictionary<string, List<string>>();
            var pluginNames = new Dictionary<Type, string>();

            string[] dllFiles = Directory.GetFiles(pluginsPath, "*.dll");

            foreach (string dll in dllFiles)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(dll);
                    foreach (Type type in assembly.GetTypes())
                    {
                        var attr = type.GetCustomAttribute<PluginLoadAttribute>();
                        if (attr != null && typeof(ICommand).IsAssignableFrom(type) && !type.IsAbstract)
                        {
                            pluginTypes.Add(type);
                            pluginNames[type] = attr.Name;
                            dependencyGraph[attr.Name] = new List<string>(attr.Dependencies);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки {dll}: {ex.Message}");
                }
            }

            var sortedTypes = TopologicalSort(pluginTypes, pluginNames, dependencyGraph);

            foreach (Type type in sortedTypes)
            {
                try
                {
                    var instance = Activator.CreateInstance(type) as ICommand;
                    if (instance != null)
                    {
                        plugins.Add(instance);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка создания экземпляра {type.Name}: {ex.Message}");
                }
            }

            return plugins;
        }

        private List<Type> TopologicalSort(
            List<Type> types,
            Dictionary<Type, string> pluginNames,
            Dictionary<string, List<string>> dependencyGraph)
        {
            var result = new List<Type>();
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>();

            var nameToType = new Dictionary<string, Type>();
            foreach (var kvp in pluginNames)
            {
                nameToType[kvp.Value] = kvp.Key;
            }

            foreach (Type type in types)
            {
                string name = pluginNames[type];
                if (!visited.Contains(name))
                {
                    Visit(name, nameToType, dependencyGraph, visited, visiting, result);
                }
            }

            return result;
        }

        private void Visit(
            string name,
            Dictionary<string, Type> nameToType,
            Dictionary<string, List<string>> dependencyGraph,
            HashSet<string> visited,
            HashSet<string> visiting,
            List<Type> result)
        {
            if (visiting.Contains(name))
            {
                throw new Exception($"Циклическая зависимость обнаружена для плагина: {name}");
            }

            if (visited.Contains(name))
            {
                return;
            }

            visiting.Add(name);

            if (dependencyGraph.ContainsKey(name))
            {
                foreach (string dep in dependencyGraph[name])
                {
                    if (nameToType.ContainsKey(dep))
                    {
                        Visit(dep, nameToType, dependencyGraph, visited, visiting, result);
                    }
                }
            }

            visiting.Remove(name);
            visited.Add(name);

            if (nameToType.ContainsKey(name))
            {
                result.Add(nameToType[name]);
            }
        }
    }
}