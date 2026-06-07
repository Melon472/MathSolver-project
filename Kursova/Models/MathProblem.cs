using System.Collections.Generic;


namespace MathSolverLibrary.Models
{
    public class MathProblem
    {
        public string Polynomial { get; set; } = string.Empty;
        public double A { get; set; }
        public double B { get; set; }
        public List<DataPoint> Points { get; set; } = new();
    }
}