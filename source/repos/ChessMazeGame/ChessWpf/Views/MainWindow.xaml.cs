using ChessMazeGame.Models;
using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;
using ChessWpf.Services;
using ChessWPF.Controllers;
using ChessWPF.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace ChessWpf.Views
{
    // Record type for status log entries
    public record StatusEntry(string Message, DateTime Timestamp)
    {
        public override string ToString() => $"[{Timestamp:HH:mm:ss}] {Message}";
    }

    // Structure type for timer info
    public struct TimerInfo
    {
        public int Seconds { get; set; }
        public string Formatted => TimeSpan.FromSeconds(Seconds).ToString(@"mm\:ss");
    }

    public partial class MainWindow : Window
    {
        private WpfGameController controller;
        private List<Level> levels;
        private readonly GamePersistenceService persistenceService;

        // Timer
        private DispatcherTimer gameTimer;
        private TimerInfo timerInfo;  // replaced elapsedSeconds

        public MainWindow()
        {
            InitializeComponent();

            var fileService = new FileService();
            persistenceService = new GamePersistenceService(fileService);

            // Load levels and start first level
            LoadAllLevels();
            InitializeGame(levels.Count > 0 ? levels[0] : null);

            // Hook up UI buttons
            SaveButton.Click += (s, e) => SaveGame();
            LoadButton.Click += (s, e) => LoadGame();
            UndoButton.Click += (s, e) => UndoMove();
            RestartButton.Click += (s, e) => RestartLevel();
        }

        // Helper message function using Named & Optional Arguments
        private void ShowMessage(string message, string title = "Chess Maze", MessageBoxImage icon = MessageBoxImage.Information)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, icon);
        }

        // Save current game
        private void SaveGame()
        {
            if (controller == null) return;

            string saveFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
            Directory.CreateDirectory(saveFolder);

            string path = Path.Combine(saveFolder, $"save_level{controller.Model.CurrentLevel.Id}.json");
            persistenceService.Save(controller.Model, path);

            LogStatus($"Game saved for Level {controller.Model.CurrentLevel.Id}");

            ShowMessage($"Level {controller.Model.CurrentLevel.Id} saved!");
        }

        // Load saved game
        private void LoadGame()
        {
            if (controller == null) return;

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves",
                $"save_level{controller.Model.CurrentLevel.Id}.json");

            if (persistenceService.Load(controller.Model, path, controller.Model.CurrentLevel))
            {
                controller.SetMoveCount(controller.Model.GetMoveCount());

                DrawBoard();
                timerInfo.Seconds = controller.Model.ElapsedTimeSeconds;
                StartTimer();

                MoveCountText.Text = controller.MoveCount.ToString();

                LogStatus($"Game loaded for Level {controller.Model.CurrentLevel.Id}");

                ShowMessage(
                    message: $"Level {controller.Model.CurrentLevel.Id} loaded!",
                    icon: MessageBoxImage.Warning
                );
            }
            else
            {
                ShowMessage("No save found for this level.", icon: MessageBoxImage.Error);
            }
        }

        // Load all levels from folder
        private void LoadAllLevels()
        {
            levels = new List<Level>();
            string levelsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Levels");
            Directory.CreateDirectory(levelsFolder);

            foreach (var file in Directory.GetFiles(levelsFolder, "*.json"))
            {
                var level = LevelLoader.LoadFromFile(file);
                if (level != null)
                    levels.Add(level);
            }

            LevelListBox.ItemsSource = levels;
            if (levels.Count > 0)
                LevelListBox.SelectedIndex = 0;
        }

        // Initialize a level
        private void InitializeGame(Level level)
        {
            if (level == null)
            {
                ShowMessage("No level found!", icon: MessageBoxImage.Error);
                return;
            }

            var game = new Game(level, 0);
            controller = new WpfGameController(game, new MoveValidator());

            timerInfo.Seconds = controller.Model.ElapsedTimeSeconds;
            StartTimer();

            controller.LevelCompleted += OnLevelCompleted;

            DrawBoard();
        }

        // Handle level selection
        private void LevelListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LevelListBox.SelectedItem is Level selectedLevel)
                InitializeGame(selectedLevel);
        }

        // Draw board and pieces
        private void DrawBoard()
        {
            BoardGrid.Children.Clear();
            BoardGrid.RowDefinitions.Clear();
            BoardGrid.ColumnDefinitions.Clear();

            int rows = controller.Model.CurrentLevel.Board.Rows;
            int cols = controller.Model.CurrentLevel.Board.Columns;

            for (int r = 0; r < rows; r++)
                BoardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            for (int c = 0; c < cols; c++)
                BoardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var pos = new Position(r, c);
                    var piece = controller.GetPieceAt(pos);

                    var square = new Border
                    {
                        Background = ((r + c) % 2 == 0) ? Brushes.Beige : Brushes.Brown,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(1)
                    };

                    if (piece.Type != PieceType.Empty)
                        square.Child = new Image { Source = GetPieceImage(piece), Stretch = Stretch.Uniform };

                    if (pos.Equals(controller.Model.CurrentLevel.EndPosition))
                    {
                        square.BorderBrush = Brushes.Gold;
                        square.BorderThickness = new Thickness(5);
                    }
                    if (pos.Equals(controller.Model.CurrentLevel.Player.CurrentPosition))
                    {
                        square.BorderBrush = Brushes.LimeGreen;
                        square.BorderThickness = new Thickness(5);
                    }

                    square.MouseLeftButtonDown += (s, e) =>
                    {
                        if (controller.MovePlayerTo(pos))
                        {
                            DrawBoard();
                            MoveCountText.Text = controller.MoveCount.ToString();
                            LogStatus($"Player moved to {pos.Row},{pos.Column}");
                        }
                    };

                    Grid.SetRow(square, r);
                    Grid.SetColumn(square, c);
                    BoardGrid.Children.Add(square);
                }
            }

            MoveCountText.Text = controller.MoveCount.ToString();
        }

        // Get piece image
        private ImageSource GetPieceImage(IPiece piece)
        {
            if (piece == null || piece.Type == PieceType.Empty) return null;

            string color = piece.IsWhite ? "white" : "black";
            string name = piece.Type.ToString().ToLower();
            string path = $"pack://application:,,,/Resources/Images/{color}-{name}.png";

            try { return new BitmapImage(new Uri(path)); }
            catch { return null; }
        }

        // Log a status message using record type
        private void LogStatus(string message)
        {
            if (StatusListBox != null)
            {
                var entry = new StatusEntry(message, DateTime.Now);
                StatusListBox.Items.Add(entry);
                StatusListBox.ScrollIntoView(entry);
            }
        }

        // Start or restart timer
        private void StartTimer()
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
                gameTimer.Tick -= GameTimer_Tick;
            }

            TimerText.Text = timerInfo.Formatted;

            gameTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        // Timer tick event
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timerInfo.Seconds++;
            controller.Model.ElapsedTimeSeconds = timerInfo.Seconds;
            TimerText.Text = timerInfo.Formatted;
        }

        // Handle level completion
        private async void OnLevelCompleted()
        {
            gameTimer?.Stop();

            try
            {
                var player = new SoundPlayer(@"Resources\Sounds\winSound.wav");
                player.Play();
            }
            catch (Exception ex) when (ex is FileNotFoundException)
            {
                ShowMessage("Sound file missing!", icon: MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error playing sound: {ex.Message}", icon: MessageBoxImage.Error);
            }

            await Task.Delay(500);

            ShowMessage(
                message: $"Congratulations! You finished Level {controller.Model.CurrentLevel.Id} in {TimerText.Text}!",
                title: "Level Complete",
                icon: MessageBoxImage.None
            );

            LogStatus($"Level {controller.Model.CurrentLevel.Id} completed!");
        }

        // Undo last move
        private void UndoMove()
        {
            if (controller != null && controller.UndoLastMove())
            {
                DrawBoard();
                MoveCountText.Text = controller.MoveCount.ToString();
                LogStatus("Player undid last move");
            }
            else
            {
                ShowMessage("No move to undo!", icon: MessageBoxImage.Error);
            }
        }

        // Restart current level
        private void RestartLevel()
        {
            if (controller == null) return;

            controller.ResetLevel();
            timerInfo.Seconds = 0;
            StartTimer();
            DrawBoard();

            MoveCountText.Text = controller.MoveCount.ToString();

            LogStatus($"Level {controller.Model.CurrentLevel.Id} restarted");
        }
    }
}
