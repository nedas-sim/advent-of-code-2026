using System.Numerics;

namespace AdventOfCode26.Shared;

public static class EnumerableExtensions
{
    extension<T1>(IEnumerable<T1> c1)
    {
        public IEnumerable<(T1, T2)> Cartesian<T2>(IEnumerable<T2> c2)
        {
            return 
                from a in c1
                from b in c2
                select (a, b);
        }
        
        public IEnumerable<(T1, T2, T3)> Cartesian<T2, T3>(IEnumerable<T2> c2, IEnumerable<T3> c3)
        {
            return 
                from a in c1
                from b in c2
                from c in c3
                select (a, b, c);
        }
    }
    
    extension<T>(IEnumerable<T> values) where T : IMultiplyOperators<T, T, T>, IMultiplicativeIdentity<T, T>
    {
        public T Product()
        {
            return values.Aggregate(T.MultiplicativeIdentity, func: (a, b) => a * b);
        }
    }
}
