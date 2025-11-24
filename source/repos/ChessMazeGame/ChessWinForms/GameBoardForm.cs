using ChessMazeGame.Models;
using ChessMazeGame.Models.Enums;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace ChessWinForms
{
    public partial class GameBoardForm : Form
    {
        private GameController controller;
        public GameController Controller => controller;
        private List<Level> levels = new List<Level>();
        private const string SaveFileName = "savedGame.json";

        private Button[,] boardSquares;
        private Position previousPlayerPos;
        private Image[,] pieceImages;

        // UI-only timer (for displaying time on the label)
        private System.Windows.Forms.Timer uiTimer;


        public GameBoardForm(Level selectedLevel)
        {
            InitializeComponent();

            // Load levels
            string folder = Path.Combine(Application.StartupPath, "Levels");
            levels = Levels.LoadLevels(folder);

            listBoxLevelsGame.Items.Clear();
            foreach (var lvl in levels)
                listBoxLevelsGame.Items.Add($"{lvl.Id} - {lvl.Name}");

            int index = levels.FindIndex(l => l.Id == selectedLevel.Id);
            if (index >= 0)
                listBoxLevelsGame.SelectedIndex = index;

            // Initialize controller (this also prepares game timer)
            controller = new GameController(new Game(selectedLevel, 0));

            // Initialize UI timer for label updates
            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 500;
            uiTimer.Tick += (s, e) => UpdateTimerLabel();
            uiTimer.Start();

            // Build board
            boardPanel.Resize += (s, e) => InitializeBoard();
            InitializeBoard();
            UpdateMoveCount();
            RefreshListBoxes();

            listBoxLevelsGame.SelectedIndexChanged += ListBoxLevelsGame_SelectedIndexChanged;
            btnSaveGame.Click += BtnSaveGame_Click;
            btnLoadGame.Click += BtnLoadGame_Click;
            btnRestart.Click += BtnRestart_Click;
            btnUndo.Click += BtnUndo_Click;

            // Start controller timer
            controller.StartTimer();
        }

        // Initialize board once
        public void InitializeBoard()
        {
            var level = controller.Game.CurrentLevel;
            if (level == null) return;

            boardPanel.Controls.Clear();

            int rows = level.Board.Rows;
            int cols = level.Board.Columns;

            boardSquares = new Button[rows, cols];
            pieceImages = new Image[rows, cols];

            int cellSize = Math.Min(boardPanel.Width / cols, boardPanel.Height / rows);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Button square = new Button
                    {
                        Width = cellSize,
                        Height = cellSize,
                        Left = c * cellSize,
                        Top = r * cellSize,
                        Margin = Padding.Empty,
                        Padding = Padding.Empty,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = (r + c) % 2 == 0 ? Color.Beige : Color.Brown,
                        Tag = new Position(r, c)
                    };

                    square.FlatAppearance.BorderSize = 3;
                    square.FlatAppearance.BorderColor = square.BackColor;

                    var pos = new Position(r, c);

                    // Highlight goal
                    if (controller.GetGoalPosition().Equals(pos))
                        square.FlatAppearance.BorderColor = Color.Gold;

                    // Load piece image
                    var piece = level.Board.GetPieceAt(pos);
                    var img = GetPieceImage(piece);
                    pieceImages[r, c] = img;
                    if (img != null)
                    {
                        square.BackgroundImage = img;
                        square.BackgroundImageLayout = ImageLayout.Stretch;
                    }

                    square.Click += (s, e) => HandleSquareClick(pos);

                    boardPanel.Controls.Add(square);
                    boardSquares[r, c] = square;
                }
            }

            previousPlayerPos = controller.GetPlayerPosition();
            UpdatePlayerHighlight(previousPlayerPos, previousPlayerPos);

            // update timer label
            UpdateTimerLabel();
        }

        private void HandleSquareClick(Position pos)
        {
            if (controller.MovePlayerTo(pos.Row, pos.Column))
            {
                Position newPlayerPos = controller.GetPlayerPosition();
                UpdatePlayerHighlight(previousPlayerPos, newPlayerPos);
                previousPlayerPos = newPlayerPos;

                UpdateMoveCount();
                RefreshListBoxes();
                UpdateTimerLabel();

                if (newPlayerPos.Equals(controller.GetGoalPosition()))
                {
                    string soundPath = Path.Combine(Application.StartupPath, "Sounds", "winSound.wav");
                    if (File.Exists(soundPath))
                    {
                        using (SoundPlayer player = new SoundPlayer(soundPath))
                            player.PlaySync();
                    }

                    MessageBox.Show("Congratulations! You reached the goal!", "Victory",
                                    MessageBoxButtons.OK, MessageBoxIcon.None);
                }
            }
        }

        private void UpdatePlayerHighlight(Position oldPos, Position newPos)
        {
            boardSquares[oldPos.Row, oldPos.Column].FlatAppearance.BorderColor =
                (oldPos.Row + oldPos.Column) % 2 == 0 ? Color.Beige : Color.Brown;

            boardSquares[newPos.Row, newPos.Column].FlatAppearance.BorderColor = Color.LimeGreen;
        }

        private Image GetPieceImage(IPiece piece)
        {
            if (piece == null || piece.Type == PieceType.Empty)
                return null;

            string color = piece.IsWhite ? "white" : "black";
            string name = piece.Type.ToString().ToLower();
            string path = Path.Combine(Application.StartupPath, "Images", $"{color}-{name}.png");

            return File.Exists(path) ? Image.FromFile(path) : null;
        }

        public void UpdateMoveCount() =>
            moveCountLabel.Text = $"Moves: {controller.GetMoveCount()}";

        private void ListBoxLevelsGame_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxLevelsGame.SelectedIndex == -1) return;

            var level = levels[listBoxLevelsGame.SelectedIndex];

            controller.LoadLevel(level);
            controller.StartTimer();

            InitializeBoard();
            UpdateMoveCount();
            RefreshListBoxes();
        }

        private void BtnSaveGame_Click(object sender, EventArgs e)
        {
            // Pause the timer BEFORE saving to avoid extra seconds being added
            uiTimer?.Stop();

            string path = Path.Combine(Application.StartupPath, SaveFileName);
            controller.SaveGame(path);

            RefreshListBoxes();

            MessageBox.Show($"Game saved to {path}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Resume the timer AFTER saving
            uiTimer?.Start();
        }

        private void BtnLoadGame_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(Application.StartupPath, SaveFileName);
            controller.LoadGame(path, levels);

            InitializeBoard();
            UpdateMoveCount();
            RefreshListBoxes();
            UpdateTimerLabel();

            MessageBox.Show("Game loaded!", "Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to restart this level? All progress will be lost.",
                "Restart Level", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                controller.RestartLevel();
                InitializeBoard();
                UpdateMoveCount();
                RefreshListBoxes();
                UpdateTimerLabel();
            }
        }

        public void RefreshListBoxes()
        {
            listBoxMoves.Items.Clear();
            foreach (var move in controller.GetLastMoves(10))
                listBoxMoves.Items.Add($"({move.FromRow},{move.FromCol}) → ({move.ToRow},{move.ToCol}) at {move.Time:T}");
            if (listBoxMoves.Items.Count > 0)
                listBoxMoves.TopIndex = listBoxMoves.Items.Count - 1;

            listBoxFiles.Items.Clear();
            foreach (var file in controller.GetRecentFileLogs(10).OrderBy(f => f.Time))
                listBoxFiles.Items.Add($"{file.Operation}: {Path.GetFileName(file.FileName)} at {file.Time:T}");
            if (listBoxFiles.Items.Count > 0)
                listBoxFiles.TopIndex = listBoxFiles.Items.Count - 1;
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            Position currentPos = controller.GetPlayerPosition();

            if (controller.UndoLastMove())
            {
                Position newPos = controller.GetPlayerPosition();
                UpdatePlayerHighlight(currentPos, newPos);
                previousPlayerPos = newPos;

                UpdateMoveCount();
                RefreshListBoxes();
                UpdateTimerLabel();
            }
            else
            {
                MessageBox.Show("No moves to undo!", "Undo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Updates the timer label using controller.elapsedSeconds
        private void UpdateTimerLabel()
        {
            int seconds = controller.elapsedSeconds;
            int minutes = seconds / 60;
            seconds = seconds % 60;

            lblTimer.Text = $"Time: {minutes:D2}:{seconds:D2}";
        }
    }
}
