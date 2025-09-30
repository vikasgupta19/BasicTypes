using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPR
{
    internal class SubsetSumProblem
    {
        public SubsetSumProblem() { }


        public bool hasSubSetWithGivenSum(int[] arr, int sum)
        {
            return hasSubSetWithGivenSum(arr, arr.Length, sum);
        }

        public int countSubSetWithGivenSum(int[] arr, int sum)
        {
            return countSubSetWithGivenSum(arr, arr.Length, sum);
        }

        public bool hasSubSetWithGivenSum(int[] arr, int arrLength, int sum)
        {

            bool[,] t = new bool[arrLength+1, sum+1];

            for (int i = 0; i <= arrLength; i++)
            {
                for (int j = 0; j <= sum; j++)
                {
                    if (i == 0)
                    {
                        t[i, j] = false;
                    }
                    if (j == 0)
                    {
                        t[i, j] = true;
                    }
                }

            }
            for (int i = 1; i <= arrLength; i++)
            {
                for(int j =1; j <= sum; j++)
                {
                    if (arr[i - 1] <= j)
                    {
                        t[i, j] = t[i-1, j-arr[i-1]] || t[i-1,j];
                    }
                    else
                    {
                        t[i, j] = t[i - 1, j];
                    }
                }
            }

            
            return t[arrLength,sum];

        }

        public bool[,] SubSetWithGivenSum(int[] arr, int arrLength, int sum)
        {

            bool[,] t = new bool[arrLength + 1, sum + 1];

            for (int i = 0; i <= arrLength; i++)
            {
                for (int j = 0; j <= sum; j++)
                {
                    if (i == 0)
                    {
                        t[i, j] = false;
                    }
                    if (j == 0)
                    {
                        t[i, j] = true;
                    }
                }

            }
            for (int i = 1; i <= arrLength; i++)
            {
                for (int j = 1; j <= sum; j++)
                {
                    if (arr[i - 1] <= j)
                    {
                        t[i, j] = t[i - 1, j - arr[i - 1]] || t[i - 1, j];
                    }
                    else
                    {
                        t[i, j] = t[i - 1, j];
                    }
                }
            }


            return t;

        }

        public int countSubSetWithGivenSum(int[] arr, int arrLength, int sum)
        {

            int[,] t = new int[arrLength + 1, sum + 1];

            for (int i = 0; i <= arrLength; i++)
            {
                for (int j = 0; j <= sum; j++)
                {
                    if (i == 0)
                    {
                        t[i, j] = 0;
                    }
                    if (j == 0)
                    {
                        t[i, j] = 1;
                    }
                }

            }
            for (int i = 1; i <= arrLength; i++)
            {
                for (int j = 1; j <= sum; j++)
                {
                    if (arr[i - 1] <= j)
                    {
                        t[i, j] = t[i - 1, j - arr[i - 1]] + t[i - 1, j];
                    }
                    else
                    {
                        t[i, j] = t[i - 1, j];
                    }
                }
            }


            return t[arrLength, sum];

        }

        public int minimumDifferenceOfSubsets(int[] nums)
        {
            int sum = 0;
            foreach (int item in nums)
            {
                sum += item;
            }

            bool [, ] t = this.SubSetWithGivenSum(nums, nums.Length, sum);

            List<int> resArr = new List<int>();

            for (int i = 0; i<sum/2; i++)
            {
                if (t[nums.Length, i])
                {
                    resArr.Add(i);
                }
            }
            int min = int.MaxValue;
            for (int i =0; i<resArr.Count; i++) {

                min = Math.Min(min, (sum - 2* resArr[i]));
            }

            return min;
        }

    }
}
