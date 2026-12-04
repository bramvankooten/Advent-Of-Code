namespace Aoc.Helpers;

public sealed class Input
{
    public static char[,] Grid(string input)
    {
        var gridList = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(r => r.ToArray())
            .ToArray();
        int rowCount = gridList.Length;
        int columnCount = gridList[0].Length;
        char[,] grid = new char[rowCount, columnCount];

        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < columnCount; c++)
            {
                grid[r, c] = gridList[r][c];
            }
        }

        return grid;
    }

    public static int[,] IntGrid(string input, char one)
    {
        var gridList = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(r => r.ToArray())
            .ToArray();
        int rowCount = gridList.Length;
        int columnCount = gridList[0].Length;
        int[,] grid = new int[rowCount, columnCount];

        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < columnCount; c++)
            {
                grid[r, c] = gridList[r][c] == one ? 1 : 0;
            }
        }

        return grid;
    }

    public static List<string> StringList(string input)
    {
        return input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
    }
}
