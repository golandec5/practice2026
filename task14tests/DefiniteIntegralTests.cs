using System;
using Xunit;
using task14;

namespace task14tests
{
    public class DefiniteIntegralTests
    {
        [Fact]
        public void Solve_LinearFunction_ReturnsZero()
        {
            // ∫ x dx от -1 до 1 = 0
            Func<double, double> X = (x) => x;
            
            double result = DefiniteIntegral.Solve(-1, 1, X, 1e-4, 2);
            
            Assert.Equal(0, result, 1e-4);
        }

        [Fact]
        public void Solve_SinFunction_ReturnsZero()
        {
            // ∫ sin(x) dx от -1 до 1 = 0
            Func<double, double> SIN = (x) => Math.Sin(x);
            
            double result = DefiniteIntegral.Solve(-1, 1, SIN, 1e-5, 8);
            
            Assert.Equal(0, result, 1e-4);
        }

        [Fact]
        public void Solve_LinearFunction_ReturnsTen()
        {
            // ∫ x dx от 0 до 5 = 12.5
            Func<double, double> X = (x) => x;
            
            double result = DefiniteIntegral.Solve(0, 5, X, 1e-6, 8);
            
            // Точное значение: (5^2 - 0^2) / 2 = 12.5
            Assert.Equal(12.5, result, 1e-5);
        }

        [Fact]
        public void Solve_ConstantFunction_ReturnsCorrectValue()
        {
            // ∫ 5 dx от 0 до 10 = 50
            Func<double, double> constant = (x) => 5;
            
            double result = DefiniteIntegral.Solve(0, 10, constant, 0.01, 4);
            
            Assert.Equal(50, result, 1e-6);
        }

        [Fact]
        public void Solve_QuadraticFunction_ReturnsCorrectValue()
        {
            // ∫ x^2 dx от 0 до 2 = 8/3 ≈ 2.66667
            Func<double, double> quadratic = (x) => x * x;
            
            double result = DefiniteIntegral.Solve(0, 2, quadratic, 0.001, 4);
            
            Assert.Equal(8.0 / 3.0, result, 1e-4);
        }

        [Fact]
        public void Solve_CubicFunction_ReturnsCorrectValue()
        {
            // ∫ x^3 dx от 0 до 2 = 4
            Func<double, double> cubic = (x) => x * x * x;
            
            double result = DefiniteIntegral.Solve(0, 2, cubic, 0.001, 4);
            
            Assert.Equal(4, result, 1e-4);
        }

        [Fact]
        public void Solve_WithNegativeThreadsNumber_ThrowsException()
        {
            Func<double, double> X = (x) => x;
            
            Assert.Throws<ArgumentException>(() => 
                DefiniteIntegral.Solve(0, 1, X, 0.1, -1));
        }

        [Fact]
        public void Solve_WithZeroStep_ThrowsException()
        {
            Func<double, double> X = (x) => x;
            
            Assert.Throws<ArgumentException>(() => 
                DefiniteIntegral.Solve(0, 1, X, 0, 2));
        }

        [Fact]
        public void Solve_WithInvalidBounds_ThrowsException()
        {
            Func<double, double> X = (x) => x;
            
            Assert.Throws<ArgumentException>(() => 
                DefiniteIntegral.Solve(2, 1, X, 0.1, 2));
        }

        [Fact]
        public void Solve_WithNullFunction_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => 
                DefiniteIntegral.Solve(0, 1, null, 0.1, 2));
        }

        [Fact]
        public void Solve_SingleThread_ReturnsCorrectValue()
        {
            Func<double, double> X = (x) => x;
            
            double result = DefiniteIntegral.Solve(0, 5, X, 0.001, 1);
            
            Assert.Equal(12.5, result, 1e-4);
        }

        [Fact]
        public void Solve_ManyThreads_ReturnsCorrectValue()
        {
            Func<double, double> X = (x) => x;
            
            double result = DefiniteIntegral.Solve(0, 5, X, 0.001, 20);
            
            Assert.Equal(12.5, result, 1e-4);
        }
    }
}
