 using System.Diagnostics;
using System.IO.Pipelines;

public static class Day4
{
    public static int Int(char x) => x switch
    {
        '?' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        'r' => 6,
        _ => throw new UnreachableException(),
    };


    public static bool ChunkBitwise(string input, int chunkSize)
    {
        var padding = input.Length - input.Length % chunkSize + chunkSize;

        ReadOnlySpan<char> span = input
            .PadRight(padding, '\0')
            .AsSpan();

        char[] acc = span.Slice(0, chunkSize).ToArray();

        for (int i = chunkSize; i < span.Length; i += chunkSize)
        {
            ReadOnlySpan<char> chk = span.Slice(i, chunkSize);

            // Debugger.Break();
            // Bitwise or

            for (int j = 0; j < acc.Length; j++)
            {
                if (acc[j] == '\0'
                ||  chk[j] == '\0'
                ||  acc[j] == chk[j])
                {
                    acc[j] = (char)(acc[j] | chk[j]);
                }
                else
                {
                    // Console.WriteLine("Exited : false");
                    return false;
                }
            }

        }

        // Console.WriteLine("Exited : true");
        return true;
    }


    public static bool IsZero(char[] chars)
    {
        return !chars.AsSpan().ContainsAnyExcept('\0');
    }

    public static bool IsZero(string chars)
    {
        return !chars.AsSpan().ContainsAnyExcept('\0');
    }

    public static char[] BitwiseAndString(ReadOnlySpan<char> s1, ReadOnlySpan<char> s2)
    {
        char[] result = new char[s1.Length];

        for (int i = 0; i < s1.Length; i++)
        {
            result[i] = (char)(s1[i] & s2[i]);
        }

        return result;
    }

    public static int SolveBarcode(string input)
    {
        int maxLength = input.Length;

        if (IsZero(input))
        {
            return 1;
        }

        for (int length = 1; length < maxLength; length++)
        {
            if (ChunkBitwise(input, length))
            {
                return length;
            }
        }

        // Console.WriteLine("Reached max");
        return maxLength;
    }


    public static int SolutionA(string _input)
    {
        _input = _input.Replace('?', '\0');
        string[] input = _input.TrimEnd().Split("\n");

        var sum = 0;

        foreach (var barcode in input)
        {
            var result = SolveBarcode(barcode);

            // Console.WriteLine(result);
            sum += result;
        }

        return sum;
    }

    public static int SolutionB(string _input)
    {
        _input = _input.Replace('?', '\0');
        _input = _input.Replace("\n", "");
        string input = _input.TrimEnd();
        return SolveBarcode(input);
    }
}