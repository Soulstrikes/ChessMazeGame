namespace ChessWinForms
{
    partial class LevelSelectForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxLevels = new ListBox();
            btnStart = new Button();
            SuspendLayout();
            // 
            // listBoxLevels
            // 
            listBoxLevels.FormattingEnabled = true;
            listBoxLevels.Location = new Point(10, 10);
            listBoxLevels.Name = "listBoxLevels";
            listBoxLevels.Size = new Size(250, 199);
            listBoxLevels.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(283, 10);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(80, 30);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click_1;
            // 
            // LevelSelectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(397, 226);
            Controls.Add(btnStart);
            Controls.Add(listBoxLevels);
            Name = "LevelSelectForm";
            Text = "LevelSelectForm";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxLevels;
        private Button btnStart;
    }
}