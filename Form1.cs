using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Tic_Tac_Toe
{
    
    public partial class Tic_Tac_Toe : Form
    {
        string[,] cells = new string[3, 3];
        bool gameOver = false;
        public int r = 1;
        public Tic_Tac_Toe()
        {
            InitializeComponent();
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
            ResetBoard();
            this.Paint += paint;
            pictureBox1.Click += Tic_Tac_Toe_Click;
            pictureBox1.Paint += paint;
        }
        private void ResetBoard()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    cells[row, col] = "empty";
                }
            }
            player.Text = "Player 1:";
            gameOver = false;
            pictureBox1.Refresh();
        }
        private Image GetImage(string cellState)
        {
            if (cellState == "X")
                return Properties.Resources.X;
            else if (cellState == "O")
                return Properties.Resources.O;
            else
                return Properties.Resources.question_mark_96;
        }
        private bool CheckWin(string playerSymbol)
        {
            for (int row = 0; row < 3; row++)
            {
                if (cells[row, 0] == playerSymbol && cells[row, 1] == playerSymbol && cells[row, 2] == playerSymbol)
                    return true;
            }

            for (int col = 0; col < 3; col++)
            {
                if (cells[0, col] == playerSymbol && cells[1, col] == playerSymbol && cells[2, col] == playerSymbol)
                    return true;
            }

            if (cells[0, 0] == playerSymbol && cells[1, 1] == playerSymbol && cells[2, 2] == playerSymbol)
                return true;
            if (cells[0, 2] == playerSymbol && cells[1, 1] == playerSymbol && cells[2, 0] == playerSymbol)
                return true;
            return false;
        }
        private bool IsBoardFull()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (cells[row, col] == "empty")
                        return false;
                }
            }
            return true;
        }
        private void paint(object sender, PaintEventArgs e)
        {
            Pen p = new Pen(Color.Black, 3);
            int x = 350;
            int y = 150;
            int size = 300;
            int cell = size / 3;
            e.Graphics.DrawRectangle(p, x, y, size, size);
            e.Graphics.DrawLine(p, x + cell, y, x + cell, y + size);
            e.Graphics.DrawLine(p, x + cell * 2, y, x + cell * 2, y + size);
            e.Graphics.DrawLine(p, x, y + cell, x + size, y + cell);
            e.Graphics.DrawLine(p, x, y + cell * 2, x + size, y + cell * 2);
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    int posX = x + col * cell;
                    int posY = y + row * cell;
                    Image img = GetImage(cells[row, col]);
                    e.Graphics.DrawImage(img, posX, posY, cell, cell);
                }
            }
        }
        private void Tic_Tac_Toe_Click(object sender, EventArgs e)
        {

            if (gameOver)
                return;
            int startX = 350;
            int startY = 150;
            int size = 300;
            int cell = size / 3;
            MouseEventArgs m = (MouseEventArgs)e;
            Point pos = m.Location;
            if (pos.X < startX || pos.X > startX + size || pos.Y < startY || pos.Y > startY + size)
                return;
            int col = (pos.X - startX) / cell;
            int row = (pos.Y - startY) / cell;
            if (cells[row, col] != "empty")
                return;
            string currentPlayer;
            if (player.Text == "Player 1:")
            {
                cells[row, col] = "X";
                currentPlayer = "X";
                player.Text = "Player 2:";
            }
            else
            {
                cells[row, col] = "O";
                currentPlayer = "O";
                player.Text = "Player 1:";
            }
            pictureBox1.Refresh();

            if (CheckWin(currentPlayer))
            {
                MessageBox.Show(player.Text == "Player 1:" ? "Player 2 Wins!" : "Player 1 Wins!");
                gameOver = true;
                return;
            }

            if (IsBoardFull())
            {
                MessageBox.Show("It's a Draw!");
                gameOver = true;
            }
            
            
        }
        private void button1_Click(object sender, EventArgs e)
        {
            
            ResetBoard();
            r++;
            label2.Text = "Round " + (r);
        }
    }
}