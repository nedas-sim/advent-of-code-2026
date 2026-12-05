using System.Diagnostics;
using AdventOfCode26.Day05.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day05;

public static class Helpers
{
    public static List<IOperation> ReadOperations(FileNameOr<string> fileNameOrTextInput)
    {
        string input = fileNameOrTextInput switch
        {
            string rawInput => rawInput,
            FileName fileName => File.ReadAllText(fileName.Value),
        };
        
        return Parse(input);
    }
    
    public static IEnumerable<IOperation[]> IterateOperationCombinations(List<IOperation> operations)
    {
        foreach ((IOperation o1, IOperation o2, IOperation o3) in operations.Cartesian(operations, operations))
        {
            yield return [o1, o2, o3];
        }
    }
    
    private static List<IOperation> Parse(ReadOnlySpan<char> input)
    {
        MemoryExtensions.SpanSplitEnumerator<char> operationEnumerable = input.Split(' ');

        List<IOperation> ops = [];

        foreach (Range operationRange in operationEnumerable)
        {
            ReadOnlySpan<char> opRepresentation = input[operationRange];

            IOperation op = opRepresentation[1 .. ^1] switch
            {
                [.."bksp"] => new Backspace(),
                [.."oct"] => new Octal(),
                [char before, .."->", char after] => new Replace(before, after),
                ['/', char divisor] => new Divide(divisor - '0'),
                ['*', char multiplier] => new Multiply(multiplier - '0'),
                [char singleDigit] => new Append(singleDigit - '0'),
                _ => throw new UnreachableException("Negali buti"),
            };
            
            ops.Add(op);
        }
        
        return ops;
    }
}
