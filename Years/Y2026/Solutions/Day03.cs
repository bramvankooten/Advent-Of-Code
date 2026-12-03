using Aoc.Helpers;

namespace Aoc.Solution.Y2026;

public sealed class Day03 : IPuzzle
{
    public int Year => 2026;

    public int Day => 3;

    public string Part1(string input)
    {
        var grid = Input.IntGrid(input, '#');
        
        var total = 0;

        var rowCount = grid.GetLength(0);
        var columnCount = grid.GetLength(1);

        for (int i = 0; i < rowCount - 1; i++)
        {
            for (int j = 0; j < columnCount - 1; j++)
            {
                if (grid[i,j] == 1)
                {
                    var maxSquareSize = Math.Min(rowCount - i, columnCount - j);
                    for (var s = 1; s < maxSquareSize; s++)
                    {
                        if (grid[i,j] + grid[i+s,j] + grid[i,j+s] + grid[i+s,j+s] == 4)
                        {
                            total++;
                        }
                    }
                }
            }
        }
        return total.ToString();
    }

    public string Part2(string input)
    {
        var grid = Input.IntGrid(input, '#');
        
        var total = 0;

        var rowCount = grid.GetLength(0);
        var columnCount = grid.GetLength(1);

        for (int i = 0; i < rowCount - 1; i++)
        {
            for (int j = 0; j < columnCount - 1; j++)
            {
                if (grid[i,j] == 1)
                {
                    var options = Mutations(i, j, rowCount, columnCount);
                    foreach (var (x, y) in options)
                    {
                        if (grid[i,j] + grid[i+y,j+x] + grid[i+x,j-y] + grid[i+x+y,j-y+x] == 4)
                        {
                            total++;
                        }
                    }
                }
            }
        }
        return total.ToString();
    }

    private static IEnumerable<(int, int)> Mutations(int row, int col, int rowCount, int columnCount)
    {
        var maxSquareSize = Math.Min(rowCount, columnCount);
        for (var squareSize = 1; squareSize <= maxSquareSize; squareSize ++)
        {
            for (var s = 0; s < squareSize; s++)
            {
                var x = squareSize - s;
                var y = s;

                if (col + x < columnCount && row + y < rowCount && col - y >= 0 && row + x + y < rowCount)
                {
                    yield return (x, y);
                }
            }
        }
    }
}