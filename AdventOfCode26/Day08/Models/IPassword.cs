namespace AdventOfCode26.Day08.Models;

public interface IPassword
{
    long Length { get; }
    void Extend();
    string Substring(long start, int length);
}
