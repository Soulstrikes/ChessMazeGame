using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using ChessWinForms; // Make sure you have the correct namespace for Level
using ChessMazeGame.Models;

namespace ChessWinForms
{
    public partial class LevelSelectForm : Form
    {
        public Level SelectedLevel { get; private set; }
        private List<Level> levels = new List<Level>();

        public LevelSelectForm()
        {
            InitializeComponent();
            LoadLevels();

            // Optional: double-click to start level
            listBoxLevels.DoubleClick += (s, e) =>
            {
                if (listBoxLevels.SelectedIndex != -1)
                {
                    SelectLevelAndClose();
                }
            };
        }

        private void LoadLevels()
        {
            string folder = Path.Combine(Application.StartupPath, "Levels");
            levels = Levels.LoadLevels(folder);

            listBoxLevels.Items.Clear();
            foreach (var lvl in levels)
                listBoxLevels.Items.Add($"{lvl.Id} - {lvl.Name}");
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            if (listBoxLevels.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a level.");
                return;
            }

            SelectLevelAndClose();
        }

        private void SelectLevelAndClose()
        {
            SelectedLevel = levels[listBoxLevels.SelectedIndex];
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
