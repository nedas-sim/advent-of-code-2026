using AdventOfCode26.Day04.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day04;

public class Solution02
{
    public static int Solve1(FileNameOr<List<string>> fileNameOrInputStrings)
    {
        IEnumerable<string> barcodes = fileNameOrInputStrings switch
        {
            List<string> list => list,
            FileName fileName => File.ReadAllLines(fileName.Value),
        };

        return barcodes.Select(x => new BarcodeButBetter(x))
            .Select(x => x.GetSmallestInstructionSize())
            .Sum();
    }

    public static int Solve2(FileNameOr<List<string>> fileNameOrInputStrings)
    {
        IEnumerable<string> barcodes = fileNameOrInputStrings switch
        {
            List<string> list => list,
            FileName fileName => File.ReadAllLines(fileName.Value),
        };
        
        BarcodeButBetter barcode = new(barcodes);
        
        return barcode.GetSmallestInstructionSize();
    }
}
