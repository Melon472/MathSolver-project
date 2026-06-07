using System.Collections.Generic;

namespace MathSolverLibrary.Models
{
    public enum RootResultType
    {
        NoRoots,
        SingleRoot,
        MultipleRoots,
        InfiniteRoots
    }

    public class RootSearchResult
    {
        public RootResultType Type { get; set; }
        public List<double> Roots { get; set; } = new();
    }
}