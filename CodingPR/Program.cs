// See https://aka.ms/new-console-template for more information
using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace CodingPR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World!");
            //Nqueen nq = new Nqueen();
            //NQueenAgain rNq = new NQueenAgain();
            //RatInAMaze ratInAMaze = new RatInAMaze();
            //// rNq.RunNQueen();
            ////nq.solveNQ();
            //ratInAMaze.SolveRatInaMaze();
            //Console.WriteLine("Hello World Again!");
            //minDiffSubSetSumProblem();-error
            MaximizeCutProfit();

        }

        public static void executeSubSetSumProblem()
        {
            SubsetSumProblem cls = new SubsetSumProblem();
            int[] arr = [3, 34, 4, 12, 5, 2];
            int sum = 30;
            bool res = cls.hasSubSetWithGivenSum(arr, sum);
            Console.WriteLine(res);
            Console.ReadLine();

        }

        public static void executeCountSubSetSumProblem()
        {
            SubsetSumProblem cls = new SubsetSumProblem();
            int[] arr = [3, 34, 4, 12, 5, 2];
            int sum = 9;
            int res = cls.countSubSetWithGivenSum(arr, sum);
            Console.WriteLine(res);
            Console.ReadLine();

        }

        public static void minDiffSubSetSumProblem()
        {
            SubsetSumProblem cls = new SubsetSumProblem();
            int[] arr = [2, -1, 0, 4, -2, -9];
            int res = cls.minimumDifferenceOfSubsets(arr);
            Console.WriteLine(res);
            Console.ReadLine();

        }

        public static void maxNumberofWaysOfCoinChange()
        {
            CoinChange cls = new CoinChange();
            int[] coins = [5,10];
            int sum = 3;
            int res = cls.MaximumNumOfWays(coins, sum);
            Console.WriteLine(res);
            Console.ReadLine();
        }

        public static void MaximizeCutProfit()
        {
            RodCutting cls = new RodCutting();
            int[] cuts = [1,2,3,4];
            int[] cost = [2, 5, 7, 8];
            int N = 5;
            int res = cls.MaximizeProfit(cuts, cost, N);
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}