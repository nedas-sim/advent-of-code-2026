using AdventOfCode26.Shared;

namespace AdventOfCode26.Day06.Models;

public class ElectricGrid
{
    private readonly Dictionary<string, HashSet<string>> _nodeNeighbourMap = [];
    private readonly Dictionary<string, Dictionary<string, int>> _cachedDistances = [];
    
    public void AddNode(InputNode node)
    {
        foreach (string neighbour in node.Neighbours)
        {
            AddVertex(node.Value, neighbour);
            AddVertex(neighbour, node.Value);
        }
    }

    public List<string> GetCorners()
    {
        return _nodeNeighbourMap
            .Where(x => x.Value.Count is 2)
            .Select(x => x.Key)
            .ToList();
    }

    public string GetAdjacentCorner(string node)
    {
        Dictionary<string, int> distances = FindDistancesToAllNodes(node);
        List<string> corners = GetCorners();

        int distanceToOpposingCorner = distances.Select(x => x.Value).Max();

        return distances
            .Where(x => corners.Contains(x.Key))
            .Where(x => x.Value * 2 == distanceToOpposingCorner)
            .Select(x => x.Key)
            .First();
    }

    public int GetDistance(string node1, string node2)
    {
        return FindDistancesToAllNodes(node1)[node2];
    }

    public IEnumerable<string> GetNodesAtDistance(string node, int distance)
    {
        return FindDistancesToAllNodes(node)
            .Where(x => x.Value == distance)
            .Select(x => x.Key);
    }

    public IEnumerable<(string Node, int Distance)> IterateBreadthFirst(string center)
    {
        Dictionary<string, int> distances = _nodeNeighbourMap
            .Select(x => x.Key)
            .ToDictionary(x => x, x => int.MaxValue);

        distances[center] = 0;
        
        HashSet<string> frontier = [center];
        int depth = 0;

        while (frontier.Count > 0)
        {
            depth++;
            List<string> newFrontier = [];
            
            foreach (string frontierNeighbour in frontier.SelectMany(node => _nodeNeighbourMap[node]))
            {
                if (distances[frontierNeighbour] <= depth)
                {
                    continue;
                }

                yield return (frontierNeighbour, depth);

                distances[frontierNeighbour] = depth;
                newFrontier.Add(frontierNeighbour);
            }

            frontier = [.. newFrontier];
        }
    }
    
    public bool Triangulate(Dictionary<string, Coordinates> knownCoordinates, string toTriangulate)
    {
        (string node, Coordinates coordinates) = knownCoordinates.First();
        int distance = GetDistance(toTriangulate, node);
        List<Coordinates> availableCoordinates = coordinates.GetCoordinatesAtManhattanDistance(distance).ToList();
        
        if (availableCoordinates.Count < 2)
        {
            goto Evaluate;
        }

        foreach (KeyValuePair<string, Coordinates> kvp in knownCoordinates.Skip(1))
        {
            (node, coordinates) = kvp;
            distance = GetDistance(toTriangulate, node);
            
            availableCoordinates = availableCoordinates
                .Intersect(coordinates.GetCoordinatesAtManhattanDistance(distance))
                .ToList();

            if (availableCoordinates.Count < 2)
            {
                break;
            }
        }
        
        Evaluate:
        if (availableCoordinates.Count is not 1)
        {
            return false;
        }

        knownCoordinates.Add(toTriangulate, availableCoordinates.First());
        return true;
    }

    private Dictionary<string, int> FindDistancesToAllNodes(string startingNode)
    {
        if (_cachedDistances.TryGetValue(startingNode, out Dictionary<string, int>? distances))
        {
            return distances;
        }
        
        distances = IterateBreadthFirst(startingNode)
            .ToDictionary(x => x.Node, x => x.Distance);

        _cachedDistances[startingNode] = distances;

        return distances;
    }

    private void AddVertex(string node1, string node2)
    {
        HashSet<string> neighbours = 
            _nodeNeighbourMap.GetValueOrDefault(node1) ?? [];
        
        neighbours.Add(node2);
        
        _nodeNeighbourMap[node1] = neighbours;
    }
}
