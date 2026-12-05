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
}
