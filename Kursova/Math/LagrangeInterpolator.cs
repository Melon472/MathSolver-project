using MathSolverLibrary.Models;

namespace MathSolverLibrary.Math;

public class LagrangeInterpolator
{
    private readonly List<DataPoint> _points;

    public LagrangeInterpolator(IEnumerable<DataPoint> points)
    {
        _points = points.ToList();
    }

    public double Evaluate(double x)
    {
        double result = 0;
        int n = _points.Count;

        for (int i = 0; i < n; i++)
        {
            double term = _points[i].Y;
            for (int j = 0; j < n; j++)
            {
                if (j != i)
                    term *= (x - _points[j].X) / (_points[i].X - _points[j].X);
            }
            result += term;
        }

        return result;
    }
}
