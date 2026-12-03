namespace _02;

class Program
{
	static int Main(string[] args)
	{
		string? line = Console.ReadLine();
		if (line is null)
			return 1;

		string pattern = "roygbv";
		int patternIndex = 0;
		int distance = 0;

		// first problem algo
		for (int i = 0; i < line.Length; i++)
		{
			char color = line[i];
			
			// lol
		retry:
			distance++;
			patternIndex = (patternIndex + 1) % pattern.Length;
			if (pattern[patternIndex] != color)
				goto retry;
		}

		Console.WriteLine($"distance: {distance}");

		// second problem
		patternIndex = 0;
		distance = 0;

		string optimalPattern = "rvbgyo";
		List<char> newLine = new(line.Length);

		for (int i = 0; i < optimalPattern.Length; i++)
		{
			var query = from color in line
				where color == optimalPattern[i]
				select color;

			newLine.AddRange(query);
		}

		for (int i = 0; i < newLine.Count; i++)
		{
			char color = newLine[i];
			
		retry:
			distance++;
			patternIndex = (patternIndex + 1) % pattern.Length;
			if (pattern[patternIndex] != color)
				goto retry;
		}

		Console.WriteLine($"distance: {distance}");

		return 0;
    }
}
