namespace AdventOfCode26.Day04.Models;

public class Barcode(string barcode)
{
    public Barcode(IEnumerable<string> barcodes)
        : this(string.Concat(barcodes))
    {
        
    }
    
    public int Length => barcode.Length;
    
    public bool AreInstructionsValid(string instructions)
    {
        int instructionIndex = 0;
        
        foreach (char barcodeEntry in barcode)
        {
            char instructionEntry = instructions[instructionIndex];

            if (barcodeEntry is not '?' && barcodeEntry != instructionEntry)
            {
                return false;
            }

            instructionIndex++;
            instructionIndex %= instructions.Length;
        }
        
        return true;
    }

    public bool StartsWith(string instructions)
    {
        return instructions.Index().All(x => barcode[x.Index] is '?' || barcode[x.Index] == x.Item);
    }
}
