namespace AdventOfCode26.Shared;

public record FileName(string Value)
{
    public static FileName Exercise(int day) => day switch
    {
        < 10 => new FileName($"exercise0{day}.txt"),
        _ => new FileName($"exercise{day}.txt"),
    };
}

public union TextInputOrFileName(string, FileName);

public union FileNameOr<T>(T, FileName);
