namespace AdventOfCode26.Shared;

public record struct None;

public union Option<T>(T, None)
{
    public static Option<T> Some(T value) => value;
    public static Option<T> None => new None();
}
