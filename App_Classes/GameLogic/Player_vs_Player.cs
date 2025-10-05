using Connect_4.App_Classes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_4.App_Classes.GameLogic
{
    public class Player_vs_Player : IGameMode
    {
        private readonly Player player1;
        private readonly Player player2;
        private Player currentPlayer;
        
        public Player_vs_Player( Player p1 , Player p2)
        {
            player1 = p1;
            player2 = p2;
            currentPlayer = p1;
        }

        public int ComputerMove()
        {
            return -1;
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
            return false;
        }

        public void SwitchTurn()
        {
            currentPlayer = (currentPlayer == player1) ? player2 : player1;
        }
    }
}
