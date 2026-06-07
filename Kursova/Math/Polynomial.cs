using System;

namespace MathSolverLibrary.Math;

public class Polynomial
{
    public double[] Coefficients { get; }

    public Polynomial(params double[] coefficients)
    {
        Coefficients = coefficients;
    }

    public double Evaluate(double x)
    {
        double result = 0;
        for (int i = 0; i < Coefficients.Length; i++)
        {
            result += Coefficients[i] * System.Math.Pow(x, i);
        }
        return result;
    }
}
