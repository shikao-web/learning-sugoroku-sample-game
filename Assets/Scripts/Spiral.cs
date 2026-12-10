using System;
using System.Collections.Generic;
using UnityEngine;

public class Spiral
{
    public string[] Draw(int max_length)
    {
        // 方眼紙のサイズ
        int size = max_length * 2 + 1;

        // 白で初期化
        char[,] grid = new char[size, size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                grid[y, x] = '.';
            }
        }

        // 原点
        int xPos = 0;
        int yPos = 0;

        // 右、下、左、上
        int[,] directions =
        {
            { 1,  0 },
            { 0, -1 },
            {-1,  0 },
            { 0,  1 }
        };

        int direction = 0;
        int length = 1;

        while (true)
        {
            // 同じ移動距離で2方向進む
            for (int i = 0; i < 2; i++)
            {
                int dx = directions[direction, 0];
                int dy = directions[direction, 1];

                for (int j = 0; j < length; j++)
                {
                    xPos += dx;
                    yPos += dy;

                    // 上限を超えたら終了
                    if (Math.Abs(xPos) > max_length ||
                        Math.Abs(yPos) > max_length)
                    {
                        return ToStringArray(grid);
                    }

                    // 座標を配列の添字に変換
                    int row = max_length - yPos;
                    int col = max_length + xPos;

                    grid[row, col] = '#';
                }

                // 方向転換
                direction = (direction + 1) % 4;
                // 移動距離を増加
                length++;
            }

        }
    }

    private string[] ToStringArray(char[,] grid)
    {
        int size = grid.GetLength(0);
        string[] result = new string[size];

        for (int y = 0; y < size; y++)
        {
            char[] row = new char[size];

            for (int x = 0; x < size; x++)
            {
                row[x] = grid[y, x];
            }

            result[y] = new string(row);
        }

        return result;
    }

    // public static void Main()
    // {
    //     string[] result = Draw(3);

    //     foreach (string row in result)
    //     {
    //         Console.WriteLine($"\"{row}\",");
    //     }
    // }
}
