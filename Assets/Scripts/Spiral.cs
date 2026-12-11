using System;
using System.Collections.Generic;

/// <summary>Spiral board coordinates and their movement order.</summary>
public sealed class Spiral
{
    public struct FloorNumber
    {
        public int x;
        public int z;
        public int floor_num;
    }

    private readonly List<FloorNumber> floorNumbers = new List<FloorNumber>();

    public string[] Draw(int maxLength)
    {
        floorNumbers.Clear();
        int size = maxLength * 2 + 1;
        char[,] grid = new char[size, size];

        for (int row = 0; row < size; row++)
        {
            for (int column = 0; column < size; column++)
                grid[row, column] = '.';
        }

        int x = 0;
        int z = 0;
        int[,] directions = { { 1, 0 }, { 0, -1 }, { -1, 0 }, { 0, 1 } };
        int direction = 0;
        int distance = 1;
        int floorNumber = 0;

        while (true)
        {
            for (int turn = 0; turn < 2; turn++)
            {
                int dx = directions[direction, 0];
                int dz = directions[direction, 1];

                for (int step = 0; step < distance; step++)
                {
                    x += dx;
                    z += dz;
                    if (Math.Abs(x) > maxLength || Math.Abs(z) > maxLength)
                        return ToStringArray(grid);

                    grid[maxLength - z, maxLength + x] = '#';
                    floorNumber++;
                    floorNumbers.Add(new FloorNumber { x = x, z = z, floor_num = floorNumber });
                }

                direction = (direction + 1) % 4;
                distance++;
            }
        }
    }

    public List<FloorNumber> GetFloorNumbers()
    {
        return new List<FloorNumber>(floorNumbers);
    }

    private static string[] ToStringArray(char[,] grid)
    {
        int size = grid.GetLength(0);
        string[] result = new string[size];
        for (int row = 0; row < size; row++)
        {
            char[] characters = new char[size];
            for (int column = 0; column < size; column++)
                characters[column] = grid[row, column];
            result[row] = new string(characters);
        }
        return result;
    }
}
