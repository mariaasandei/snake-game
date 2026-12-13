namespace SnakeGame
{
    partial class SnakeGame
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label labelHighScore;
        private System.Windows.Forms.Button startButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelScore = new System.Windows.Forms.Label();
            this.labelHighScore = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.ForeColor = System.Drawing.Color.Blue;
            this.labelScore.Location = new System.Drawing.Point(12, 9);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(61, 20);
            this.labelScore.TabIndex = 0;
            this.labelScore.Text = "Score: 0";
            // 
            // labelHighScore
            // 
            this.labelHighScore.AutoSize = true;
            this.labelHighScore.ForeColor = System.Drawing.Color.Yellow;
            this.labelHighScore.Location = new System.Drawing.Point(12, 29);
            this.labelHighScore.Name = "labelHighScore";
            this.labelHighScore.Size = new System.Drawing.Size(91, 20);
            this.labelHighScore.TabIndex = 1;
            this.labelHighScore.Text = "Highscore: 0";
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(300, 12);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(88, 35);
            this.startButton.TabIndex = 2;
            this.startButton.Text = "Start Game";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // SnakeGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 450);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.labelHighScore);
            this.Controls.Add(this.labelScore);
            this.Name = "SnakeGame";
            this.Text = "Snake Game";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}