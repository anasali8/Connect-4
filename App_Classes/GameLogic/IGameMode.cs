using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_4.App_Classes.GameLogic
{
    public enum GameMode { Player_vs_Player, Player_vs_Computer }
    public interface IGameMode
    {
        bool IsComputerTurn();
        int ComputerMove();
        void SwitchTurn();
        int GetCurrentPlayerId();
        string GetCurrentPlayerName();

        //void StartGame();
        //void EndGame();
        //int MakeMove(int column);
        //bool CheckWin(int playerId);
        //bool IsDraw();
    }
}
