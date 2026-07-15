using System;
using task10;

namespace task10plugins
{
    [PluginLoad("PluginA")]
    public class PluginA : ICommand
    {
        public void Execute()
        {
            Console.WriteLine("PluginA: Выполнение команды A");
        }
    }
}