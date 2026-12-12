namespace Advent2025.AdventActive;

public class Solution
{
    public List<Coordinate2D> spots;

    public Solution(string input)
    {
        var lines = Input.GetInputLines(input).ToArray();

        var inputParser = new InputParser<Coordinate2D>("line");

        spots = inputParser.Parse(lines);
    }
    public Solution() : this("Input.txt") { }

    public object GetResult1()
    {
        long largest = 0;
        for (int i = 0; i < spots.Count; i++)
        {
            for (int j = i + 1; j < spots.Count; j++)
            {
                var xDist = Math.Abs(spots[i].X - spots[j].X) + 1;
                var yDist = Math.Abs(spots[i].Y - spots[j].Y) + 1;

                var size = xDist * yDist;

                if (size > largest) largest = size;
            }
        }

        return largest;
    }

    public object GetResult2()
    {
        return "";
    }
}
