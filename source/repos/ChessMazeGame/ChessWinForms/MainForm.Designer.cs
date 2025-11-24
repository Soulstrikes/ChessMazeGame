namespace ChessWinForms
{
    partial class MainForm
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
            panel1 = new Panel();
            btnNewGame = new Button();
            btnLoad = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnNewGame);
            panel1.Controls.Add(btnLoad);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(351, 50);
            panel1.TabIndex = 0;
            // 
            // btnNewGame
            // 
            btnNewGame.Location = new Point(50, 12);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(100, 25);
            btnNewGame.TabIndex = 0;
            btnNewGame.Text = "New Game";
            btnNewGame.UseVisualStyleBackColor = true;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(199, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 25);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            ClientSize = new Size(351, 122);
            Controls.Add(panel1);
            Name = "MainForm";
            Text = "Chess Maze - Main Menu";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnLoad;
    }
}
