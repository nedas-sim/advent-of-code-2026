using AdventOfCode26.Day04.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day04;

public class Solution02
{
    public static int Solve1(FileNameOr<List<string>> fileNameOrInputStrings) =>
        ReadBarcodes(fileNameOrInputStrings, PartOfDay.One)
            .Sum(SmallestInstructionSize);

    public static int Solve2(FileNameOr<List<string>> fileNameOrInputStrings) =>
        SmallestInstructionSize(ReadBarcodes(fileNameOrInputStrings, PartOfDay.Two).Single());

    /// <summary>Part 1: one barcode per line. Part 2: every line joined into one barcode.</summary>
    public static IReadOnlyList<BarcodeButBetter> ReadBarcodes(
        FileNameOr<List<string>> fileNameOrInputStrings, PartOfDay partOfDay)
    {
        IEnumerable<string> lines = fileNameOrInputStrings switch
        {
            List<string> list => list,
            FileName fileName => File.ReadAllLines(fileName.Value),
        };

        return partOfDay switch
        {
            PartOfDay.Part1 => lines.Select(x => new BarcodeButBetter(x)).ToList(),
            PartOfDay.Part2 => [new BarcodeButBetter(lines)],
        };
    }

    /// <summary>The attempt at one instruction length: the barcode's chunks ANDed column by column.</summary>
    public static BarcodeCombination TryLength(BarcodeButBetter barcode, int chunkLength) =>
        barcode.Combine(chunkLength);

    /// <summary>The first instruction length whose combination leaves every position a colour.</summary>
    public static int SmallestInstructionSize(BarcodeButBetter barcode) =>
        barcode.GetSmallestInstructionSize();
}
