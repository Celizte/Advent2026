namespace _03;

class Program
{
	static int Main(string[] args)
	{
		List<string> map = new();
		const char TREE = '#';

		while (true)
		{
			string? line = Console.ReadLine();
			if (line is null)
				break;

			map.Add(line);
		}

		int squaresAmount = 0;
		int size = map.Count();

		try
		{
			for (int col = 0; col < size; col++)
			{
				string line = map[col];
				for (int row = 0; row < line.Length; row++)
				{
					char cell = line[row];
					if (cell != TREE)
						continue;

					for (int i = row + 1; i < line.Length; i++)
					{
						char cell2 = line[i];
						if (cell2 != TREE)
							continue;

						// we checking for the square!!!
						// woo!!?
						int squareLength = i - row;
						int col2 = col + squareLength;
						if (col2 >= size)
							continue;

						string nextline = map[col2];
						bool tree1 = nextline[row] == TREE;
						bool tree2 = nextline[i] == TREE;
						if (tree1 && tree2)
							squaresAmount++;
					}
				}
			}
		}
		catch (Exception e)
		{
			Console.WriteLine(e);
			return 3;
		}

		Console.WriteLine($"amount: {squaresAmount}");
		return 0;
	}
}
