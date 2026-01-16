namespace MiniGames
{
    partial class TicTacToe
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
            this.components = new System.ComponentModel.Container();
            this.label3 = new System.Windows.Forms.Label();
            this.tictactoeexitbutton = new System.Windows.Forms.Button();
            this.Tictactoestart = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Playerscore = new System.Windows.Forms.Label();
            this.Computerscore = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CPUTimer = new System.Windows.Forms.Timer(this.components);
            this.Restart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 40.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(157)))));
            this.label3.Location = new System.Drawing.Point(89, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(562, 76);
            this.label3.TabIndex = 3;
            this.label3.Text = "> TIC TAC TOE <";
            // 
            // tictactoeexitbutton
            // 
            this.tictactoeexitbutton.BackColor = System.Drawing.Color.Black;
            this.tictactoeexitbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tictactoeexitbutton.Font = new System.Drawing.Font("Impact", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tictactoeexitbutton.ForeColor = System.Drawing.Color.White;
            this.tictactoeexitbutton.Location = new System.Drawing.Point(84, 496);
            this.tictactoeexitbutton.Name = "tictactoeexitbutton";
            this.tictactoeexitbutton.Size = new System.Drawing.Size(194, 93);
            this.tictactoeexitbutton.TabIndex = 4;
            this.tictactoeexitbutton.Text = "⬅";
            this.tictactoeexitbutton.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tictactoeexitbutton.UseVisualStyleBackColor = false;
            this.tictactoeexitbutton.Click += new System.EventHandler(this.MPmediumexitbutton_Click);
            // 
            // Tictactoestart
            // 
            this.Tictactoestart.BackColor = System.Drawing.Color.Black;
            this.Tictactoestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Tictactoestart.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tictactoestart.ForeColor = System.Drawing.Color.White;
            this.Tictactoestart.Location = new System.Drawing.Point(330, 497);
            this.Tictactoestart.Name = "Tictactoestart";
            this.Tictactoestart.Size = new System.Drawing.Size(212, 92);
            this.Tictactoestart.TabIndex = 5;
            this.Tictactoestart.Text = "START";
            this.Tictactoestart.UseVisualStyleBackColor = false;
            this.Tictactoestart.Click += new System.EventHandler(this.Tictactoestart_Click);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn1.ForeColor = System.Drawing.Color.Black;
            this.btn1.Location = new System.Drawing.Point(737, 180);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(130, 120);
            this.btn1.TabIndex = 16;
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn2.ForeColor = System.Drawing.Color.Black;
            this.btn2.Location = new System.Drawing.Point(870, 180);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(130, 120);
            this.btn2.TabIndex = 17;
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn3.ForeColor = System.Drawing.Color.Black;
            this.btn3.Location = new System.Drawing.Point(1003, 180);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(130, 120);
            this.btn3.TabIndex = 18;
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn4.ForeColor = System.Drawing.Color.Black;
            this.btn4.Location = new System.Drawing.Point(737, 302);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(130, 120);
            this.btn4.TabIndex = 19;
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn7
            // 
            this.btn7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn7.ForeColor = System.Drawing.Color.Black;
            this.btn7.Location = new System.Drawing.Point(737, 424);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(130, 120);
            this.btn7.TabIndex = 20;
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn5
            // 
            this.btn5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn5.ForeColor = System.Drawing.Color.Black;
            this.btn5.Location = new System.Drawing.Point(870, 302);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(130, 120);
            this.btn5.TabIndex = 21;
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn6
            // 
            this.btn6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn6.ForeColor = System.Drawing.Color.Black;
            this.btn6.Location = new System.Drawing.Point(1003, 302);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(130, 120);
            this.btn6.TabIndex = 22;
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn8
            // 
            this.btn8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn8.ForeColor = System.Drawing.Color.Black;
            this.btn8.Location = new System.Drawing.Point(870, 424);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(130, 120);
            this.btn8.TabIndex = 23;
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // btn9
            // 
            this.btn9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(138)))), ((int)(((byte)(195)))));
            this.btn9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn9.ForeColor = System.Drawing.Color.Black;
            this.btn9.Location = new System.Drawing.Point(1003, 424);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(130, 120);
            this.btn9.TabIndex = 24;
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(157)))));
            this.pictureBox1.Location = new System.Drawing.Point(737, 180);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(396, 364);
            this.pictureBox1.TabIndex = 25;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.PlayerClickButton);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(226)))), ((int)(((byte)(223)))));
            this.label1.Location = new System.Drawing.Point(77, 314);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(455, 144);
            this.label1.TabIndex = 26;
            this.label1.Text = "Take turns putting your ‘O’ \r\nmarks in empty squares. If you \r\nget 3 of your mark" +
    "s in \r\na row, you win!";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Playerscore
            // 
            this.Playerscore.AutoSize = true;
            this.Playerscore.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Playerscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Playerscore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(99)))));
            this.Playerscore.Location = new System.Drawing.Point(1008, 556);
            this.Playerscore.Name = "Playerscore";
            this.Playerscore.Size = new System.Drawing.Size(141, 32);
            this.Playerscore.TabIndex = 27;
            this.Playerscore.Text = "PLAYER:\r\n";
            this.Playerscore.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Computerscore
            // 
            this.Computerscore.AutoSize = true;
            this.Computerscore.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Computerscore.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Computerscore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(0)))), ((int)(((byte)(99)))));
            this.Computerscore.Location = new System.Drawing.Point(730, 556);
            this.Computerscore.Name = "Computerscore";
            this.Computerscore.Size = new System.Drawing.Size(199, 32);
            this.Computerscore.TabIndex = 28;
            this.Computerscore.Text = "COMPUTER: ";
            this.Computerscore.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(226)))), ((int)(((byte)(223)))));
            this.label2.Location = new System.Drawing.Point(183, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(255, 125);
            this.label2.TabIndex = 29;
            this.label2.Text = "  ∧,,,∧\r\n (• ⩊ •)\r\n|￣U U￣￣￣￣￣￣￣￣￣|\r\n|   Fight the computer! |\r\n  ￣￣￣￣￣￣￣￣￣￣￣\r\n";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CPUTimer
            // 
            this.CPUTimer.Interval = 1000;
            this.CPUTimer.Tick += new System.EventHandler(this.CPUMove);
            // 
            // Restart
            // 
            this.Restart.BackColor = System.Drawing.Color.Red;
            this.Restart.ForeColor = System.Drawing.Color.Black;
            this.Restart.Location = new System.Drawing.Point(908, 605);
            this.Restart.Name = "Restart";
            this.Restart.Size = new System.Drawing.Size(104, 28);
            this.Restart.TabIndex = 30;
            this.Restart.Text = "Restart";
            this.Restart.UseVisualStyleBackColor = false;
            // 
            // TicTacToe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1234, 751);
            this.Controls.Add(this.Restart);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Computerscore);
            this.Controls.Add(this.Playerscore);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn9);
            this.Controls.Add(this.btn8);
            this.Controls.Add(this.btn6);
            this.Controls.Add(this.btn5);
            this.Controls.Add(this.btn7);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.Tictactoestart);
            this.Controls.Add(this.tictactoeexitbutton);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Name = "TicTacToe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TicTacToe";
            this.Load += new System.EventHandler(this.TicTacToe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button tictactoeexitbutton;
        private System.Windows.Forms.Button Tictactoestart;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Playerscore;
        private System.Windows.Forms.Label Computerscore;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer CPUTimer;
        private System.Windows.Forms.Button Restart;
    }
}