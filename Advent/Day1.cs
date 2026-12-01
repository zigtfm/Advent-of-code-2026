public static class Day1 {
    ///
    /// Count IDs in the list.
    ///
    public static Dictionary<int, int> countIds(List<int> input)
    {
        input.Sort();

        Dictionary<int, int> count = [];

        int n = 1;

        for (int i = 0; i < input.Count - 1; i++)
        {
            if (input[i] == input[i + 1])
            {
                n++;
            }
            else
            {
                count.Add(input[i], n);
                n = 1;
            }
        }

        if (input[input.Count - 1] == input[input.Count - 2])
        {
            count.Add(input[input.Count - 1], 1);
        }

        return count;
    }


    ///
    /// Identify the three most common IDs in the list.
    ///
    public static int SolutionA(List<int> input)
    {
        var count = countIds(input);
        var result = 1;

        var sortedCount = count
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Select(pair => result *= pair.Key)
            .ToArray();

        return result;
    }

    ///
    /// Identify the three least common IDs in the list.
    ///
    public static int SolutionB(List<int> input)
    {
        var count = countIds(input);
        var result = 1;

        var sortedCount = count
            .OrderBy(pair => pair.Value)
            .Take(3)
            .Select(pair => result *= pair.Key)
            .ToArray();

        return result;
    }
}