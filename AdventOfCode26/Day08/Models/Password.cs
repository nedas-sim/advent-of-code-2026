namespace AdventOfCode26.Day08.Models;

public class Password(string seed, long passwordStartIndex) : IPassword
{
    private List<char> BeginningLetters { get; } = [.. seed];
    private int ExtensionPointer { get; set; } = 0;
    private int ExtensionLength { get; set; } = 1;

    private List<char> WindowOfInterest { get; } = [];
    private long WindowOfInterestStartingIndex { get; set; } = 0;

    public long Length { get; private set; } = seed.Length;

    public void Extend()
    {
        AddToBeginningLetters();
        AddToWindowOfInterest();
        
        Length += ExtensionLength;

        ExtensionPointer++;
        ExtensionLength++;
    }

    private void AddToWindowOfInterest()
    {
        if (Length + ExtensionLength < passwordStartIndex)
        {
            return;
        }

        if (WindowOfInterest.Count is 0)
        {
            WindowOfInterestStartingIndex = Length;
        }

        List<char> added = BeginningLetters[ExtensionPointer .. (ExtensionPointer + ExtensionLength)];
        added.Reverse();

        WindowOfInterest.AddRange(added);
    }

    private void AddToBeginningLetters()
    {
        if (int.MaxValue - ExtensionLength < Length)
        {
            return;
        }
        
        List<char> lettersToCopy = BeginningLetters[ExtensionPointer .. (ExtensionPointer + ExtensionLength)];
        lettersToCopy.Reverse();
        
        BeginningLetters.AddRange(lettersToCopy);
    }

    public string Substring(long start, int length)
    {
        int startIndexInWindow = (int)(start - WindowOfInterestStartingIndex);
        return string.Concat(WindowOfInterest[startIndexInWindow .. (startIndexInWindow + length)]);
    }
}
