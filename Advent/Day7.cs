using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

public static class Day7
{

	struct Input
	{
		public Dictionary<string, int> KeyLookup;
		public Dictionary<int, Entry> Values;
	}

	enum Types {
		Empty,
		Point,
		Displ,
		Beetw
	}

	struct Entry
	{
		public Types Type;
		public (int, int) Value;
		// public (int, int)? Displace; // Store displace in Value
		public int KeyA;
		public int KeyB;
	}

	static Input ConvertInput(string _input)
	{
		var input = _input.TrimEnd().Split("\n");

        Input output = new()
        {
            KeyLookup = new(),
            Values = new()
        };

        foreach (string line in input)
		{
			var result = Regex.Match(line, @"(.+) is (.)");
			var key = result.Groups[1].Value;
			var type = result.Groups[2].Value switch {
				"a" => Types.Point,
				"b" => Types.Beetw,
				_   => Types.Displ,
			};
			int x, y;
			string keyA, keyB;

			output.KeyLookup.TryAdd(key, output.KeyLookup.Count);

			Entry entry = new Entry { Type = type };

			switch(type)
			{
				case Types.Point:
					result = Regex.Match(line, @"(\d+),(\d+)");

					// Get value
					x = int.Parse(result.Groups[1].Value);
					y = int.Parse(result.Groups[2].Value);
					entry.Value = (x, y);

					break;
				case Types.Displ:
					result = Regex.Match(line, @"([\+\-]\d+),([\+\-]\d+) from (.+)");

					// Get Value
					x = int.Parse(result.Groups[1].Value);
					y = int.Parse(result.Groups[2].Value);
					entry.Value = (x, y);

					// Get Keys
					keyA = result.Groups[3].Value;
					output.KeyLookup.TryAdd(keyA, output.KeyLookup.Count);
					entry.KeyA = output.KeyLookup[keyA];

					break;
				case Types.Beetw:
					result = Regex.Match(line, @"between (.+) and (.+)");

					// Get Keys
					keyA = result.Groups[1].Value;
					keyB = result.Groups[2].Value;
					output.KeyLookup.TryAdd(keyA, output.KeyLookup.Count);
					output.KeyLookup.TryAdd(keyB, output.KeyLookup.Count);
					entry.KeyA = output.KeyLookup[keyA];
					entry.KeyB = output.KeyLookup[keyB];

					break;
			}

			output.Values.TryAdd(output.KeyLookup[key], entry);

		}

		return output;
	}

	static Input SearchShovel(Input input)
	{
		var values = input.Values;
		var shovelKey = input.KeyLookup["SHOVEL"];

		// Search until shovel node is type Point
		while (input.Values[shovelKey].Type != Types.Point)
		{
			foreach (var item in values)
			{
				var   key   = item.Key;
				Entry entry = item.Value;

				switch (entry.Type)
				{
					case Types.Empty:
						continue;

					case Types.Point:
						continue;

					case Types.Displ:
						// Mark empty if target node has no path
						Entry targetEntry;
						if (!values.TryGetValue(entry.KeyA, out targetEntry))
						{
							entry.Type = Types.Empty;
							input.Values[key] = entry;
							continue;
						}

						// If diplace from target is a point
						if (targetEntry.Type == Types.Point)
						{
							// Convert to Point
							entry.Value = (
								entry.Value.Item1 + targetEntry.Value.Item1,
								entry.Value.Item2 + targetEntry.Value.Item2
							);
							entry.Type = Types.Point;
							input.Values[key] = entry;
						}

						continue;
					case Types.Beetw:
						// Mark empty if target node has no path
						Entry targetEntryA;
						Entry targetEntryB;
						if (!values.TryGetValue(entry.KeyA, out targetEntryA)
						||  !values.TryGetValue(entry.KeyB, out targetEntryB)
						)
						{
							entry.Type = Types.Empty;
							input.Values[key] = entry;
							continue;
						}

						// If diplace from target is a point
						if (targetEntryA.Type == Types.Point
						&&  targetEntryB.Type == Types.Point)
						{
							// Convert to Point
							entry.Value = (
								(targetEntryA.Value.Item1 + targetEntryB.Value.Item1) / 2,
								(targetEntryA.Value.Item2 + targetEntryB.Value.Item2) / 2
							);
							entry.Type = Types.Point;
							input.Values[key] = entry;
						}

						continue;
				}
			}
		}

		return input;
	}

	static Input SearchX(Input input)
	{
		var values = input.Values;
		var XKey = input.KeyLookup["X"];
		return input;
	}

	public static int SolutionA(string _input)
	{
		var input = ConvertInput(_input);
		Input result = SearchShovel(input);

		var shovelKey = result.KeyLookup["SHOVEL"];
		var point = result.Values[shovelKey].Value;
		Console.WriteLine($"SHOVEL is at : {point}");
		return 0;
	}
/*
	public static int SolutionB(string _input)
	{
		var input = ConvertInput(_input);
		Input result = SearchX(input);

		var shovelKey = result.KeyLookup["X"];
		var point = result.Values[shovelKey].Value;
		Console.WriteLine($"X is at : {point}");
		return 0;
	} */
}
