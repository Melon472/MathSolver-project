using MathSolverLibrary.Math;
using MathSolverLibrary.Models;
using System;
using System.Collections.Generic;

namespace ConsoleTester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Тестування методу дихотомії ===\n");

            // Введення коефіцієнтів полінома
            Console.Write("Введіть коефіцієнти полінома через кому (наприклад, 1,-2,1): ");
            var coefficients = Console.ReadLine()
                ?.Split(',')
                ?? Array.Empty<string>();

            var f = new Polynomial(Array.ConvertAll(coefficients, double.Parse));

            // Визначення точок інтерполяції для g(x)
            var points = new List<DataPoint>
            {
                new DataPoint(0, 1),
                new DataPoint(1, -1),
                new DataPoint(2, 1)
            };

            var g = new LagrangeInterpolator(points);
            var solver = new BisectionSolver();

            Console.Write("Введіть початкову межу a: ");
            double a = double.Parse(Console.ReadLine() ?? "0");

            Console.Write("Введіть кінцеву межу b: ");
            double b = double.Parse(Console.ReadLine() ?? "0");

            try
            {
                var result = solver.FindRoot(f, g, a, b);
                double root = result.Root;

                Console.WriteLine($"\nКорінь рівняння знайдено: x = {root}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nПомилка: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}
