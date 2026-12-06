using System.Diagnostics;
using AdventOfCode26.Day06.Models;
using AdventOfCode26.Shared;
using DataSet = AdventOfCode26.Shared.DataSet;

namespace AdventOfCode26.Day06;

public class Solution01
{
    public static string Solve1(DataSet dataSet)
    {
        FileName fileName = dataSet switch
        {
            DataSet.TestInput => FileName.Test(6),
            DataSet.ExerciseInput => FileName.Exercise(6),
        };
        
        ElectricGrid electricGrid = new();
        foreach (string line in File.ReadLines(fileName.Value))
        {
            InputNode inputNode = new(line);
            electricGrid.AddNode(inputNode);
        }
        
        List<string> corners = electricGrid.GetCorners();
        
        string corner1 = corners[0];
        string corner2 = electricGrid.GetAdjacentCorner(corner1);
        
        int distance = electricGrid.GetDistance(corner1, corner2);

        IEnumerable<string> nodesHalfwayFromCorner1 = electricGrid.GetNodesAtDistance(corner1, distance);
        IEnumerable<string> nodesHalfwayFromCorner2 = electricGrid.GetNodesAtDistance(corner2, distance);

        return nodesHalfwayFromCorner1.Intersect(nodesHalfwayFromCorner2).First();
    }

    public static string Solve2(DataSet dataSet)
    {
        FileName fileName = dataSet switch
        {
            DataSet.TestInput => FileName.Test(6),
            DataSet.ExerciseInput => FileName.Exercise(6),
        };

        (Coordinates id1, Coordinates id2, Coordinates id3) = dataSet switch
        {
            DataSet.TestInput => (new Coordinates(11, 20), new Coordinates(10, 22), new Coordinates(12, 20)),
            DataSet.ExerciseInput => (new Coordinates(47, 30), new Coordinates(29, 59), new Coordinates(56, 35)),
        };

        Dictionary<string, Coordinates> coordinates = new()
        {
            ["1"] = id1,
            ["2"] = id2,
            ["3"] = id3,
        };

        string nodeCoordinatesToFind = dataSet switch
        {
            DataSet.TestInput => "7",
            DataSet.ExerciseInput => "2026",
        };
        
        ElectricGrid electricGrid = new();
        
        foreach (string line in File.ReadLines(fileName.Value))
        {
            InputNode inputNode = new(line);
            electricGrid.AddNode(inputNode);
        }

        foreach ((string node, int _) in electricGrid.IterateBreadthFirst(coordinates.First().Key))
        {
            electricGrid.Triangulate(coordinates, node);

            if (electricGrid.Triangulate(coordinates, nodeCoordinatesToFind))
            {
                return $"{coordinates[nodeCoordinatesToFind].Row},{coordinates[nodeCoordinatesToFind].Column}";
            }
        }

        throw new UnreachableException("Kazkas ne taip");
    }
}
