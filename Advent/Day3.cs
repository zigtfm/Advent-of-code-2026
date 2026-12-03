public static class Day3 {
	public static int SolutionA(string _input)
	{
		string input = _input.TrimEnd();
		input = input.Replace("\r", "");
		int width = input.IndexOf("\n");
		input = input.Replace("\n", "");

		var count = 0;

		for (int size = 2; size <= width; size++)
		{
			for (int y = 0; y <= (width - size); y++)
			{
				for (int x = 0; x <= (width - size); x++)
				{
					var idxy1 =  x             +  y             * width;
					var idxy2 = (x + size - 1) +  y             * width;
					var idxy3 =  x             + (y + size - 1) * width;
					var idxy4 = (x + size - 1) + (y + size - 1) * width;

					if (input[idxy1] == '#'
					&&  input[idxy2] == '#'
					&&  input[idxy3] == '#'
					&&  input[idxy4] == '#')
                    {
                        count++;
                        // DbgDisplaySquare(_input, width, size, y, x);
                    }
                }
			}
		}

		return count;
	}

    private static void DbgDisplaySquare(string _input, int width, int size, int y, int x)
    {
        char[] dbgString = _input.ToCharArray();

        var dbgidxy1 = x + y * (width + 2);
        var dbgidxy2 = (x + size - 1) + (y) * (width + 2);
        var dbgidxy3 = (x) + (y + size - 1) * (width + 2);
        var dbgidxy4 = (x + size - 1) + (y + size - 1) * (width + 2);

        dbgString[dbgidxy1] = 'q';
        dbgString[dbgidxy2] = 'e';
        dbgString[dbgidxy3] = 'z';
        dbgString[dbgidxy4] = 'c';

        Console.WriteLine(new string(dbgString));
        Console.WriteLine("-------------------");
    }

    public static int SolutionB(string _input)
	{
		string input = _input.TrimEnd();
		input = input.Replace("\r", "");
		int width = input.IndexOf("\n");
		input = input.Replace("\n", "");

		var count = 0;

		for (int size = 2; size <= width; size++)
		{
			// Rotation
			for (int r = 0; r <= size-2; r++)
			{
				for (int y = 0; y <= (width - size); y++)
				{
					for (int x = 0; x <= (width - size); x++)
					{
						var idxy1 =  (x+r) +              ( y )             * width;
						var idxy2 = (( x ) + size - 1) +  (y+r)             * width;
						var idxy3 =  ( x ) +             ((y-r) + size - 1) * width;
						var idxy4 = ((x-r) + size - 1) + (( y ) + size - 1) * width;

						if (input[idxy1] == '#'
						&& input[idxy2] == '#'
						&& input[idxy3] == '#'
						&& input[idxy4] == '#')
						{
							count++;
						}
					}
				}
			}
		}

		return count;
	}
}
