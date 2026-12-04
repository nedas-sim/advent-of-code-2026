namespace AdventOfCode26.Day04.Models;

[Flags]
public enum BarcodeValue
{
    Red     = 1 << 0,
    Orange  = 1 << 1,
    Yellow  = 1 << 2,
    Green   = 1 << 3,
    Blue    = 1 << 4,
    Violet  = 1 << 5,
}

public static class BarcodeValueExtensions
{
    extension(BarcodeValue)
    {
        public static BarcodeValue MaxValue => (BarcodeValue)((1 << 6) - 1);
    }
}
