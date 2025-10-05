using Connect_4.App_Classes.GameLogic;
using Connect_4.App_Classes.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Connect_4
{
    public partial class frmGame : Form
    {

        private Board gameBoard;
        private IGameMode gameMode;
        private Player player1;
        private Player player2;
        private Button[,] cells;

        public frmGame(GameMode gm, Player p1, Player p2)
        {
            InitializeComponent();

            player1 = p1;
            player2 = p2;
            this.gameBoard = new Board();
            if (gm == GameMode.Player_vs_Player)
            {
                this.gameMode = new Player_vs_Player(player1, player2);
            }
            else
            {
                this.gameMode = new Player_vs_Computer(player1, gameBoard);
            }
            fnInit();
            statusLabel.Text = $"{gameMode.GetCurrentPlayerName()}'s Turn";

        }

        #region Functions 
        private void fnInit()
        {
            cells = new Button[5, 5];
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Button cell = new Button
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.FromArgb(78, 86, 192),
                        FlatStyle = FlatStyle.Flat,
                        Margin = new Padding(5),
                        Tag = col
                    };
                    cell.FlatAppearance.BorderSize = 0;
                    cell.Click += Cell_Click;

                    cells[row, col] = cell;
                    tableLayoutPanel1.Controls.Add(cell, col, row);
                }
            }
        }

        private void MakeMove(int col)
        {
            int row = gameBoard.GetLowestEmptyRow(col);

            if (row == -1)
            {
                MessageBox.Show("Column is full! Choose another column.", "Invalid Move",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int currentPlayerId = gameMode.GetCurrentPlayerId();
            gameBoard.SetCell(row, col, currentPlayerId);

            // Update UI
            Color playerColor = currentPlayerId == 1 ? player1.Color : player2.Color;
            cells[row, col].BackColor = playerColor;

            // Check for winner
            if (gameBoard.CheckWin(currentPlayerId))
            {
                MessageBox.Show($"{gameMode.GetCurrentPlayerName()} wins!", "Game Over",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisableAllCells();
                return;
            }

            // Check for draw
            if (gameBoard.IsFull())
            {
                MessageBox.Show("It's a draw!", "Game Over",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Switch player
            gameMode.SwitchTurn();
            statusLabel.Text = $"{gameMode.GetCurrentPlayerName()}'s Turn";

            // If computer's turn, start timer
            if (gameMode.IsComputerTurn())
            {
                DisableAllCells();
                ComputerMoveTimer.Start();
            }
        }
        private void DisableAllCells()
        {
            foreach (Button cell in cells)
            {
                cell.Enabled = false;
            }
        }
        private void EnableAllCells()
        {
            foreach (Button cell in cells)
            {
                cell.Enabled = true;
            }
        }
        #endregion
        private void Cell_Click(object? sender, EventArgs e)
        {
            if (gameMode.IsComputerTurn())
                return;

            Button clickedCell = (Button)sender;
            int col = (int)clickedCell.Tag;

            MakeMove(col);
        }

        private void frmGame_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ComputerMoveTimer_Tick(object sender, EventArgs e)
        {
            ComputerMoveTimer.Stop();

            int computerCol = gameMode.ComputerMove();
            if (computerCol != -1)
            {
                MakeMove(computerCol);
            }

            EnableAllCells();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gameBoard.Reset();

            foreach (Button cell in cells)
            {
                cell.BackColor = Color.FromArgb(78, 86, 192);
                cell.Enabled = true;
            }

            // Reset to player 1
            if (gameMode is Player_vs_Player)
            {
                gameMode = new Player_vs_Player(player1, player2);
            }
            else
            {
                gameMode = new Player_vs_Computer(player1, gameBoard);
            }

            statusLabel.Text = $"{gameMode.GetCurrentPlayerName()}'s Turn";
        }
    }
}
