namespace _01;

class Program
{
    static int Main(string[] args)
    {
        Dictionary<short, int> ids = [];
        do
        {
            string? line = Console.ReadLine();
            if (line is null)
                break;

            short num = short.Parse(line);
            if (ids.ContainsKey(num))
            {
                ids[num]++;
            }
            else
            {
                ids.Add(num, 0);
            }
        }
        while (true);

        var mostCommon = ids
            .OrderByDescending(id => id.Value)
            .Select(id => id.Key)
            .Take(3)
            .ToArray();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(mostCommon[i]);
        }

        ulong result = (ulong)(mostCommon[0] * mostCommon[1] * mostCommon[2]);
        Console.WriteLine($"most common result = {result}");

        var leastCommon = ids
            .OrderBy(id => id.Value)
            .Select(id => id.Key)
            .Take(3)
            .ToArray();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(leastCommon[i]);
        }

        result = (ulong)(leastCommon[0] * leastCommon[1] * leastCommon[2]);
        Console.WriteLine($"least common result = {result}");


        return 0;
    }
}
