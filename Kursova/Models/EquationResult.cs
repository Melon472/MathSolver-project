using System.Collections.Generic;
using System.Linq;

namespace MathSolverLibrary.Models;

public class EquationResult
{
    public RootResultType ResultType { get; set; }
    public List<double> Roots { get; set; } = new();
    public int Iterations { get; set; }

    public override string ToString()
    {
        return ResultType switch
        {
            RootResultType.InfiniteRoots =>
                "Рівняння має нескінченну кількість коренів.",

            RootResultType.NoRoots =>
                "На заданому інтервалі корені відсутні.",

            RootResultType.SingleRoot =>
                $"Знайдений корінь: x = {Roots.First():F6}",

            RootResultType.MultipleRoots =>
                "Знайдені корені:\n" +
                string.Join("\n", Roots.Select(r => r.ToString("F6"))),

            _ => "Невідомий результат"
        };
    }
}
