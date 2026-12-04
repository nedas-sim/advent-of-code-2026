namespace AdventOfCode26.Day04.Models;

public class BarcodeButBetter(string barcode)
{
    public BarcodeButBetter(IEnumerable<string> barcodes)
        : this(string.Concat(barcodes))
    {

    }

    public int GetSmallestInstructionSize()
    {
        for (int chunkLength = 1; chunkLength <= barcode.Length; chunkLength++)
        {
            IEnumerable<char[]> chunks = barcode.Chunk(chunkLength);
            BarcodeCombination combination = new(chunkLength);

            foreach (char[] chunk in chunks)
            {
                combination.ApplyChunk(chunk);
            }

            if (combination.IsPossible)
            {
                return chunkLength;
            }
        }

        return -1;
    }
}