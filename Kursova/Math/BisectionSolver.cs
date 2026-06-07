using System;
using System.Collections.Generic;
using System.Linq;
using MathSolverLibrary.Models;

namespace MathSolverLibrary.Math
{
    public class BisectionSolver
    {
        public double FindRoot(Func<double, double> f, double a, double b, double eps)
        {
            double mid;
            int iterations = 0;

            while ((b - a) >= eps)
            {
                mid = (a + b) / 2.0;
                iterations++;

                if (System.Math.Abs(f(mid)) < eps)
                    return mid;

                if (f(a) * f(mid) < 0)
                    b = mid;
                else
                    a = mid;
            }

            return (a + b) / 2.0;
        }

        public EquationResult FindAllRoots(
            Func<double, double> h,
            double a,
            double b,
            double step = 0.05,
            double eps = 1e-6)
        {
            var result = new EquationResult();
            var roots = new List<double>();

            // 1️⃣ Перевірка на нескінченну кількість коренів
            bool allZero = true;
            for (double x = a; x <= b; x += step)
            {
                if (System.Math.Abs(h(x)) > eps)
                {
                    allZero = false;
                    break;
                }
            }

            if (allZero)
            {
                result.ResultType = RootResultType.InfiniteRoots;
                return result;
            }

            // 2️⃣ Пошук коренів
            for (double x = a; x < b; x += step)
            {
                double x1 = x;
                double x2 = x + step;

                double f1 = h(x1);
                double f2 = h(x2);

                if (f1 * f2 < 0)
                {
                    double root = FindRoot(h, x1, x2, eps);

                    if (!roots.Any(r => System.Math.Abs(r - root) < eps))
                        roots.Add(root);
                }
            }

            // 3️⃣ Аналіз результату
            if (roots.Count == 0)
                result.ResultType = RootResultType.NoRoots;
            else if (roots.Count == 1)
                result.ResultType = RootResultType.SingleRoot;
            else
                result.ResultType = RootResultType.MultipleRoots;

            result.Roots = roots;
            return result;
        }
    }
}
