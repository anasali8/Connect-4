using Connect_4.App_Classes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_4.App_Classes.GameLogic
{
    public class Player_vs_Computer : IGameMode
    {
        private readonly Player player1;
        private readonly Player computerPlayer;
        private Player currentPlayer;
        private Board gameboard;
        private Random random;

        public Player_vs_Computer(Player p1, Board gb)
        {
            player1 = p1;
            computerPlayer = new Player(2, "Computer");
            currentPlayer = p1;
            gameboard = gb;
            random = new Random();

        }

        public int GetCurrentPlayerId()
        {
            return currentPlayer.Id;
        }

        public string GetCurrentPlayerName()
        {
            return currentPlayer.Name;
        }

        public bool IsComputerTurn()
        {
            return currentPlayer.Id == computerPlayer.Id;
        }

        public void SwitchTurn()
        {
            currentPlayer = (currentPlayer.Id == player1.Id) ? computerPlayer : player1;

        }

        public int ComputerMove()
        {
            // Try to win
            int winMove = FindWinningMove(computerPlayer.Id);
            if (winMove != -1) return winMove;

            // Block player from winning
            int blockMove = FindWinningMove(player1.Id);
            if (blockMove != -1) return blockMove;

            // Prefer center column
            if (!gameboard.IsFull(3))
                return 3;

            // Choose random available column
            List<int> availableColumns = new List<int>();
            for (int col = 0; col < 5; col++)
            {
                if (!gameboard.IsFull(col))
                    availableColumns.Add(col);
            }

            if (availableColumns.Count > 0)
                return availableColumns[random.Next(availableColumns.Count)];

            return -1;
        }

        private int FindWinningMove(int playerId)
        {
            for (int col = 0; col < 5; col++)
            {
                int row = gameboard.GetLowestEmptyRow(col);
                if (row != -1)
                {
                    // Simulate move
                    gameboard.SetCell(row, col, playerId);
                    bool isWinning = gameboard.CheckWin(row);
                    // Undo move
                    gameboard.SetCell(row, col, 0);

                    if (isWinning)
                        return col;
                }
            }
            return -1;
        }

    }
}
