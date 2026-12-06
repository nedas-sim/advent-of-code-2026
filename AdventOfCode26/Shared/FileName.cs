namespace AdventOfCode26.Shared;

public record FileName(string Value)
{
    public static FileName Exercise(int day) => day switch
    {
        < 10 => new FileName($"exercise0{day}.txt"),
        _ => new FileName($"exercise{day}.txt"),
    };
    
    public static FileName Test(int day) => day switch
    {
        < 10 => new FileName($"test0{day}.txt"),
        _ => new FileName($"test{day}.txt"),
    };
}

public union FileNameOr<T>(T, FileName);
