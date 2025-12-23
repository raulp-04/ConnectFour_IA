/**************************************************************************
 *                                                                        *
 *  Copyright:   (c) 2025, Parasca Raul, Galusca Mihnea                   *
 *  Description: Connect Four game using Minimax                          *
 *                                                                        *
 *  This code and information is provided "as is" without warranty of     *
 *  any kind, either expressed or implied, including but not limited      *
 *  to the implied warranties of merchantability or fitness for a         *
 *  particular purpose. You are free to use this source code in your      *
 *  applications as long as the original copyright notice is included.    *
 *                                                                        *
 **************************************************************************/

using System;
using System.Drawing;
using System.Windows.Forms;

/* ce mai trebuie adaugat!!
    o pagina de inceput pentru a alege 1. DIMENSIUNEA JOCULUI : 6x7 cea mai buna da sa mai bagam 2 asa cum mai exista, 5x6 si un 8x9 sau cv
    2. si dificultatea AI ului, depth ul minimaxului practic
    poti doar schimba variabilele row, col pt 1. (grija ca mai are si clasa BOARD tot asa niste variabile row col sa le schimbi si pe alea);si la a doua doar la depth poti umbla
    in rest e cam gata, mai trb documentatia da aia o rezolvam rapid. (PS am facut eu toate desenele asta asa sa ma laud in pixart)
*/
namespace SimpleCheckers
{
    public partial class MainForm : Form
    {
        private Board _board;
        private PlayerType _currentPlayer; // om sau calculator
        private Bitmap _imgEmpty, _imgRed, _imgGreen;
        private const int Rows = 6;
        private const int Cols = 7;
        private const int CellSize = 100;
        public MainForm()
        {
            InitializeComponent();

            try
            {
                _imgEmpty = (Bitmap)Image.FromFile("grid_empty.png");
                _imgRed = (Bitmap)Image.FromFile("grid_red.png");
                _imgGreen = (Bitmap)Image.FromFile("grid_green.png");
            }
            catch
            {
                MessageBox.Show("Nu se poate incarca una din imagini.");
                Environment.Exit(1);
            }

            _board = new Board();
            _currentPlayer = PlayerType.None;

            int boardWidth = Cols * CellSize;  
            int boardHeight = Rows * CellSize; 

            this.pictureBoxBoard.Size = new System.Drawing.Size(boardWidth, boardHeight);

            int menuHeight = 0;
            if (this.MainMenuStrip != null)
            {
                menuHeight = this.MainMenuStrip.Height;
                this.pictureBoxBoard.Location = new Point(0, menuHeight);
            }

            this.ClientSize = new System.Drawing.Size(boardWidth, boardHeight + menuHeight);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            pictureBoxBoard.Refresh();
            ComputerMove();
        }

        private void pictureBoxBoard_Paint(object sender, PaintEventArgs e)
        {
            // ... codul de desenare ...
            for (int x = 0; x < Board.Cols; x++)
            {
                for (int y = 0; y < Board.Rows; y++)
                {
                    int posX = x * CellSize;
                    int posY = (Board.Rows - 1 - y) * CellSize; // Y inversat pt desenare

                    int val = _board.Grid[x, y];

                    if (val == 0)
                        e.Graphics.DrawImage(_imgEmpty, posX, posY, CellSize, CellSize);
                    else if (val == 1) // Human
                        e.Graphics.DrawImage(_imgGreen, posX, posY, CellSize, CellSize);
                    else if (val == 2) // Computer
                        e.Graphics.DrawImage(_imgRed, posX, posY, CellSize, CellSize);
                }
            }
        }

        private void AnimateDrop(int column, int targetRow, PlayerType player)
        {
            Bitmap frameImg = (player == PlayerType.Human) ? _imgGreen : _imgRed;
            for (int currentY = Rows; currentY >= targetRow; currentY--)
            {
                using (Graphics g = pictureBoxBoard.CreateGraphics())
                {
                    pictureBoxBoard.Refresh();
                    int screenX = column * CellSize;
                    int screenY = (Rows - 1 - currentY) * CellSize;

                    g.DrawImage(frameImg, screenX, screenY, CellSize, CellSize);
                }
                System.Threading.Thread.Sleep(80);
            }
        }

        private void pictureBoxBoard_MouseUp(object sender, MouseEventArgs e)
        {
            if (_currentPlayer != PlayerType.Human) return;

            int col = e.X / CellSize;

            if (col >= 0 && col < Cols)
            {
                int row = _board.GetNextAvailableRow(col);

                if (row != -1)
                {
                    _currentPlayer = PlayerType.None;

                    AnimateDrop(col, row, PlayerType.Human);

                    _board = _board.MakeMove(col, (int)PlayerType.Human);

                    pictureBoxBoard.Refresh();

                    bool end;
                    PlayerType winner;
                    _board.CheckFinish(out end, out winner);

                    if (end)
                    {
                        CheckFinish();
                    }
                    else
                    {
                        _currentPlayer = PlayerType.Computer;
                        ComputerMove();
                    }
                }
            }
        }

        private void ComputerMove()
        {
            Board nextBoard = Minimax.FindNextBoard(_board);

            if (nextBoard == null) return;

            int chosenCol = -1;
            int chosenRow = -1;

            for (int c = 0; c < Cols; c++)
            {
                for (int r = 0; r < Rows; r++)
                {
                    if (_board.Grid[c, r] == 0 && nextBoard.Grid[c, r] == (int)PlayerType.Computer)
                    {
                        chosenCol = c;
                        chosenRow = r;
                        break;
                    }
                }
                if (chosenCol != -1) break;
            }

            if (chosenCol != -1)
            {
                AnimateDrop(chosenCol, chosenRow, PlayerType.Computer);

                _board = nextBoard;
                pictureBoxBoard.Refresh();
            }

            CheckFinish();

            bool end; PlayerType winner;
            _board.CheckFinish(out end, out winner);
            if (!end)
            {
                _currentPlayer = PlayerType.Human;
            }
        }

        private void CheckFinish()
        {
            bool end; PlayerType winner;
            _board.CheckFinish(out end, out winner);

            if (end)
            {
                if (winner == PlayerType.Computer)
                {
                    MessageBox.Show("Calculatorul a castigat!");
                    _currentPlayer = PlayerType.None;
                }
                else if (winner == PlayerType.Human)
                {
                    MessageBox.Show("Ai castigat!");
                    _currentPlayer = PlayerType.None;
                }
            }
        }

        private void jocNouToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            _board = new Board();
            _currentPlayer = PlayerType.Computer;
            ComputerMove();
        }

        private void despreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            const string copyright =
                "Connect Four\r\n" +
                "(c)2025 Parasca Raul, Galusca Mihnea\r\n";

            MessageBox.Show(copyright, "Despre jocul Connect Four");
        }

        private void iesireToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}