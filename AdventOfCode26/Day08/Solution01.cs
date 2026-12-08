using AdventOfCode26.Day08.Models;

namespace AdventOfCode26.Day08;

public class Solution01
{
    public static string Solve(string seed, long start, int length)
    {
        // Make it zero based
        start--;
        
        IPassword password = new Password(seed, start);

        while (password.Length < start + length)
        {
            password.Extend();
        }
        
        password.Extend();

        return password.Substring(start, length);
    }
}
