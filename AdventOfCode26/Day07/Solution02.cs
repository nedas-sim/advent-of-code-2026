using AdventOfCode26.Shared;

namespace AdventOfCode26.Day07;

public class Solution02
{
    public static void Start() => Solve(FileName.Exercise(7), "X");
    
    public static string Solve(FileName fileName, string locationToFind)
    {
        List<Location> inputLines = File.ReadLines(fileName.Value)
            .SelectMany(ParseInputLine)
            .ToList();

        inputLines = Reduce(inputLines);
        
        Dictionary<string, Location> locations = inputLines
            .GroupBy(x => x.Name)
            .ToDictionary(
                x => x.Key,
                x => Build(x.Key, [..x])
            );

        while (
            Reduce(locations, inputLines, FindDuplicateOffsets(inputLines)) |
            Reduce(locations, inputLines, FindDuplicateBetweens(inputLines))
            )
        {
            
        }

        GetEvaluationPriorityStack(locations, locationToFind);
        
        int stage0 = locations.Count(x => x.Value.IsEvaluated);
        int stage1 = SolveStart(locations, locationToFind);
        
        
        return "";
    }
    
    private static Stack<Location> GetEvaluationPriorityStack(
        Dictionary<string, Location> locations,
        string locationToFind
    )
    {
        Stack<Location> evaluationPriorityStack = [];

        List<Location> frontier = [locations[locationToFind]];

        while (frontier.Count > 0)
        {
            List<Location> nextFrontier = [];
            
            foreach (Location location in frontier.Where(x => !evaluationPriorityStack.Contains(x)))
            {
                evaluationPriorityStack.Push(location);

                if (!location.IsEvaluated)
                {
                    nextFrontier.AddRange(collection: location.DependsOn().Select(x => locations[x]));
                }
            }

            frontier = [.. nextFrontier];
        }

        return evaluationPriorityStack;
    }

    private static List<Location> Reduce(List<Location> inputLines)
    {
        Dictionary<string, List<string>> aaa = FindDuplicateBetweens(inputLines)
            .GroupBy(x => x.Item1)
            .ToDictionary(x => x.Key, x => x.Select(a => a.Item2).ToList());

        foreach ((string to, List<string> froms) in aaa)
        {
            froms.ForEach(from =>
            {
                inputLines.ForEach(inputLine =>
                {
                    inputLine.AdjustNames(from, to);
                });

                inputLines.RemoveAll(inputLine => inputLine.Name == from);
            });
        }

        inputLines = inputLines.Where(x => x switch
        {
            Between between => !between.IsPoint(),
            _ => true,
        }).ToList();
        
        return inputLines;
    }

    private static bool Reduce(
        Dictionary<string, Location> locations,
        List<Location> inputLines,
        IEnumerable<(string, string)> replaces
    )
    {
        bool reduced = false;
        
        foreach ((string, string) pair in replaces)
        {
            if (!locations.ContainsKey(pair.Item1) || !locations.ContainsKey(pair.Item2))
            {
                continue;
            }

            reduced = true;

            foreach (Location location in locations.Values)
            {
                location.AdjustNames(pair.Item1, pair.Item2);
            }
            
            Location loc1 = locations[pair.Item1];
            Location loc2 = locations[pair.Item2];

            locations.Remove(pair.Item1);
            locations.Remove(pair.Item2);

            _ = inputLines.Contains(loc1) && inputLines.Remove(loc1);
            _ = inputLines.Contains(loc2) && inputLines.Remove(loc2);
            
            Location newLoc = Build(pair.Item2, [loc1, loc2]);
            locations[newLoc.Name] = newLoc;
        }

        return reduced;
    }

    private static IEnumerable<(string, string)> FindDuplicateBetweens(List<Location> inputLines)
    {
        List<(Between, Between)> sameLocationRefs = [];
        
        foreach ((Location item1, Location item2) in inputLines.Cartesian(inputLines))
        {
            if (item1 == item2)
            {
                continue;
            }

            if (item1 is not Between between1 || item2 is not Between between2)
            {
                continue;
            }

            IEnumerable<string> names =
                [between1.Name, between1.Point1, between1.Point2, between2.Name, between2.Point1, between2.Point2];

            if (names.Distinct().Count() is 4)
            {
                sameLocationRefs.Add((between1, between2));
            }
        }

        foreach ((Between between1, Between between2) in sameLocationRefs)
        {
            if (between1.IsPoint() || between2.IsPoint() || between1.IsEqual(between2))
            {
                continue;
            }

            if (between1.ContainsDuplicate(out (string, string) duplicate1))
            {
                yield return duplicate1;
                continue;
            }
            
            if (between2.ContainsDuplicate(out (string, string) duplicate2))
            {
                yield return duplicate2;
                continue;
            }
            
            IEnumerable<string> names =
                [between1.Name, between1.Point1, between1.Point2, between2.Name, between2.Point1, between2.Point2];

            string[] duplicateNames = names
                .GroupBy(x => x)
                .Where(x => x.Count() is 1)
                .Select(x => x.Key)
                .ToArray();

            if (duplicateNames.Length == 2)
            {
                yield return (duplicateNames[0], duplicateNames[1]);
            }
        }
    }

    private static IEnumerable<(string, string)> FindDuplicateOffsets(List<Location> inputLines)
    {
        List<(Offset, Offset)> sameLocationRefs = [];
        
        foreach ((Location item1, Location item2) in inputLines.Cartesian(inputLines))
        {
            if (item1 == item2)
            {
                continue;
            }

            if (item1 is not Offset offset1 || item2 is not Offset offset2)
            {
                continue;
            }

            if (Coordinates.Origin.Subtract(offset1.Diff) != offset2.Diff)
            {
                continue;
            }

            if (offset1.Name == offset2.OffsetFrom && offset1.OffsetFrom == offset2.Name)
            {
                continue;
            }

            sameLocationRefs.Add((offset1, offset2));
        }

        foreach ((Offset item1, Offset item2) in sameLocationRefs)
        {
            (Offset offset1, Offset offset2) = item1.OffsetFrom != item2.Name
                ? (item2, item1)
                : (item1, item2);

            (string name1, string name2) = (offset1.Name, offset2.OffsetFrom);

            if (name1 == name2)
            {
                continue;
            }
            
            yield return (name1, name2);
        }
    }

    private static int SolveStart(Dictionary<string, Location> locations, string locationToFind)
    {
        int before = int.MinValue; 
        int after = int.MaxValue;
        
        while (!locations[locationToFind].IsEvaluated && before != after)
        {
            before = locations.Count(x => x.Value.IsEvaluated);
            
            foreach (Location location in locations.Values)
            {
                if (!location.IsEvaluated && location.CanBeEvaluated(locations))
                {
                    locations[location.Name] = location.Evaluate(locations);
                }
            }
            
            after = locations.Count(x => x.Value.IsEvaluated);
        }

        return after;
    }
    
    private static Location Build(string name, List<Location> locations)
    {
        if (locations is [Location single])
        {
            return single;
        }

        Location? evaluated = locations.FirstOrDefault(x => x.IsEvaluated);
        return evaluated ?? new CompositeLocation(name, locations);
    }
    
    private static Location[] ParseInputLine(string line)
    {
        string[] split = line.Split(" is ");
        string name = split[0];
        string remaining = split[1];

        if (remaining.StartsWith("at "))
        {
            string commaSeparatedCoordinates = remaining["at ".Length ..];
            return [ExactLocation.Create(name, commaSeparatedCoordinates)];
        }

        if (remaining.StartsWith("between "))
        {
            string namesSeparatedByAnd = remaining["between ".Length..];
            
            Between between = Between.Create(name, namesSeparatedByAnd);
            LazyOffset lazy1 = new(between.Point1, between.Point2, between.Name);
            LazyOffset lazy2 = new(between.Point2, between.Point1, between.Name);
            
            return [
                between
                , lazy1
                , lazy2
            ];
        }

        string[] offsetSplit = remaining.Split(" from ");
        string offsetRepresentation = offsetSplit[0];
        string offsetFrom = offsetSplit[1];
        
        Offset offset1 = Offset.Create(name, offsetFrom, offsetRepresentation);
        Offset offset2 = offset1.GetOpposite();
        
        return [
            offset1
            , offset2
        ];
    }
}
