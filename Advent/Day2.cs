using System.Collections.Frozen;
using System.Diagnostics;

public static class Day2 {
	////
	/// roygbv ...
	///
	/// obbvb  = 16

	/// r -> r = 6
	/// r -> v = 5
	/// r -> b = 4
	/// r -> g = 3
	/// r -> y = 2
	/// r -> o = 1


	public static int Int(char x) => x switch
	{
		'o' => 1,
		'y' => 2,
		'g' => 3,
		'b' => 4,
		'v' => 5,
		'r' => 6, // 0
		_ => throw new UnreachableException(),
	};


 	static int Distance(char x, char y)
	{
		int diff = Int(y) - Int(x);

		if (diff < 0)
		{
			return 6 + diff;
		}
		else if (diff == 0)
		{
			return 6;
		}
		else
		{
			return diff;
		}
	}

	///
	/// -1 -> +5
	/// +1 -> +1
	///
	/// (x + 6) % 6
	/// (1 + 6) % 6 = 7 % 6 = 1
	/// (6 - 1) % 6 = 5 % 6 = 5
	///
	static int DistanceMod(char x, char y)
	{
		int diff = (Int(y) - Int(x) + 6) % 6;

		if (diff == 0)
		{
			return 6;
		}

		return diff;
	}

	static int DistanceMod(int x, int y)
	{
		int diff = (y - x + 6) % 6;

		if (diff == 0)
		{
			return 6;
		}

		return diff;
	}


	public static int SolutionA(string _input)
	{
		string input = _input.TrimEnd();
		int sum = 0;
		char x = 'r';

		foreach (char y in input)
		{
			var distance = DistanceMod(x, y);
			sum += distance; // Console.WriteLine($"Distance between {x} and {y} is {distance}");
			x = y;
		}

		return sum; // Console.WriteLine($"Total is {sum}");
	}

	public static int SolutionB(string _input)
	{
		//string input = "rybryb";
		string input = _input.TrimEnd();

		var counts = input
			.CountBy(x => x)
			.ToDictionary();

		var sum = 0;

		// Repeating Values Sum
		foreach (var count in counts.Values)
		{
			sum += (count - 1) * 6;
		}

		// Count transitions
		int[] sortedKeys = counts.Keys
			.Select(Int)
			.ToArray();

		// Don't know if need to sort keys, but probably yes
		Array.Sort(sortedKeys);
		Array.Reverse(sortedKeys);

		int x = sortedKeys[0];

		foreach (int y in sortedKeys)
		{
			var distance = DistanceMod(x, y);
			sum += distance;
			x = y;
		}

		return sum;
	}
}