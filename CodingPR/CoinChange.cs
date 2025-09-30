using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPR
{
    internal class CoinChange
    {
        public int MaximumNumOfWays(int[] coins, int totalAmount)
        {

            return MaximumNumOfWays(coins, coins.Length, totalAmount);
        }

        public int MaximumNumOfWays(int[] coins, int coinsArrLength, int totalAmount)
        {
            int[,] t = new int[coinsArrLength+1, totalAmount+1];

            for (int i =0; i<= coinsArrLength; i++)
            {
                for (int j =0; j<=totalAmount; j++)
                {
                    if(i==0)
                    {
                        t[i,j] = 0;
                    }
                    if(j==0)
                    {
                        t[i,j] = 1;
                    }
                }
            }

            for (int i = 1; i <= coinsArrLength; i++)
            {
                for(int j =1;j<=totalAmount; j++)
                {
                    if (coins[i - 1] <= j)
                    {
                        t[i,j] = t[i,j-coins[i-1]] + t[i-1,j];
                    }
                    else
                    {
                        t[i,j] = t[i-1, j];
                    }
                }
            }

            return t[coinsArrLength, totalAmount];
        }

        public int MinimumNumberOfCoins(int[] coins, int totalAmount) 
        {
            return MinimumNumberOfCoins(coins, coins.Length, totalAmount);
        }
        public int MinimumNumberOfCoins(int[] coins, int coinsArrLength, int totalAmount)
        {
            int Max = int.MaxValue - 1;

            int[,] t = new int[coinsArrLength+1, totalAmount+1];

            for (int i = 0; i<=coinsArrLength; i++)
            {
                for (int j = 0; j<=totalAmount; j++)
                {
                    if(i==0)
                    {
                        t[i, j] = Max;
                    }
                    if (j == 0)
                    {
                        t[i, j] = 0;
                    }
                }
            }

            for (int j = 1; j<=totalAmount;j++)
            {
                if (j % coins[0] == 0)
                {
                    t[1, j] = j / coins[0];
                }
                else
                {
                    t[1, j] = Max;
                }
            }

            for(int i=1; i<= coinsArrLength; i++)
            {
                for(int j=1; j<=totalAmount; j++)
                {
                    if (coins[i - 1] <= j)
                    {
                        t[i,j] = Math.Min(t[i-1,j],1+ t[i,j-coins[i-1]]);
                    }
                    else
                    {
                        t[i, j] = t[i - 1, j];
                    }
                }
            }

            return t[coinsArrLength, totalAmount] >= Max ? -1 : t[coinsArrLength, totalAmount];
        }
    }
}
