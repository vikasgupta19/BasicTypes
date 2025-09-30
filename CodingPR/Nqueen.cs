using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPR
{
    internal class Nqueen
    {
       public void solveNQ()
        {
            int n = 4;
            List<List<int>> result = NQueen(n);
            foreach (var res in result)
            {
                Console.Write("[");
                for (int i = 0; i < res.Count; i++)
                {
                    Console.Write(res[i]);
                    if (i != res.Count - 1)
                        Console.Write(", ");
                }
                Console.WriteLine("]");
            }
        }
        public bool SolveNQueens()
        {

            int[,] board = new int[4,4];

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    board[i,j] = 0;
                }
            }                                  

                    

            int[,] temp = new int[4,4];
            int[,] ans = new int[4,4];

            solveNQueenUtil(ref board, 0, ref temp, 4, ref ans);


            printSolution(ref ans, 4);
            return true;
        }

        bool isPlacementValid(ref int[,] board, int row, int col, int N)
        {
            int i, j;

            // Check this row on left side
            for (i = 0; i < col; i++)
                if (board[row, i] == 1)
                    return false;

            // Check upper diagonal on left side
            for (i = row, j = col; i >= 0 &&
                 j >= 0; i--, j--)
                if (board[i, j] == 1)
                    return false;

            // Check lower diagonal on left side
            for (i = row, j = col; j >= 0 &&
                          i < N; i++, j--)
                if (board[i, j] == 1)
                    return false;

            return true;

        }

        // A utility function to print solution
        void printSolution(ref int[,] board, int N)
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    if (board[i, j] == 1)
                        Console.Write("Q ");
                    else
                        Console.Write(". ");
                }
                Console.WriteLine();
            }
        }

        //bool solveNQueenUtil(int[,] board, int col, int N)
        //{
        //    if (col >= N)
        //    {
        //        return true;
        //    }

        //    for (int i = 0;i < N;i++)
        //    {
        //        if (isPlacementValid(board, i, col, N))
        //        {
        //            board[i, col] = 1;

        //            if(solveNQueenUtil(board, col+1, N) == true)
        //            {
        //                return true;
        //            }

        //            board[i, col] = 0;
        //        }
        //    }

        //    return false;
        //}

        void solveNQueenUtil(ref int[,] board, int col, ref int [,] temp, int N, ref int[,] ans)
        {
            if (col == N)
            {
                ans = temp;
                return;
            }

            for (int i = 0; i < N; i++)
            {
                if (isPlacementValid(ref board, i, col, N))
                {
                    board[i, col] = 1;
                    temp[i, col] = 1;
                    solveNQueenUtil(ref board, col + 1, ref temp, N, ref ans);
                    board[i, col] = 0;
                    temp[i, col] = 0;
                }
            }
        }

        // Check if placement is safe
        static bool IsSafe(List<int> board, int currRow,
                           int currCol)
        {
            for (int i = 0; i < board.Count; i++)
            {
                int placedRow = board[i];
                int placedCol = i ;

                // Check diagonals
                if (Math.Abs(placedRow - currRow)
                    == Math.Abs(placedCol - currCol))
                {
                    return false; // Not safe
                }
            }
            return true; // Safe to place
        }

        // Recursive utility to solve
        static void NQueenUtil(int col, int n, List<int> board,
                               List<List<int>> result,
                               bool[] visited)
        {

            // If all queens placed, add to result
            if (col >= n)
            {
                result.Add(new List<int>(board));
                return;
            }

            // Try each row in column
            for (int row = 0; row < n; row++)
            {

                // If row not used
                if (!visited[row])
                {

                    // Check safety
                    if (IsSafe(board, row, col))
                    {

                        // Mark row
                        visited[row] = true;

                        // Place queen
                        board.Add(row);

                        // Recur for next column
                        NQueenUtil(col + 1, n, board, result,
                                   visited);

                        // Backtrack
                        board.RemoveAt(board.Count - 1);
                        visited[row] = false;
                    }
                }
            }
        }

        // Main N-Queen solver
        static List<List<int>> NQueen(int n)
        {
            List<List<int>> result = new List<List<int>>();
            List<int> board = new List<int>();
            bool[] visited = new bool[n + 1];
            NQueenUtil(0, n, board, result, visited);
            return result;
        }

    }
}
