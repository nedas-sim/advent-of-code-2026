using AdventOfCode26.Day05.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day05;

public class Solution01
{
    public static long Solve1(FileNameOr<string> fileNameOrTextInput)
    {
        List<IOperation> operations = Helpers.ReadOperations(fileNameOrTextInput);
        operations.Add(new NoOp());
        
        return Helpers.IterateOperationCombinations(operations)
            .Select(ApplyOperations)
            .Distinct()
            .Sum();
    }

    public static long Solve2(FileNameOr<string> fileNameOrTextInput)
    {
        List<IOperation> operations = Helpers.ReadOperations(fileNameOrTextInput);

        return GetReachableNumbers(operations).Sum();
    }

    private static HashSet<long> GetReachableNumbers(List<IOperation> operations)
    {
        const long reachCeiling = 10_000;
        
        HashSet<long> visited = [0L];
        
        HashSet<long> currentlyVisiting = [0L];

        while (currentlyVisiting.Count > 0)
        {
            HashSet<long> toVisit = [];

            foreach ((long preOpValue, IOperation operation) in currentlyVisiting.Cartesian(operations))
            {
                long postOpValue = operation.Transform(preOpValue);

                if (postOpValue < reachCeiling && visited.Add(postOpValue))
                {
                    toVisit.Add(postOpValue);
                }
            }

            currentlyVisiting = [.. toVisit];
        }

        return visited;
    }

    private static long ApplyOperations(params IEnumerable<IOperation> ops)
    {
        return ops.Aggregate(0L, (acc, op) => op.Transform(acc));
    }
}
