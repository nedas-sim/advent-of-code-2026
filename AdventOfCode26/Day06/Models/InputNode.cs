namespace AdventOfCode26.Day06.Models;

public class InputNode
{
    public string Value { get; }
    public string[] Neighbours { get; }
    
    public InputNode(string inputLine)
    {
        string[] splitByDash = inputLine.Split('-');
        
        Value = splitByDash[0];
        Neighbours = splitByDash[1].Split(',');
    }
}
