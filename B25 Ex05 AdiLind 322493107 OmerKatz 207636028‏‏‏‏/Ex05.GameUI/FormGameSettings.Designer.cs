namespace Ex05.GameUI
{
    partial class FormGameSettings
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
            NumOfChanceButton = new Button();
            StartButton = new Button();
            SuspendLayout();
            // 
            // NumOfChanceButton
            // 
            NumOfChanceButton.Location = new Point(100, 62);
            NumOfChanceButton.Margin = new Padding(3, 4, 3, 4);
            NumOfChanceButton.Name = "NumOfChanceButton";
            NumOfChanceButton.Size = new Size(200, 38);
            NumOfChanceButton.TabIndex = 0;
            NumOfChanceButton.Text = "Number of chances: 4";
            NumOfChanceButton.UseVisualStyleBackColor = true;
            NumOfChanceButton.Click += NumOfChanceButton_Click;
            // 
            // StartButton
            // 
            StartButton.Location = new Point(148, 132);
            StartButton.Margin = new Padding(3, 4, 3, 4);
            StartButton.Name = "StartButton";
            StartButton.Size = new Size(100, 50);
            StartButton.TabIndex = 1;
            StartButton.Text = "Start!";
            StartButton.UseVisualStyleBackColor = true;
            StartButton.Click += StartButton_Click;
            // 
            // FormGameSettings
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 254);
            Controls.Add(StartButton);
            Controls.Add(NumOfChanceButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGameSettings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bool Pgia";
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button NumOfChanceButton;
        private System.Windows.Forms.Button StartButton;
    }
}

