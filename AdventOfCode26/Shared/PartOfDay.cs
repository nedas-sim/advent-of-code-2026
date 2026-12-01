namespace AdventOfCode26.Shared;

public closed class PartOfDay
{
    public static PartOfDay One => new Part1();
    public static PartOfDay Two => new Part2();
    
    public class Part1 : PartOfDay;
    public class Part2 : PartOfDay;
}