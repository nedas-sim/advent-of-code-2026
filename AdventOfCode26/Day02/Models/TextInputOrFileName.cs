namespace AdventOfCode26.Day02.Models;

public union TextInputOrFileName(string, FileName);

public record FileName(string Value)
{
    public static FileName Exercise => new("exercise02.txt");
}