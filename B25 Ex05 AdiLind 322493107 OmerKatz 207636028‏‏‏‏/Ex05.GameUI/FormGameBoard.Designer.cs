namespace Ex05.GameUI
{
    partial class FormGameBoard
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
            buttonSecret1 = new Button();
            buttonSecret2 = new Button();
            buttonSecret3 = new Button();
            buttonSecret4 = new Button();
            panelGameArea = new Panel();
            SuspendLayout();
            // 
            // buttonSecret1
            // 
            buttonSecret1.BackColor = SystemColors.ControlText;
            buttonSecret1.Enabled = false;
            buttonSecret1.FlatStyle = FlatStyle.Flat;
            buttonSecret1.Location = new Point(20, 20);
            buttonSecret1.Name = "buttonSecret1";
            buttonSecret1.Size = new Size(40, 40);
            buttonSecret1.TabIndex = 0;
            buttonSecret1.UseVisualStyleBackColor = false;
            // 
            // buttonSecret2
            // 
            buttonSecret2.BackColor = SystemColors.ControlText;
            buttonSecret2.Enabled = false;
            buttonSecret2.FlatStyle = FlatStyle.Flat;
            buttonSecret2.Location = new Point(65, 20);
            buttonSecret2.Name = "buttonSecret2";
            buttonSecret2.Size = new Size(40, 40);
            buttonSecret2.TabIndex = 1;
            buttonSecret2.UseVisualStyleBackColor = false;
            // 
            // buttonSecret3
            // 
            buttonSecret3.BackColor = SystemColors.ControlText;
            buttonSecret3.Enabled = false;
            buttonSecret3.FlatStyle = FlatStyle.Flat;
            buttonSecret3.Location = new Point(110, 20);
            buttonSecret3.Name = "buttonSecret3";
            buttonSecret3.Size = new Size(40, 40);
            buttonSecret3.TabIndex = 2;
            buttonSecret3.UseVisualStyleBackColor = false;
            // 
            // buttonSecret4
            // 
            buttonSecret4.BackColor = SystemColors.ControlText;
            buttonSecret4.Enabled = false;
            buttonSecret4.FlatStyle = FlatStyle.Flat;
            buttonSecret4.Location = new Point(155, 20);
            buttonSecret4.Name = "buttonSecret4";
            buttonSecret4.Size = new Size(40, 40);
            buttonSecret4.TabIndex = 3;
            buttonSecret4.UseVisualStyleBackColor = false;
            // 
            // panelGameArea
            // 
            panelGameArea.Location = new Point(20, 80);
            panelGameArea.Name = "panelGameArea";
            panelGameArea.Size = new Size(180, 339);
            panelGameArea.TabIndex = 4;
            // 
            // FormGameBoard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 475);
            Controls.Add(panelGameArea);
            Controls.Add(buttonSecret4);
            Controls.Add(buttonSecret3);
            Controls.Add(buttonSecret2);
            Controls.Add(buttonSecret1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGameBoard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bool Pgia";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonSecret1;
        private Button buttonSecret2;
        private Button buttonSecret3;
        private Button buttonSecret4;
        private Panel panelGameArea;
    }
}