using System.Diagnostics;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public static class Day5
{
    // [/3][*9] [1->9][*6][bksp][oct][3][0->9][6]

    public static int SimulateInt(int value, int instruction)
    {
        if (value == 0)
        {
            switch (instruction)
            {
                case 7: // [3]
                    return 3;

                case 8: // [0->9]
                    return 9;

                case 9: // [6]
                    return 6;

                default:
                    return 0;
            }
        }
        switch (instruction)
        { // 2, 3, 6, 9
            case 0: // empty
                throw new UnreachableException();

            case 1: // [/3]
                return value / 3;

            case 2: // [*9]
                return value * 9;

            case 3: // [1->9]
                return IntReplace(value, 1, 9);

            case 4: // [*6]
                return value * 6;

            case 5: // [bksp]
                return value / 10;

            case 6: // [oct]
                return ToOctal(value);

            case 7: // [3]
                return value * 10 + 3;

            case 8: // [0->9]
                return IntReplace(value, 0, 9);

            case 9: // [6]
                return value * 10 + 6;

            default:
                throw new UnreachableException();
        }
    }

    static int IntLen(int number) => number switch
    {
        < 10 => 1,
        < 100 => 2,
        < 1000 => 3,
        < 10000 => 4,
        _ => 5
    };

    static int IntReplace(int number, int from, int to)
    {
        var diff = to - from;
        for (int i = 0; i < IntLen(number); i++)
        {
            var order = (int)Math.Pow(10, i);
            var digit = (number / order) % 10;

            if (digit == from)
            {
                number += diff * order;
            }
        }
        return number;
    }

    public static int ToOctal(int value)
    {
        int result = 0;
        int multiplier = 1;

        while (value > 0)
        {
            result += (value & 7) * multiplier;
            value >>= 3;
            multiplier *= 10;
        }

        return result;
    }

    public static int ToDecim(int value)
    {
        int result = 0;
        int shift = 0;

        while (value > 0)
        {
            // Extract the last base-10 digit and shift it by 3 bits (multiplying by 8^n)
            result += (value % 10) << shift;
            value /= 10;
            shift += 3;
        }

        return result;
    }


    public static int SolutionA(string _input)
    {
        // [/3] [*9] [1->9] [*6] [bksp] [oct] [3] [0->9] [6]

        int choices = 10;
        int amount  = 3;
        int combinations = (int)Math.Pow(choices, 3);

        var values = new HashSet<int>();

        // Iterate trouhg every combination
        for (int n = 0; n < combinations; n++)
        {
            int value = 0;
            int t = n;
            for (int i = 0; i < amount; i++)
            {
                if (t % choices == 0) { continue; }

                value = SimulateInt(value, t % choices);
                //Console.WriteLine($"{i} | {t % choices} : { value }");
                t /= choices;
            }

            values.Add(value);
            //Console.WriteLine($"--------------");
        }

        return values.Sum();
    }


    public static int SolutionBEasy(string _input)
    {
        var values = new HashSet<int> { 0 };
        var que    = new Queue  <int> (   );

        que.Enqueue(0);

        while (que.Count > 0)
        {
            var value = que.Dequeue();

            for (int inst = 1; inst < 10; inst++)
            {
                var newValue = SimulateInt(value, inst);

                if (newValue <= 9999
                &&  values.Add(newValue))
                {
                    que.Enqueue(newValue);
                }
            }
        }

        return values.Sum();
    }





    public static int SolutionB(string _input)
    {
        HashSet<int> possibleValues = [0];

        var iter = 0;
        var lastLen = 0;

        List<string> log = possibleValues.Select(s => s.ToString()).ToList();

        while (true)
        {
            iter++;
            if (lastLen == possibleValues.Count)
            {
                break;
            }
            lastLen = possibleValues.Count;

            for (int n = 9999; n >= 1; n--)
            {
                if (possibleValues.Contains(n))
                {
                    // Console.WriteLine($"Skipping {n} ");
                    continue;
                }
                // Check ends on 6 / 3
                if (n % 10 == 3
                || n % 10 == 6)
                {
                    var result = n / 10;
                    if (possibleValues.Contains(result))
                    {
                        // log.Add($"[63x1] {n} \t| {iter}");
                        possibleValues.Add(n);
                        continue;
                    }
                }

                // Check backspace
                // Single
                if (n <= 999)
                {
                    var added = false;
                    for (int i = n * 10; i <= n * 10 + 9; i++)
                    {
                        if (possibleValues.Contains(i))
                        {
                            // log.Add($"[bksp] {n} \t| {iter}");
                            possibleValues.Add(n);
                            added = true;
                            break;
                        }
                    }
                    if (added) { continue; }
                }

                // Check prod of 6 / 9
                if (n % 6 == 0)
                {
                    if (possibleValues.Contains(n / 6))
                    {
                        // log.Add($"[ *6 ] {n} \t| {iter}");
                        possibleValues.Add(n);
                        continue;
                    }
                }

                if (n % 9 == 0)
                {
                    if (possibleValues.Contains(n / 9))
                    {
                        // log.Add($"[ *9 ] {n} \t| {iter}");
                        possibleValues.Add(n);
                        continue;
                    }
                }

                // Check [/3]
                if ((n * 3) <= 9999)
                {
                    var found = false;
                    for (int prod3 = n * 3; prod3 <= n * 3 + 2; prod3++)
                    {
                        if (possibleValues.Contains(prod3))
                        {
                            // log.Add($"[ /3 ] {n} \t| {iter}");
                            possibleValues.Add(n);
                            found = true;
                            break;
                        }
                    }
                    if (found) { continue; }
                }

                // Check Octal
                var isOctal = true;
                for (int i = 0; i < IntLen(n); i++)
                {
                    var order = (int)Math.Pow(10, i);
                    var digit = (n / order) % 10;

                    if (digit == 8
                    || digit == 9)
                    {
                        isOctal = false;
                        break;
                    }
                }

                if (isOctal
                && possibleValues.Contains(ToDecim(n)))
                {
                    // log.Add($"[octl] {n} \t| {iter}");
                    possibleValues.Add(n);
                    continue;
                }
            }

            foreach (var value in possibleValues.ToList())
            {
                possibleValues.Add(IntReplace(value, 1, 9));
                possibleValues.Add(IntReplace(value, 0, 9));
            }
        }

        // File.WriteAllText("Output.log", string.Join("\n", log));

        return possibleValues.Sum();
    }
}
