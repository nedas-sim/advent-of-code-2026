using System.Numerics;

namespace AdventOfCode26.Shared;

public static class Utils
{
    extension<T>(IEnumerable<T> values) where T : IMultiplyOperators<T, T, T>, IMultiplicativeIdentity<T, T>
    {
        public T Product()
        {
            return values.Aggregate(T.MultiplicativeIdentity, func: (a, b) => a * b);
        }
    }
}
