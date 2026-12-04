using AdventOfCode26.Day04.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day04;

public class Solution01
{
    private const string BarcodeDictionary = "roygbv";
    
    public static int Solve1(FileNameOr<List<string>> fileNameOrInputStrings)
    {
        IEnumerable<string> barcodes = fileNameOrInputStrings switch
        {
            List<string> list => list,
            FileName fileName => File.ReadAllLines(fileName.Value),
        };

        return barcodes
            .Select(x => new Barcode(x))
            .Select(x => CalculateCost(x, false))
            .Sum();
    }

    public static int Solve2(FileNameOr<List<string>> fileNameOrInputStrings)
    {
        IEnumerable<string> barcodes = fileNameOrInputStrings switch
        {
            List<string> list => list,
            FileName fileName => File.ReadAllLines(fileName.Value),
        };
        
        Barcode barcode = new(barcodes);
        
        return CalculateCost(barcode, true);
    }

    private static int CalculateCost(Barcode barcode, bool optimize)
    {
        return GeneratePossibleInstructions(barcode, optimize)
            .Where(barcode.AreInstructionsValid)
            .Select(x => x.Length)
            .First();
    }

    private static readonly List<List<string>> CachedInstructions = [];

    private static List<string> GenerateInstructionsAtLevel(int level, Barcode? barcode)
    {
        List<string> instructions = [];
        
        if (level is 0)
        {
            foreach (char barcodeEntry in BarcodeDictionary)
            {
                if (barcode is null || barcode.StartsWith(barcodeEntry.ToString()))
                {
                    instructions.Add(barcodeEntry.ToString());
                }
            }
        }
        else
        {
            foreach (char barcodeEntry in BarcodeDictionary)
            {
                foreach (string instructionPrefix in CachedInstructions[level - 1])
                {
                    if (barcode is null || barcode.StartsWith($"{instructionPrefix}{barcodeEntry}"))
                    {
                        instructions.Add($"{instructionPrefix}{barcodeEntry}");
                    }
                }
            }
        }
        
        CachedInstructions.Insert(level, instructions);
        return instructions;
    }

    private static IEnumerable<string> GeneratePossibleInstructions(Barcode barcode, bool optimize)
    {
        for (int i = 0; i < barcode.Length; i++)
        {
            Barcode? parameterForOptimization = optimize ? barcode : null;
            
            List<string> instructions = 
                CachedInstructions.ElementAtOrDefault(i) 
                ?? GenerateInstructionsAtLevel(i, parameterForOptimization);

            foreach (string instruction in instructions)
            {
                yield return instruction;
            }
        }
    }
}
