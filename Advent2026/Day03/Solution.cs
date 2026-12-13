namespace Advent2026.Day03;

public class Solution
{
    public Grid<char> grid;

    public Solution(string input)
    {
        grid = new(Input.GetLetterGrid(input));
    }
    public Solution() : this("Input.txt") { }

    public int DetectSquares(int x, int y)
    {
        if (!isTree(x, y)) return 0;

        int count = 0;

        for (int delta = 1; x + delta < grid.Width; delta++)
        {
            if (isTree(x, y + delta) &&
                isTree(x + delta, y) &&
                isTree(x + delta, y + delta))
            {
                count++;
            }
        }

        return count;
    }

    public int DetectRotatedSquares(int x, int y)
    {
        if (!isTree(x, y)) return 0;

        int count = 0;

        for (int deltaX = 1; x + deltaX < grid.Width; deltaX++)
        {
            for (int deltaY = 0; y + deltaY < grid.Height; deltaY++)
            {
                if (isTree(x + deltaX, y + deltaY) &&
                    isTree(x + deltaX - deltaY, y + deltaY + deltaX) &&
                    isTree(x - deltaY, y + deltaX))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private bool isTree(int x, int y)
    {
        if (grid.IsInBounds(x, y))
        {
            return grid.Cells[y][x] == '#';
        }
        return false;
    }

    public object GetResult1()
    {
        long count = 0;

        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                count += DetectSquares(x, y);
            }
        }

        return count;
    }

    public object GetResult2()
    {
        long count = 0;

        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                count += DetectRotatedSquares(x, y);
            }
        }

        return count;
    }
}
