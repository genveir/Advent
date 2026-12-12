namespace Advent2026.Day01;

public class Solution
{
    public int[] rawInput;
    public Dictionary<int, int> counts = [];

    public Solution(string input)
    {
        rawInput = Input.GetNumberLines(input).Select(l => (int)l).ToArray();

        for (int n = 0; n < rawInput.Length; n++)
        {
            int key = rawInput[n];

            if (counts.ContainsKey(key))
            {
                counts[key]++;
            }
            else
            {
                counts[key] = 1;
            }
        }
    }
    public Solution() : this("Input.txt") { }

    public object GetResult1()
    {
        return counts
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate((a, b) => a * b);
    }

    public object GetResult2()
    {
        return counts
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate((a, b) => a * b);
    }
}
