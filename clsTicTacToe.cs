using System;
using System.Collections.Generic;
using System.Text;

namespace CS3280Assignment4
{
    /// <summary>
    /// Business logic class for Tic-Tac-Toe game
    /// Handles game rules, win detection, tie detection, and score tracking
    /// </summary>
    public class clsTicTacToe
    {
        #region Attributes

        /// <summary>
        /// 3x3 array representing the game board
        /// Empty string = empty space, X = Player 1, O = Player 2
        /// </summary>
        private string[,] saBoard;

        /// <summary>
        /// Number of wins for Player 1
        /// </summary>
        private int iPlayer1Wins;

        /// <summary>
        /// Number of wins for Player 2
        /// </summary>
        private int iPlayer2Wins;

        /// <summary>
        /// Number of tied games
        /// </summary>
        private int iTies;

        /// <summary>
        /// Current player's turn (1 or 2)
        /// </summary>
        private int iCurrentPlayer;

        /// <summary>
        /// Stores which winning move occurred
        /// </summary>
        private WinningMove eWinningMove;

        /// <summary>
        /// Enum to represent different winning combinations
        /// </summary>
        private enum WinningMove
        {
            Row1,
            Row2,
            Row3,
            Column1,
            Column2,
            Column3,
            Diagonal1,
            Diagonal2,
            None
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor - Initializes the game board and scores
        /// </summary>
        public clsTicTacToe()
        {
            saBoard = new string[3, 3];
            iPlayer1Wins = 0;
            iPlayer2Wins = 0;
            iTies = 0;
            iCurrentPlayer = 1;
            eWinningMove = WinningMove.None;
            InitializeBoard();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the game board
        /// </summary>
        public string[,] Board
        {
            get { return saBoard; }
            set { saBoard = value; }
        }

        /// <summary>
        /// Gets the number of Player 1 wins
        /// </summary>
        public int Player1Wins
        {
            get { return iPlayer1Wins; }
        }

        /// <summary>
        /// Gets the number of Player 2 wins
        /// </summary>
        public int Player2Wins
        {
            get { return iPlayer2Wins; }
        }

        /// <summary>
        /// Gets the number of tied games
        /// </summary>
        public int Ties
        {
            get { return iTies; }
        }

        /// <summary>
        /// Gets or sets the current player (1 or 2)
        /// </summary>
        public int CurrentPlayer
        {
            get { return iCurrentPlayer; }
            set { iCurrentPlayer = value; }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Initializes the board with empty spaces
        /// </summary>
        public void InitializeBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    saBoard[i, j] = "";
                }
            }
            iCurrentPlayer = 1;
            eWinningMove = WinningMove.None;
        }

        /// <summary>
        /// Makes a move on the board at the specified position
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
        public bool MakeMove(int row, int col)
        {
            if (string.IsNullOrEmpty(saBoard[row, col]))
            {
                saBoard[row, col] = iCurrentPlayer == 1 ? "X" : "O";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Switches to the other player's turn
        /// </summary>
        public void SwitchPlayer()
        {
            iCurrentPlayer = iCurrentPlayer == 1 ? 2 : 1;
        }

        /// <summary>
        /// Checks if there is a winning move on the board
        /// </summary>
        /// <returns>True if a player has won, false otherwise</returns>
        public bool IsWinningMove()
        {
            return IsHorizontalWin() || IsVerticalWin() || IsDiagonalWin();
        }

        /// <summary>
        /// Checks if the game is a tie (board is full with no winner)
        /// </summary>
        /// <returns>True if the game is tied, false otherwise</returns>
        public bool IsTie()
        {
            if (IsWinningMove())
            {
                return false;
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (string.IsNullOrEmpty(saBoard[i, j]))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Increments the win count for the current player
        /// </summary>
        public void IncrementWins()
        {
            if (iCurrentPlayer == 1)
            {
                iPlayer1Wins++;
            }
            else
            {
                iPlayer2Wins++;
            }
        }

        /// <summary>
        /// Increments the tie count
        /// </summary>
        public void IncrementTies()
        {
            iTies++;
        }

        /// <summary>
        /// Resets all statistics (wins and ties)
        /// </summary>
        public void ResetStatistics()
        {
            iPlayer1Wins = 0;
            iPlayer2Wins = 0;
            iTies = 0;
        }

        /// <summary>
        /// Gets the winning move pattern that occurred
        /// </summary>
        /// <returns>The winning move</returns>
        public string GetWinningMove()
        {
            return eWinningMove.ToString();
        }

        
        /// <summary>
        /// Checks for a horizontal winning pattern
        /// </summary>
        /// <returns>True if there is a horizontal win, false otherwise</returns>
        private bool IsHorizontalWin()
        {
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(saBoard[i, 0]) &&
                    saBoard[i, 0] == saBoard[i, 1] &&
                    saBoard[i, 1] == saBoard[i, 2])
                {
                    eWinningMove = (WinningMove)i; // Row1, Row2, or Row3
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Checks for a vertical winning pattern
        /// </summary>
        /// <returns>True if there is a vertical win, false otherwise</returns>
        private bool IsVerticalWin()
        {
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(saBoard[0, i]) &&
                    saBoard[0, i] == saBoard[1, i] &&
                    saBoard[1, i] == saBoard[2, i])
                {
                    eWinningMove = (WinningMove)(i + 3); // Column1, Column2, or Column3
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Checks for a diagonal winning pattern
        /// </summary>
        /// <returns>True if there is a diagonal win, false otherwise</returns>
        private bool IsDiagonalWin()
        {
            // Top-left to bottom-right diagonal
            if (!string.IsNullOrEmpty(saBoard[0, 0]) &&
                saBoard[0, 0] == saBoard[1, 1] &&
                saBoard[1, 1] == saBoard[2, 2])
            {
                eWinningMove = WinningMove.Diagonal1;
                return true;
            }

            // Top-right to bottom-left diagonal
            if (!string.IsNullOrEmpty(saBoard[0, 2]) &&
                saBoard[0, 2] == saBoard[1, 1] &&
                saBoard[1, 1] == saBoard[2, 0])
            {
                eWinningMove = WinningMove.Diagonal2;
                return true;
            }

            return false;
        }

        #endregion
    }
}