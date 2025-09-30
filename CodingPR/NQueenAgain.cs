using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPR
{
    internal class NQueenAgain
    {
        public void RunNQueen()
        {
            List<List<int>> result = this.SolveNQueen(4);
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
        public List<List<int>> SolveNQueen(int size)
        {
            List<List<int>>  result = new List<List<int>>();

            List<int> borad = new List<int>();

            bool[] visited = new bool[size + 1];

            SolveNQueenUtil(result, borad, size, 1, visited);

            return result;

        }

        public void SolveNQueenUtil(List<List<int>> result, List<int> board, int size, int col, bool[] visited)
        {

            if(col > size)
            {
                result.Add(new List<int>(board));
                return;
            }

            for(int i = 1; i <= size; i++)
            {
                if (!visited[i] && isSafe(i, col, board))
                {
                    visited[i] = true;
                    board.Add(i);

                    SolveNQueenUtil(result, board, size, col +1, visited);

                    visited[i] = false;
                    board.RemoveAt(board.Count-1);
                }
            }
        }

        private bool isSafe(int row, int col, List<int> board)
        {
            for(int i = 0; i< board.Count; i++)
            {
                int placedRow = board[i];
                int placedCol = i+1;

                // Check diagonals
                if (Math.Abs(placedRow - row)
                    == Math.Abs(placedCol - col))
                {
                    return false; // Not safe
                }
            }

            return true;
        }
    }
}
