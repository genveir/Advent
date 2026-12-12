namespace Advent2026.Day02;

public class Solution
{
    public int[] instructions;

    public Solution(string input)
    {
        var chars = Input.GetInputLines(input).Single();

        instructions = new int[chars.Length];

        for (int n = 0; n < chars.Length; n++)
        {
            instructions[n] = chars[n] switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new ArgumentException(nameof(chars))
            };
        }
    }
    public Solution() : this("Input.txt") { }

    public object GetResult1()
    {
        var position = 0;
        var pathLength = 0;

        for (int n = 0; n < instructions.Length; n++)
        {
            var distance = instructions[n] - position;
            if (distance <= 0) distance += 6;
            position = instructions[n];

            pathLength += distance;
        }

        return pathLength;
    }

    public object GetResult2()
    {
        var counts = new int[6];
        for (int n = 0; n < instructions.Length; n++)
        {
            counts[instructions[n]]++;
        }

        var distance = 0;
        distance += counts[0] * 6;
        var position = 0;

        for (int n = 5; n > 0; n--)
        {
            if (counts[n] > 0)
            {
                var immediate = n - position;
                if (immediate < 0) immediate += 6;
                position = n;
                distance += counts[n] * 6 - 6 + immediate;
            }
        }

        return distance;
    }
}
