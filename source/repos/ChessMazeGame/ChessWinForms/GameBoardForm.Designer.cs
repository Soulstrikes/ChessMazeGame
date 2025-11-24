namespace ChessWinForms
{
    partial class GameBoardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            boardPanel = new Panel();
            splitContainer1 = new SplitContainer();
            btnUndo = new Button();
            btnRestart = new Button();
            panel1 = new Panel();
            listBoxMoves = new ListBox();
            listBoxFiles = new ListBox();
            btnLoadGame = new Button();
            btnSaveGame = new Button();
            moveCountLabel = new Label();
            listBoxLevelsGame = new ListBox();
            labelRestart = new Label();
            lblTimer = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // boardPanel
            // 
            boardPanel.BackColor = SystemColors.ControlLight;
            boardPanel.Dock = DockStyle.Fill;
            boardPanel.Location = new Point(0, 0);
            boardPanel.Name = "boardPanel";
            boardPanel.Size = new Size(500, 450);
            boardPanel.TabIndex = 0;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(boardPanel);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(lblTimer);
            splitContainer1.Panel2.Controls.Add(btnUndo);
            splitContainer1.Panel2.Controls.Add(btnRestart);
            splitContainer1.Panel2.Controls.Add(panel1);
            splitContainer1.Panel2.Controls.Add(btnLoadGame);
            splitContainer1.Panel2.Controls.Add(btnSaveGame);
            splitContainer1.Panel2.Controls.Add(moveCountLabel);
            splitContainer1.Panel2.Controls.Add(listBoxLevelsGame);
            splitContainer1.Panel2.Controls.Add(labelRestart);
            splitContainer1.Size = new Size(800, 450);
            splitContainer1.SplitterDistance = 500;
            splitContainer1.TabIndex = 4;
            // 
            // btnUndo
            // 
            btnUndo.Location = new Point(30, 40);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(75, 23);
            btnUndo.TabIndex = 8;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = true;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(152, 40);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(92, 23);
            btnRestart.TabIndex = 7;
            btnRestart.Text = "Restart Level";
            btnRestart.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(listBoxMoves);
            panel1.Controls.Add(listBoxFiles);
            panel1.Location = new Point(14, 69);
            panel1.Name = "panel1";
            panel1.Size = new Size(258, 186);
            panel1.TabIndex = 6;
            // 
            // listBoxMoves
            // 
            listBoxMoves.FormattingEnabled = true;
            listBoxMoves.Location = new Point(0, 0);
            listBoxMoves.Name = "listBoxMoves";
            listBoxMoves.Size = new Size(258, 94);
            listBoxMoves.TabIndex = 0;
            // 
            // listBoxFiles
            // 
            listBoxFiles.FormattingEnabled = true;
            listBoxFiles.Location = new Point(0, 107);
            listBoxFiles.Name = "listBoxFiles";
            listBoxFiles.Size = new Size(258, 79);
            listBoxFiles.TabIndex = 1;
            // 
            // btnLoadGame
            // 
            btnLoadGame.Location = new Point(197, 274);
            btnLoadGame.Name = "btnLoadGame";
            btnLoadGame.Size = new Size(75, 23);
            btnLoadGame.TabIndex = 5;
            btnLoadGame.Text = "Load Game";
            btnLoadGame.UseVisualStyleBackColor = true;
            // 
            // btnSaveGame
            // 
            btnSaveGame.Location = new Point(104, 274);
            btnSaveGame.Name = "btnSaveGame";
            btnSaveGame.Size = new Size(75, 23);
            btnSaveGame.TabIndex = 4;
            btnSaveGame.Text = "Save Game";
            btnSaveGame.UseVisualStyleBackColor = true;
            // 
            // moveCountLabel
            // 
            moveCountLabel.AutoSize = true;
            moveCountLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            moveCountLabel.Location = new Point(14, 9);
            moveCountLabel.Name = "moveCountLabel";
            moveCountLabel.Size = new Size(77, 21);
            moveCountLabel.TabIndex = 0;
            moveCountLabel.Text = "Moves: 0";
            // 
            // listBoxLevelsGame
            // 
            listBoxLevelsGame.FormattingEnabled = true;
            listBoxLevelsGame.Location = new Point(14, 310);
            listBoxLevelsGame.Name = "listBoxLevelsGame";
            listBoxLevelsGame.Size = new Size(270, 124);
            listBoxLevelsGame.TabIndex = 2;
            // 
            // labelRestart
            // 
            labelRestart.AutoSize = true;
            labelRestart.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelRestart.Location = new Point(14, 274);
            labelRestart.Name = "labelRestart";
            labelRestart.Size = new Size(57, 21);
            labelRestart.TabIndex = 3;
            labelRestart.Text = "Levels";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTimer.Location = new Point(138, 13);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(74, 17);
            lblTimer.TabIndex = 9;
            lblTimer.Text = "Time: 00:00";
            // 
            // GameBoardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Name = "GameBoardForm";
            Text = "GameBoardForm";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel boardPanel;
        private Label moveCountLabel;
        private Label labelRestart;
        private ListBox listBoxLevelsGame;
        private SplitContainer splitContainer1;
        private Button btnLoadGame;
        private Button btnSaveGame;
        private Panel panel1;
        private ListBox listBoxMoves;
        private ListBox listBoxFiles;
        private Button btnRestart;
        private Button btnUndo;
        private Label lblTimer;
    }
}
