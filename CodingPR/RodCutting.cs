using System;

namespace CodingPR
{
    internal class RodCutting
    {
        public int MaximizeProfit(int[] length, int[] price, int size)
        {
            int n = length.Length;
            int[,] t = new int[n + 1, size + 1];

            // Initialize base cases
            for (int i = 0; i <= n; i++)
            {
                t[i, 0] = 0;
            }
            for (int j = 0; j <= size; j++)
            {
                t[0, j] = 0;
            }

            // DP computation
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= size; j++)
                {
                    if (length[i - 1] <= j)
                    {
                        t[i, j] = Math.Max(price[i - 1] + t[i, j - length[i - 1]], t[i - 1, j]);
                    }
                    else
                    {
                        t[i, j] = t[i - 1, j];
                    }
                }
            }
            return t[n, size];
        }
    }
}