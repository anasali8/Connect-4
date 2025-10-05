using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect_4.App_Classes.Models
{
    public class Board
    {
        private int rows;
        private int columns;
        private int[,] GameBoard;

        public Board(int rows = 5, int columns = 5)
        {
            this.rows = rows;
            this.columns = columns;
            GameBoard = new int[rows, columns];
        }

        public int GetCell(int row, int column)
        {
            return GameBoard[row, column];
        }

        public int SetCell(int row, int column, int playerId)
        {
            return GameBoard[row, column] = playerId;
        }

        public int GetLowestEmptyRow(int column)
        {
            for (int row = rows - 1; row >= 0; row--)
            {
                if (GameBoard[row, column] == 0)
                {
                    return row;
                }
            }
            return -1;
        }

        public bool IsFull(int vCol)
        {
            return GameBoard[0, vCol] != 0;
        }
        public bool IsFull()
        {
            for (int col = 0; col < columns; col++)
            {
                if (GameBoard[0, col] == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public bool CheckWin(int playerId)
        {
            // Check horizontal
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col <= columns - 4; col++)
                {
                    if (GameBoard[row, col] == playerId &&
                        GameBoard[row, col + 1] == playerId &&
                        GameBoard[row, col + 2] == playerId &&
                        GameBoard[row, col + 3] == playerId)
                    {
                        return true;
                    }
                }
            }
            // Check vertical
            for (int col = 0; col < columns; col++)
            {
                for (int row = 0; row <= rows - 4; row++)
                {
                    if (GameBoard[row, col] == playerId &&
                        GameBoard[row + 1, col] == playerId &&
                        GameBoard[row + 2, col] == playerId &&
                        GameBoard[row + 3, col] == playerId)
                    {
                        return true;
                    }
                }
            }

            // Check diagonal (bottom-left to top-right)
            for (int row = 3; row < rows; row++)
            {
                for (int col = 0; col <= columns - 4; col++)
                {
                    if (GameBoard[row, col] == playerId &&
                        GameBoard[row - 1, col + 1] == playerId &&
                        GameBoard[row - 2, col + 2] == playerId &&
                        GameBoard[row - 3, col + 3] == playerId)
                    {
                        return true;
                    }
                }
            }
            // Check diagonal (top-left to bottom-right)
            for (int row = 0; row <= rows - 4; row++)
            {
                for (int col = 0; col <= columns - 4; col++)
                {
                    if (GameBoard[row, col] == playerId &&
                        GameBoard[row + 1, col + 1] == playerId &&
                        GameBoard[row + 2, col + 2] == playerId &&
                        GameBoard[row + 3, col + 3] == playerId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public void Reset()
        {
            GameBoard = new int[rows, columns];
        }


    }
}
