namespace AdventOfCode26.Day04.Models;

public class BarcodeButBetter(string barcode)
{
    public BarcodeButBetter(IEnumerable<string> barcodes)
        : this(string.Concat(barcodes))
    {

    }

    public string Value => barcode;

    public int GetSmallestInstructionSize()
    {
        for (int chunkLength = 1; chunkLength <= barcode.Length; chunkLength++)
        {
            if (Combine(chunkLength).IsPossible)
            {
                return chunkLength;
            }
        }

        return -1;
    }

    /// <summary>The barcode cut into chunks of <paramref name="chunkLength"/>; the last one may be shorter.</summary>
    public IEnumerable<char[]> Chunks(int chunkLength) => barcode.Chunk(chunkLength);

    /// <summary>Every chunk ANDed together: what instructions of this length could still print the barcode.</summary>
    public BarcodeCombination Combine(int chunkLength)
    {
        BarcodeCombination combination = new(chunkLength);

        foreach (char[] chunk in Chunks(chunkLength))
        {
            combination.ApplyChunk(chunk);
        }

        return combination;
    }
}
