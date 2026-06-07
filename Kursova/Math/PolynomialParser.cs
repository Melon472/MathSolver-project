using System;
using System.Linq;

namespace MathSolverLibrary.Math
{
    public static class PolynomialParser
    {
        public static Polynomial Parse(string input)
        {
            var parts = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var coefficients = parts.Select(p => double.Parse(p.Trim())).ToArray();
            return new Polynomial(coefficients);
        }
    }
}
