using System;
using System.Windows.Forms;
using ChessMazeGame.Models;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace ChessWinForms
{
    public partial class MainForm : Form
    {
        private GameBoardForm currentGameForm;
        private const string SaveFileName = "savedGame.json";
        private List<Level> levels; // store loaded levels

        public MainForm()
        {
            InitializeComponent();
            // Load levels once at startup
            levels = Levels.LoadLevels(Path.Combine(Application.StartupPath, "Levels"));
            WireButtonEvents();
        }

        private void WireButtonEvents()
        {
            // Start a new game
            btnNewGame.Click += (s, e) =>
            {
                using (var levelForm = new LevelSelectForm())
                {
                    if (levelForm.ShowDialog() == DialogResult.OK)
                    {
                        // Clear previous moves and piece placements from DB for fresh session
                        Program.Db.MoveHistories.RemoveRange(Program.Db.MoveHistories);
                        Program.Db.PiecePlacements.RemoveRange(Program.Db.PiecePlacements);
                        Program.Db.SaveChanges();

                        // Close existing game form if open
                        currentGameForm?.Close();

                        // Open a new GameBoardForm with the selected level
                        currentGameForm = new GameBoardForm(levelForm.SelectedLevel);

                        // Ensure listboxes start empty
                        currentGameForm.RefreshListBoxes();

                        // Hide MainForm while playing
                        this.Hide();
                        currentGameForm.FormClosed += (sender2, args2) => this.Show();

                        currentGameForm.Show();
                    }
                }
            };

            // Load the last saved game
            btnLoad.Click += (s, e) =>
            {
                string path = Path.Combine(Application.StartupPath, SaveFileName);
                if (!File.Exists(path))
                {
                    MessageBox.Show("No saved game found.", "Load Game", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Read saved game data
                var json = File.ReadAllText(path);
                var saveData = JsonSerializer.Deserialize<GameSaveData>(json);
                if (saveData == null)
                {
                    MessageBox.Show("Saved game is corrupted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Find the saved level
                var savedLevel = levels.Find(l => l.Id == saveData.LevelId);
                if (savedLevel == null)
                {
                    MessageBox.Show("Level for saved game not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open GameBoardForm with saved state
                OpenGameForm(savedLevel, levels, saveData);
            };
        }

        // Opens a GameBoardForm with optional saved game data.
        private void OpenGameForm(Level level, List<Level> allLevels, GameSaveData saveData = null)
        {
            // Close any existing game form
            currentGameForm?.Close();

            // Create new GameBoardForm with selected level
            currentGameForm = new GameBoardForm(level);

            // If saved data exists, restore game state
            if (saveData != null)
            {
                currentGameForm.Controller.LoadGame(saveData, allLevels);
                currentGameForm.InitializeBoard();       // initialize board with correct player position
                currentGameForm.UpdateMoveCount();      // update move count label
                currentGameForm.RefreshListBoxes();     // refresh EF/LINQ status panels
            }

            // Hide MainForm while playing
            this.Hide();
            currentGameForm.FormClosed += (sender, args) => this.Show();

            currentGameForm.Show();
        }
    }
}
