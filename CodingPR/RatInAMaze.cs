using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPR
{
    internal class RatInAMaze
    {
        public void SolveRatInaMaze()
        {
            List<List<int>> board = new List<List<int>>();
            board[0][0] = 1;
            board[1][0] = 1;
            board[1][1] = 1;
            board[2][1] = 1;
            board[3][0] = 1;
            board[3][1] = 1;
            board[3][2] = 1;
            board[3][3] = 1;
            List<string> result = new List<string>();       
            SolveMaze(board, result, 0, 0, 4, "");
            PrintSolution(result);
        }

        private void PrintSolution(List<string> result)
        {
            foreach(var item in result)
            {
                Console.WriteLine(item);
            }
        }

        struct Direction 
        {  
            public char dir;    
            public int dx;
            public int dy;
            public Direction(char dir, int dx, int dy)
            {
                this.dir = dir;
                this.dx = dx;
                this.dy = dy;
            }
        }

        public bool isSolved(int x, int y, int size)
        {
            return x == size - 1 && y == size - 1;
        }

        public bool isValid(int x, int y, int size, List<List<int>> board)
        {
            return x<size && y <size && x>= 0 && y >=0 && board[x][y] == 1;
        }

        public void SolveMaze(List<List<int>> board, List<string> result, int row, int col, int size, string path)
        {
            if(isSolved(row, col, size)) 
            {
                result.Add(path);
                return;
            }
            List<Direction> directions = new List<Direction>() { new Direction('U', -1, 0), new Direction('D', 1, 0), new Direction('L', 0, -1), new Direction('R', 0, 1) };

            foreach (var direction in directions)
            {
                int newRow = row + direction.dx;
                int newCol = col + direction.dy;
                if(isValid(newRow, newCol, size, board))
                {
                    path.Append(direction.dir);
                    SolveMaze(board, result, row, col, size, path);
                    path = path.Remove(path.Length - 1);
                }
            }
        }
    }
}
