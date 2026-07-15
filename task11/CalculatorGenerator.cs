using System;
using System.CodeDom.Compiler;
using System.Reflection;
using Microsoft.CSharp;

namespace task11
{
    public class CalculatorGenerator
    {
        private const string CalculatorCode = @"
using System;

public class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Minus(int a, int b) => a - b;
    public int Mul(int a, int b) => a * b;
    public int Div(int a, int b) => a / b;
}
";

        public dynamic CreateCalculator()
        {
            using (var provider = new CSharpCodeProvider())
            {
                var options = new CompilerParameters
                {
                    GenerateInMemory = true,
                    GenerateExecutable = false
                };

                options.ReferencedAssemblies.Add("System.dll");
                options.ReferencedAssemblies.Add("System.Core.dll");

                var result = provider.CompileAssemblyFromSource(options, CalculatorCode);

                if (result.Errors.Count > 0)
                {
                    var errors = string.Join("\n", result.Errors);
                    throw new Exception($"Ошибка компиляции: {errors}");
                }

                var assembly = result.CompiledAssembly;
                var calculatorType = assembly.GetType("Calculator");
                var instance = Activator.CreateInstance(calculatorType);

                return instance;
            }
        }
    }
}
