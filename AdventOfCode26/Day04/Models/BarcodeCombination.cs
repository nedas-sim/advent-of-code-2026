using System.Diagnostics;

namespace AdventOfCode26.Day04.Models;

public class BarcodeCombination
{
    private readonly BarcodeValue[] _possibleValues;

    public BarcodeCombination(int length)
    {
        _possibleValues = new BarcodeValue[length];
        Array.Fill(_possibleValues, BarcodeValue.MaxValue);
    }

    /// <summary>The colours each instruction position can still take, one flag set per position.</summary>
    public IReadOnlyList<BarcodeValue> PossibleValues => _possibleValues;

    public bool IsPossible => _possibleValues.All(x => x > 0);

    public void ApplyChunk(char[] chunk)
    {
        for (int index = 0; index < _possibleValues.Length; index++)
        {
            char valueInChunk = index < chunk.Length ? chunk[index] : '?';

            _possibleValues[index] &= valueInChunk switch
            {
                'r' => BarcodeValue.Red,
                'o' => BarcodeValue.Orange,
                'y' => BarcodeValue.Yellow,
                'g' => BarcodeValue.Green,
                'b' => BarcodeValue.Blue,
                'v' => BarcodeValue.Violet,
                '?' => BarcodeValue.MaxValue,
                _ => throw new UnreachableException($"Negali taip buti, '{valueInChunk}' is illegal"),
            };
        }
    }
}
