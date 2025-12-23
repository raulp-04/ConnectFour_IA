using System;
namespace SimpleCheckers
{
    public partial class Minimax
    {
        private static Random _rand = new Random();
        private const int MaxDepth = 6; //ajusteaza pentru dificultate

        public static Board FindNextBoard(Board currentBoard)
        {
            double bestScore = double.NegativeInfinity;
            Board bestBoard = null;

            // generam mutarile posibile pt calc
            for (int col = 0; col < Board.Cols; col++)
            {
                if (currentBoard.GetNextAvailableRow(col) != -1)
                {
                    Board nextPossible = currentBoard.MakeMove(col, (int)PlayerType.Computer);

                    double score = MinimaxValue(nextPossible, MaxDepth, double.NegativeInfinity, double.PositiveInfinity, false);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestBoard = nextPossible;
                    }
                }
            }

            return bestBoard ?? currentBoard;
        }

        private static double MinimaxValue(Board board, int depth, double alpha, double beta, bool isMaximizing)
        {
            bool end;
            PlayerType winner;
            board.CheckFinish(out end, out winner);

            if (end || depth == 0)
            {
                if (winner == PlayerType.Computer) return 10000 + depth; // castig rapid
                if (winner == PlayerType.Human) return -10000 - depth; // evitarea pierderii rapide
                if (end && winner == PlayerType.None) return 0; // egal

                return EvaluateBoard(board);
            }

            if (isMaximizing)
            {
                double maxVal = double.NegativeInfinity;
                for (int col = 0; col < Board.Cols; col++)
                {
                    if (board.GetNextAvailableRow(col) != -1)
                    {
                        double val = MinimaxValue(board.MakeMove(col, (int)PlayerType.Computer), depth - 1, alpha, beta, false);
                        maxVal = Math.Max(maxVal, val);
                        alpha = Math.Max(alpha, val);
                        if (beta <= alpha) break; // Pruning
                    }
                }
                return maxVal;
            }
            else
            {
                double minVal = double.PositiveInfinity;
                for (int col = 0; col < Board.Cols; col++)
                {
                    if (board.GetNextAvailableRow(col) != -1)
                    {
                        double val = MinimaxValue(board.MakeMove(col, (int)PlayerType.Human), depth - 1, alpha, beta, true);
                        minVal = Math.Min(minVal, val);
                        beta = Math.Min(beta, val);
                        if (beta <= alpha) break; // Pruning
                    }
                }
                return minVal;
            }
        }
        private static double EvaluateBoard(Board b)
        {
            double score = 0;

            // Strategie: preferam centrul tablei
            for (int r = 0; r < Board.Rows; r++)
            {
                if (b.Grid[3, r] == (int)PlayerType.Computer) score += 3;
                if (b.Grid[3, r] == (int)PlayerType.Human) score -= 3;
            }
            score += (_rand.NextDouble() * 2 - 1);

            return score;
        }
    }
}