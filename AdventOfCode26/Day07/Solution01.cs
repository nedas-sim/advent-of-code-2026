using AdventOfCode26.Shared;

namespace AdventOfCode26.Day07;

public class Solution01
{
    public static string Solve(FileName fileName, string locationToFind)
    {
        Dictionary<string, ILocation> locations = File.ReadLines(fileName.Value)
            .Select(ParseInputLine)
            .GroupBy(x => x.Name)
            .ToDictionary(
                x => x.Key,
                x => Build(x.Key, [..x])
            );
        
        Stack<ILocation> evaluationOrder = GetEvaluationPriorityStack(locations, locationToFind);

        foreach (ILocation locationToEvaluate in evaluationOrder)
        {
            locations[locationToEvaluate.Name] = locationToEvaluate.Evaluate(locations);
        }
        
        IExactLocation foundLocation = locations[locationToFind].Evaluate(locations);

        return $"{foundLocation.Coordinates.Row},{foundLocation.Coordinates.Column}";
    }

    private static ILocation Build(string name, List<ILocation> locations)
    {
        if (locations is [ILocation single])
        {
            return single;
        }
        
        return new CompositeLocation(name, locations);
    }

    private static Stack<ILocation> GetEvaluationPriorityStack(
        Dictionary<string, ILocation> locations,
        string locationToFind
    )
    {
        Stack<ILocation> evaluationPriorityStack = [];

        List<ILocation> frontier = [locations[locationToFind]];

        while (frontier.Count > 0)
        {
            List<ILocation> nextFrontier = [];
            
            foreach (ILocation location in frontier.Where(x => !x.IsEvaluated))
            {
                evaluationPriorityStack.Push(location);
                nextFrontier.AddRange(collection: location.DependsOn.Select(x => locations[x]));
            }

            frontier = [.. nextFrontier];
        }

        return evaluationPriorityStack;
    }

    private static ILocation ParseInputLine(string line)
    {
        string[] split = line.Split(" is ");
        string name = split[0];
        string remaining = split[1];

        if (remaining.StartsWith("at "))
        {
            string commaSeparatedCoordinates = remaining["at ".Length ..];
            return ExactLocation.Create(name, commaSeparatedCoordinates);
        }

        if (remaining.StartsWith("between "))
        {
            string namesSeparatedByAnd = remaining["between ".Length..];
            return Between.Create(name, namesSeparatedByAnd);
        }

        string[] offsetSplit = remaining.Split(" from ");
        string offsetRepresentation = offsetSplit[0];
        string offsetFrom = offsetSplit[1];
        
        return Offset.Create(name, offsetFrom, offsetRepresentation);
    }
}

public interface ILocation
{
    string Name { get; }
    IEnumerable<string> DependsOn { get; }
    bool IsEvaluated { get; }

    IExactLocation Evaluate(Dictionary<string, ILocation> locations);
}

public interface IExactLocation : ILocation
{
    Coordinates Coordinates { get; }
}

public record CompositeLocation(string Name, List<ILocation> Children) : ILocation
{
    public IEnumerable<string> DependsOn => Children.Select(x => x.Name);

    public bool IsEvaluated => FindEvaluated() is not null;

    public IExactLocation Evaluate(Dictionary<string, ILocation> locations)
    {
        return (FindEvaluated() ?? Children.First()).Evaluate(locations);
    }
    
    private ILocation? FindEvaluated() => Children.FirstOrDefault(x => x.IsEvaluated);
}

public record ExactLocation(string Name, Coordinates Coordinates) : IExactLocation
{
    public static ExactLocation Create(string name, string commaSeparatedCoordinates)
    {
        string[] split = commaSeparatedCoordinates.Split(",");

        Coordinates coordinates = (
            int.Parse(split[0]),
            int.Parse(split[1])
        );
        
        return new ExactLocation(name, coordinates);
    }

    public IEnumerable<string> DependsOn => [];

    public bool IsEvaluated => true;

    public IExactLocation Evaluate(Dictionary<string, ILocation> locations) => this;
}

public record Offset(string Name, string OffsetFrom, Coordinates Diff) : ILocation
{
    public static Offset Create(
        string name,
        string offsetFrom,
        string offsetRepresentation
    )
    {
        int[] diff = offsetRepresentation
            .Split(',')
            .Select(int.Parse)
            .ToArray();

        return new Offset(name, offsetFrom, (diff[0], diff[1]));
    }

    public IEnumerable<string> DependsOn => [OffsetFrom];

    public bool IsEvaluated => false;

    public IExactLocation Evaluate(Dictionary<string, ILocation> locations)
    {
        Coordinates offsetFrom = locations[OffsetFrom].Evaluate(locations).Coordinates;
        return new ExactLocation(Name, offsetFrom.Add(Diff));
    }
}

public record Between(string Name, string Point1, string Point2) : ILocation
{
    public static Between Create(string name, string namesSeparatedByAnd)
    {
        string[] split = namesSeparatedByAnd.Split(" and ");
        return new Between(name, split[0], split[1]);
    }

    public IEnumerable<string> DependsOn => [Point1, Point2];

    public bool IsEvaluated => false;

    public IExactLocation Evaluate(Dictionary<string, ILocation> locations)
    {
        Coordinates point1 = locations[Point1].Evaluate(locations).Coordinates;
        Coordinates point2 = locations[Point2].Evaluate(locations).Coordinates;

        Coordinates sum = point1.Add(point2);
        
        return new ExactLocation(Name, (sum.Row / 2, sum.Column / 2));
    }
}
