using System;

namespace task10
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class PluginLoadAttribute : Attribute
    {
        public string Name { get; }
        public string[] Dependencies { get; }

        public PluginLoadAttribute(string name, params string[] dependencies)
        {
            Name = name;
            Dependencies = dependencies ?? Array.Empty<string>();
        }

        public PluginLoadAttribute(string name)
        {
            Name = name;
            Dependencies = Array.Empty<string>();
        }
    }
}