namespace AdventOfCode26.Day05.Models;

public interface IOperation
{
    long Transform(long value);
}

public record NoOp : IOperation
{
    public long Transform(long value) => value;
}

public record Append(long Number) : IOperation
{
    public long Transform(long value) => value * 10 + Number;
}

public record Multiply(long Number) : IOperation
{
    public long Transform(long value) => Number * value;
}

public record Divide(long Number) : IOperation
{
    public long Transform(long value) => value / Number;
}

public record Replace(char Before, char After) : IOperation
{
    public long Transform(long value) =>
        long.Parse(value.ToString().Replace(Before.ToString(), After.ToString()));
}

public record Octal : IOperation
{
    public long Transform(long value)
    {
        long result = 0;
        long multiple = 1;
        
        while (value > 0)
        {
            long suffix = value % 8;
            result += suffix * multiple;
            multiple *= 10;
            value /= 8;
        }

        return result;
    }
}

public record Backspace : IOperation
{
    public long Transform(long value) => value / 10;
}
