using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CS3280Assignment4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// Main UI window for Tic-Tac-Toe game
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Attributes

        /// <summary>
        /// Instance of the Tic-Tac-Toe game logic class
        /// </summary>
        private clsTicTacToe TicTacToe;

        /// <summary>
        /// Flag to track if a game has been started
        /// </summary>
        private bool bGameHasStarted;

        /// <summary>
        /// Flag to track if the game is over
        /// </summary>
        private bool bGameIsOver;

        /// <summary>
        /// Array of all game board buttons for easy access
        /// </summary>
        private Button[,] boardButtons;

        #endregion

        #region Constructor

        /// <summary>
        /// Constructor - Initializes the window and game
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            TicTacToe = new clsTicTacToe();
            bGameHasStarted = false;
            bGameIsOver = false;
            InitializeBoardButtons();
            UpdateStatisticsDisplay();
            txtboxGameStatus.Text = "Click 'Start Game' to begin!";
        }

        #endregion

        #region Initialization Methods

        /// <summary>
        /// Initializes the 2D array of board buttons and attaches click handlers
        /// </summary>
        private void InitializeBoardButtons()
        {
            boardButtons = new Button[3, 3];

            // Map buttons to 2D array (row, column)
            // Row 0 (Top row)
            boardButtons[0, 0] = btn07;
            boardButtons[0, 1] = btn08;
            boardButtons[0, 2] = btn09;

            // Row 1 (Middle row)
            boardButtons[1, 0] = btn04;
            boardButtons[1, 1] = btn05;
            boardButtons[1, 2] = btn06;

            // Row 2 (Bottom row)
            boardButtons[2, 0] = btn01;
            boardButtons[2, 1] = btn02;
            boardButtons[2, 2] = btn03;

            // Attach the same click handler to all buttons
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    boardButtons[i, j].Click += PlayerMoveClick;
                }
            }
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Unified click handler for all board buttons
        /// Handles player moves and game logic
        /// </summary>
        /// <param name="sender">The button that was clicked</param>
        /// <param name="e">Event arguments</param>
        private void PlayerMoveClick(object sender, RoutedEventArgs e)
        {
            // Check if game has started
            if (!bGameHasStarted)
            {
                txtboxGameStatus.Text = "Please click 'Start Game' first!";
                return;
            }

            // Check if game is over
            if (bGameIsOver)
            {
                txtboxGameStatus.Text = "Game is over! Click 'Start Game' to play again.";
                return;
            }

            // Find which button was clicked
            Button clickedButton = sender as Button;
            int row = -1;
            int col = -1;

            // Find the row and column of the clicked button
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (boardButtons[i, j] == clickedButton)
                    {
                        row = i;
                        col = j;
                        break;
                    }
                }
                if (row != -1) break;
            }

            // Check if the square is empty
            if (!string.IsNullOrEmpty(TicTacToe.Board[row, col]))
            {
                txtboxGameStatus.Text = "That space is already taken! Choose another.";
                return;
            }

            // Make the move
            TicTacToe.MakeMove(row, col);

            // Update the board display
            LoadBoard();

            // Check for a winning move
            if (TicTacToe.IsWinningMove())
            {
                HighlightWinningMove();
                TicTacToe.IncrementWins();
                UpdateStatisticsDisplay();
                txtboxGameStatus.Text = $"Player {TicTacToe.CurrentPlayer} ({(TicTacToe.CurrentPlayer == 1 ? "X" : "O")}) wins!";
                bGameIsOver = true;
                return;
            }

            // Check for a tie
            if (TicTacToe.IsTie())
            {
                TicTacToe.IncrementTies();
                UpdateStatisticsDisplay();
                txtboxGameStatus.Text = "It's a tie! Game over.";
                bGameIsOver = true;
                return;
            }

            // Switch to the other player
            TicTacToe.SwitchPlayer();
            txtboxGameStatus.Text = $"Player {TicTacToe.CurrentPlayer}'s turn ({(TicTacToe.CurrentPlayer == 1 ? "X" : "O")})";
        }

        /// <summary>
        /// Start Game button click handler
        /// Initializes a new game
        /// </summary>
        /// <param name="sender">The button that was clicked</param>
        /// <param name="e">Event arguments</param>
        private void btnStartGame_Click(object sender, RoutedEventArgs e)
        {
            // Start a new game
            bGameHasStarted = true;
            bGameIsOver = false;

            // Reset the board
            TicTacToe.InitializeBoard();

            // Reset the UI
            ResetColors();
            ResetLabels();
            LoadBoard();

            // Update game status
            txtboxGameStatus.Text = "Player 1's turn (X)";
        }

        /// <summary>
        /// Reset Statistics button click handler
        /// Resets all win/tie counters
        /// </summary>
        /// <param name="sender">The button that was clicked</param>
        /// <param name="e">Event arguments</param>
        private void btnResetStats_Click(object sender, RoutedEventArgs e)
        {
            TicTacToe.ResetStatistics();
            UpdateStatisticsDisplay();
            txtboxGameStatus.Text = "Statistics have been reset!";
        }

        #endregion

        #region UI Update Methods

        /// <summary>
        /// Updates the board button labels to match the game state
        /// </summary>
        private void LoadBoard()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    boardButtons[i, j].Content = TicTacToe.Board[i, j];

                    // Set font size for better visibility
                    boardButtons[i, j].FontSize = 36;
                    boardButtons[i, j].FontWeight = FontWeights.Bold;
                }
            }
        }

        /// <summary>
        /// Resets all button backgrounds to default color
        /// </summary>
        private void ResetColors()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    boardButtons[i, j].Background = Brushes.White;
                }
            }
        }

        /// <summary>
        /// Resets all button labels to empty strings
        /// </summary>
        private void ResetLabels()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    boardButtons[i, j].Content = "";
                }
            }
        }

        /// <summary>
        /// Updates the win/tie statistics display labels
        /// </summary>
        private void UpdateStatisticsDisplay()
        {
            lblPlayer1Win.Content = $"Player 1 Wins: {TicTacToe.Player1Wins}";
            lblPlayer2Win.Content = $"Player 2 Wins: {TicTacToe.Player2Wins}";
            lblTieCount.Content = $"Ties: {TicTacToe.Ties}";
        }

        /// <summary>
        /// Highlights the winning move by changing button backgrounds
        /// </summary>
        private void HighlightWinningMove()
        {
            string winningMove = TicTacToe.GetWinningMove();
            Brush highlightColor = Brushes.LightGreen;

            switch (winningMove)
            {
                case "Row1":
                    boardButtons[0, 0].Background = highlightColor;
                    boardButtons[0, 1].Background = highlightColor;
                    boardButtons[0, 2].Background = highlightColor;
                    break;
                case "Row2":
                    boardButtons[1, 0].Background = highlightColor;
                    boardButtons[1, 1].Background = highlightColor;
                    boardButtons[1, 2].Background = highlightColor;
                    break;
                case "Row3":
                    boardButtons[2, 0].Background = highlightColor;
                    boardButtons[2, 1].Background = highlightColor;
                    boardButtons[2, 2].Background = highlightColor;
                    break;
                case "Column1":
                    boardButtons[0, 0].Background = highlightColor;
                    boardButtons[1, 0].Background = highlightColor;
                    boardButtons[2, 0].Background = highlightColor;
                    break;
                case "Column2":
                    boardButtons[0, 1].Background = highlightColor;
                    boardButtons[1, 1].Background = highlightColor;
                    boardButtons[2, 1].Background = highlightColor;
                    break;
                case "Column3":
                    boardButtons[0, 2].Background = highlightColor;
                    boardButtons[1, 2].Background = highlightColor;
                    boardButtons[2, 2].Background = highlightColor;
                    break;
                case "Diagonal1":
                    boardButtons[0, 0].Background = highlightColor;
                    boardButtons[1, 1].Background = highlightColor;
                    boardButtons[2, 2].Background = highlightColor;
                    break;
                case "Diagonal2":
                    boardButtons[0, 2].Background = highlightColor;
                    boardButtons[1, 1].Background = highlightColor;
                    boardButtons[2, 0].Background = highlightColor;
                    break;
            }
        }

        #endregion
    }
}