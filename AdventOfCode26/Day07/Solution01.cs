using System.Diagnostics;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day07;

public class Solution01
{
    public static string Solve(FileName fileName, string locationToFind)
    {
        Dictionary<string, Location> locations = File.ReadLines(fileName.Value)
            .SelectMany(ParseInputLine)
            .GroupBy(x => x.Name)
            .ToDictionary(
                x => x.Key,
                x => Build(x.Key, [..x])
            );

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
        
        ExactLocation foundLocation = locations[locationToFind].Evaluate(locations);
        return $"{foundLocation.Coordinates.Row},{foundLocation.Coordinates.Column}";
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
            
            return [between, lazy1, lazy2];
        }

        string[] offsetSplit = remaining.Split(" from ");
        string offsetRepresentation = offsetSplit[0];
        string offsetFrom = offsetSplit[1];
        
        Offset offset1 = Offset.Create(name, offsetFrom, offsetRepresentation);
        Offset offset2 = offset1.GetOpposite();
        
        return [offset1, offset2];
    }
}

public abstract class Location
{
    public abstract string Name { get; protected set; }

    public virtual bool IsEvaluated => false;

    public abstract ExactLocation Evaluate(Dictionary<string, Location> locations);

    public abstract bool CanBeEvaluated(Dictionary<string, Location> locations);

    public virtual void AdjustNames(string from, string to)
    {
        if (Name == from)
        {
            Name = to;
        }
    }

    public abstract IEnumerable<string> DependsOn();
}

[DebuggerDisplay("{Name} = {Coordinates.Row},{Coordinates.Column}")]
public class ExactLocation(string name, Coordinates coordinates) : Location
{
    public Coordinates Coordinates => coordinates;
    public override string Name { get; protected set; } = name;
    public override bool IsEvaluated => true;
    
    public static ExactLocation Create(string name, string commaSeparatedCoordinates)
    {
        string[] split = commaSeparatedCoordinates.Split(",");

        Coordinates coordinates = (
            int.Parse(split[0]),
            int.Parse(split[1])
        );
        
        return new ExactLocation(name, coordinates);
    }

    public override ExactLocation Evaluate(Dictionary<string, Location> locations) => this;

    public override bool CanBeEvaluated(Dictionary<string, Location> locations) => true;
    
    public override IEnumerable<string> DependsOn() => [];
}

[DebuggerDisplay("{Name} - either of the children")]
public class CompositeLocation(string name, List<Location> children) : Location
{
    private List<Location> Locations { get; } = children.SelectMany(x => x switch
    {
        CompositeLocation compositeLocation => compositeLocation.Locations,
        _ => [x],
    }).ToList();
    
    public override string Name { get; protected set; } = name;
    public override bool IsEvaluated => FindEvaluated() is not null;

    public override ExactLocation Evaluate(Dictionary<string, Location> locations)
    {
        Location child =
            FindEvaluated()
            ?? FindEligibleToEvaluate(locations)
            ?? throw new UnreachableException("Nesamone");

        return child.Evaluate(locations);
    }

    public override bool CanBeEvaluated(Dictionary<string, Location> locations) =>
        FindEligibleToEvaluate(locations) is not null;
    
    private Location? FindEvaluated() => Locations.FirstOrDefault(x => x.IsEvaluated);
    private Location? FindEligibleToEvaluate(Dictionary<string, Location> locations) => Locations.FirstOrDefault(x => x.CanBeEvaluated(locations));

    public override void AdjustNames(string from, string to)
    {
        base.AdjustNames(from, to);
        
        foreach (Location child in Locations)
        {
            child.AdjustNames(from, to);
        }
    }
    
    public override IEnumerable<string> DependsOn() => Locations.SelectMany(x => x.DependsOn());
}

[DebuggerDisplay("{Name} - {Diff.Row},{Diff.Column} from {OffsetFrom}")]
public class Offset(string name, string offsetFrom, Coordinates diff) : Location
{
    public override string Name { get; protected set; } = name;
    public override bool IsEvaluated => false;
    public Coordinates Diff => diff;
    public string OffsetFrom { get; private set; } = offsetFrom;
    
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

    public override ExactLocation Evaluate(Dictionary<string, Location> locations)
    {
        Coordinates origin = locations[OffsetFrom].Evaluate(locations).Coordinates;
        return new ExactLocation(Name, origin.Add(Diff));
    }

    public override bool CanBeEvaluated(Dictionary<string, Location> locations)
    {
        return locations[OffsetFrom].IsEvaluated;
    }

    public Offset GetOpposite()
    {
        return new Offset(OffsetFrom, Name, Coordinates.Origin.Subtract(Diff));
    }

    public override void AdjustNames(string from, string to)
    {
        base.AdjustNames(from, to);

        if (OffsetFrom == from)
        {
            OffsetFrom = to;
        }
    }

    public override IEnumerable<string> DependsOn() => [OffsetFrom];
}

[DebuggerDisplay("{Point1} - {Name} - {Point2}")]
public class Between(string name, string point1, string point2) : Location
{
    public override string Name { get; protected set; } = name;
    public override bool IsEvaluated => false;
    public string Point1 { get; private set; } = point1;
    public string Point2 { get; private set; } = point2;

    public static Between Create(string name, string namesSeparatedByAnd)
    {
        string[] split = namesSeparatedByAnd.Split(" and ");
        return new Between(name, split[0], split[1]);
    }

    public override ExactLocation Evaluate(Dictionary<string, Location> locations)
    {
        Coordinates coords1 = locations[Point1].Evaluate(locations).Coordinates;
        Coordinates coords2 = locations[Point2].Evaluate(locations).Coordinates;

        Coordinates sum = coords1.Add(coords2);
        
        return new ExactLocation(Name, (sum.Row / 2, sum.Column / 2));
    }

    public override bool CanBeEvaluated(Dictionary<string, Location> locations)
    {
        return locations[Point1].IsEvaluated && locations[Point2].IsEvaluated;
    }

    public override void AdjustNames(string from, string to)
    {
        base.AdjustNames(from, to);

        if (Point1 == from)
        {
            Point1 = to;
        }

        if (Point2 == from)
        {
            Point2 = to;
        }
    }

    public override IEnumerable<string> DependsOn() => [Point1, Point2];

    public bool IsPoint()
    {
        return Point1 == Point2 && Point2 == Name;
    }

    public bool IsEqual(Between other)
    {
        HashSet<string> set1 = [Name, Point1, Point2];
        HashSet<string> set2 = [other.Name, other.Point1, other.Point2];

        return !set1.Except(set2).Any();
    }

    public bool ContainsDuplicate(out (string, string) duplicate)
    {
        duplicate = default;
        
        HashSet<string> set = [Name, Point1, Point2];
        
        if (set.Count is 2)
        {
            duplicate = (set.First(), set.Last());
            return true;
        }

        return false;
    }
}

[DebuggerDisplay("{VectorOrigin} -> {VectorEnd} -> {Name}")]
public class LazyOffset(string name, string vectorOrigin, string vectorEnd) : Location
{
    public override string Name { get; protected set; } = name;
    public override bool IsEvaluated => false;

    private string VectorOrigin { get; set; } = vectorOrigin;
    private string VectorEnd { get; set; } = vectorEnd;

    public override bool CanBeEvaluated(Dictionary<string, Location> locations)
    {
        return locations[VectorOrigin].IsEvaluated && locations[VectorEnd].IsEvaluated;
    }

    public override ExactLocation Evaluate(Dictionary<string, Location> locations)
    {
        Coordinates origin = locations[VectorOrigin].Evaluate(locations).Coordinates;
        Coordinates end = locations[VectorEnd].Evaluate(locations).Coordinates;
        
        Coordinates vector = end.Subtract(origin);

        return new ExactLocation(Name, end.Add(vector));
    }

    public override void AdjustNames(string from, string to)
    {
        base.AdjustNames(from, to);

        if (VectorOrigin == from)
        {
            VectorOrigin = to;
        }

        if (VectorEnd == from)
        {
            VectorEnd = to;
        }
    }

    public override IEnumerable<string> DependsOn() => [VectorOrigin, VectorEnd];
}
