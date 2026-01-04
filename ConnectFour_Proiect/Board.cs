namespace SimpleCheckers
{
    /// <summary>
    /// Reprezinta o configuratie a jocului (o tabla de joc) la un moment dat
    /// </summary>
    using System;
    using System.Collections.Generic;

    public enum PlayerType { None = 0, Human = 1, Computer = 2 }

    public class Board
    {
        public int Rows { get; private set; }
        public int Cols { get; private set; }

        public int[,] Grid { get; private set; }

        public Board(int rows, int cols)
        {
            this.Rows = rows;
            this.Cols = cols;
            Grid = new int[Cols, Rows]; 
        }

        public Board(int[,] oldGrid)
        {
            Grid = (int[,])oldGrid.Clone();
            Cols = Grid.GetLength(0);
            Rows = Grid.GetLength(1);
        }

        public int GetNextAvailableRow(int col)
        {
            if (col < 0 || col >= Cols) return -1;

            for (int r = 0; r < Rows; r++)
            {
                if (Grid[col, r] == 0) return r;
            }
            return -1; 
        }

        public Board MakeMove(int col, int playerVal)
        {
            Board newBoard = new Board(this.Grid);
            int row = newBoard.GetNextAvailableRow(col);
            if (row != -1)
            {
                newBoard.Grid[col, row] = playerVal;
            }
            return newBoard;
        }

        public void CheckFinish(out bool end, out PlayerType winner)
        {
            end = false;
            winner = PlayerType.None;

            for (int player = 1; player <= 2; player++)
            {
                if (CheckWinForPlayer(player))
                {
                    end = true;
                    winner = (PlayerType)player;
                    return;
                }
            }
            if (IsFull())
            {
                end = true;
                winner = PlayerType.None;
            }
        }

        private bool IsFull()
        {
            for (int x = 0; x < Cols; x++)
                if (Grid[x, Rows - 1] == 0) return false;
            return true;
        }

        private bool CheckWinForPlayer(int p)
        {
            // Orizontal
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols - 3; c++)
                    if (Grid[c, r] == p && Grid[c + 1, r] == p && Grid[c + 2, r] == p && Grid[c + 3, r] == p) return true;

            // Vertical
            for (int c = 0; c < Cols; c++)
                for (int r = 0; r < Rows - 3; r++)
                    if (Grid[c, r] == p && Grid[c, r + 1] == p && Grid[c, r + 2] == p && Grid[c, r + 3] == p) return true;

            // Diagonala principală /
            for (int c = 0; c < Cols - 3; c++)
                for (int r = 0; r < Rows - 3; r++)
                    if (Grid[c, r] == p && Grid[c + 1, r + 1] == p && Grid[c + 2, r + 2] == p && Grid[c + 3, r + 3] == p) return true;

            // Diagonala secundară \
            for (int c = 0; c < Cols - 3; c++)
                for (int r = 3; r < Rows; r++)
                    if (Grid[c, r] == p && Grid[c + 1, r - 1] == p && Grid[c + 2, r - 2] == p && Grid[c + 3, r - 3] == p) return true;

            return false;
        }

        public List<int> GetValidMoves()
        {
            List<int> moves = new List<int>();
            for (int c = 0; c < Cols; c++)
                if (GetNextAvailableRow(c) != -1) moves.Add(c);
            return moves;
        }
    }
}