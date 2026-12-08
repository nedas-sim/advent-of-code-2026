namespace AdventOfCode26.Day08.Models;

/// <summary>
/// Used for debugging purposes, to see whether the copied part of
/// the entire password is within int32 range.
/// Seeing that it is led to a solution where majority of the entire password can be dismissed.
/// Implements <see cref="IPassword"/> for the main algorithm to run same steps as actual solution.
/// </summary>
public class PasswordLengthDiagnoser(string seed) : IPassword
{
    public long Length { get; private set; } = seed.Length;
    private int BeginningLength { get; set; } = 1;
    private int ExtensionLength { get; set; } = 1;
    
    public void Extend()
    {
        BeginningLength += 2;
        Length += ExtensionLength;
        ExtensionLength++;
    }

    public string Substring(long start, int length) => "";
}
