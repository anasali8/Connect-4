namespace Connect_4
{
    partial class frmStart
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStart));
            panel1 = new Panel();
            label3 = new Label();
            label1 = new Label();
            button1 = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            btnPVP = new Button();
            btnPVC = new Button();
            label4 = new Label();
            label5 = new Label();
            grbTwoPlayers = new GroupBox();
            btnStart_PVP = new Button();
            label7 = new Label();
            txtPlayer2 = new TextBox();
            label6 = new Label();
            txtPlayer1 = new TextBox();
            grbOnePlayer = new GroupBox();
            btnStart_PVC = new Button();
            label9 = new Label();
            txtPlayer = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grbTwoPlayers.SuspendLayout();
            grbOnePlayer.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(59, 56, 160);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(762, 37);
            panel1.TabIndex = 0;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(42, 0);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(677, 37);
            label3.TabIndex = 6;
            label3.Text = "Connect 4 Game";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Image = Properties.Resources.connect_4;
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(42, 37);
            label1.TabIndex = 5;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.Dock = DockStyle.Right;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Image = Properties.Resources.Exit;
            button1.Location = new Point(719, 0);
            button1.Name = "button1";
            button1.Size = new Size(43, 37);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(173, 54);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(416, 37);
            label2.TabIndex = 7;
            label2.Text = "It's Time To have Fun.......";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.connect_4__1_;
            pictureBox1.Location = new Point(288, 94);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // btnPVP
            // 
            btnPVP.BackColor = Color.FromArgb(59, 56, 160);
            btnPVP.FlatAppearance.BorderSize = 0;
            btnPVP.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 133, 193);
            btnPVP.FlatStyle = FlatStyle.Flat;
            btnPVP.ForeColor = Color.White;
            btnPVP.Location = new Point(199, 230);
            btnPVP.Name = "btnPVP";
            btnPVP.Size = new Size(160, 44);
            btnPVP.TabIndex = 10;
            btnPVP.Text = "Player vs Player";
            btnPVP.UseVisualStyleBackColor = false;
            btnPVP.Click += btnPVP_Click;
            // 
            // btnPVC
            // 
            btnPVC.BackColor = Color.FromArgb(59, 56, 160);
            btnPVC.FlatAppearance.BorderSize = 0;
            btnPVC.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 133, 193);
            btnPVC.FlatStyle = FlatStyle.Flat;
            btnPVC.ForeColor = Color.White;
            btnPVC.Location = new Point(429, 230);
            btnPVC.Name = "btnPVC";
            btnPVC.Size = new Size(160, 44);
            btnPVC.TabIndex = 11;
            btnPVC.Text = "Player vs Computer";
            btnPVC.UseVisualStyleBackColor = false;
            btnPVC.Click += btnPVC_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(174, 237);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(25, 30);
            label4.TabIndex = 12;
            label4.Text = "O";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Comic Sans MS", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(404, 237);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(25, 30);
            label5.TabIndex = 13;
            label5.Text = "O";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grbTwoPlayers
            // 
            grbTwoPlayers.Controls.Add(btnStart_PVP);
            grbTwoPlayers.Controls.Add(label7);
            grbTwoPlayers.Controls.Add(txtPlayer2);
            grbTwoPlayers.Controls.Add(label6);
            grbTwoPlayers.Controls.Add(txtPlayer1);
            grbTwoPlayers.Dock = DockStyle.Bottom;
            grbTwoPlayers.ForeColor = Color.White;
            grbTwoPlayers.Location = new Point(0, 280);
            grbTwoPlayers.Name = "grbTwoPlayers";
            grbTwoPlayers.Size = new Size(762, 100);
            grbTwoPlayers.TabIndex = 14;
            grbTwoPlayers.TabStop = false;
            grbTwoPlayers.Text = "Players Information";
            // 
            // btnStart_PVP
            // 
            btnStart_PVP.BackColor = Color.FromArgb(3, 76, 83);
            btnStart_PVP.Dock = DockStyle.Bottom;
            btnStart_PVP.FlatAppearance.BorderSize = 0;
            btnStart_PVP.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 133, 193);
            btnStart_PVP.FlatStyle = FlatStyle.Flat;
            btnStart_PVP.ForeColor = Color.White;
            btnStart_PVP.Location = new Point(3, 69);
            btnStart_PVP.Name = "btnStart_PVP";
            btnStart_PVP.Size = new Size(756, 28);
            btnStart_PVP.TabIndex = 12;
            btnStart_PVP.Text = "Start Game";
            btnStart_PVP.UseVisualStyleBackColor = false;
            btnStart_PVP.Click += btnStart_PVP_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(386, 41);
            label7.Name = "label7";
            label7.Size = new Size(88, 19);
            label7.TabIndex = 3;
            label7.Text = "Player Two";
            // 
            // txtPlayer2
            // 
            txtPlayer2.Location = new Point(477, 37);
            txtPlayer2.Name = "txtPlayer2";
            txtPlayer2.Size = new Size(187, 26);
            txtPlayer2.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(98, 41);
            label6.Name = "label6";
            label6.Size = new Size(85, 19);
            label6.TabIndex = 1;
            label6.Text = "Player One";
            // 
            // txtPlayer1
            // 
            txtPlayer1.Location = new Point(189, 37);
            txtPlayer1.Name = "txtPlayer1";
            txtPlayer1.Size = new Size(187, 26);
            txtPlayer1.TabIndex = 0;
            // 
            // grbOnePlayer
            // 
            grbOnePlayer.Controls.Add(btnStart_PVC);
            grbOnePlayer.Controls.Add(label9);
            grbOnePlayer.Controls.Add(txtPlayer);
            grbOnePlayer.Dock = DockStyle.Bottom;
            grbOnePlayer.ForeColor = Color.White;
            grbOnePlayer.Location = new Point(0, 180);
            grbOnePlayer.Name = "grbOnePlayer";
            grbOnePlayer.Size = new Size(762, 100);
            grbOnePlayer.TabIndex = 15;
            grbOnePlayer.TabStop = false;
            grbOnePlayer.Text = "Players Information";
            // 
            // btnStart_PVC
            // 
            btnStart_PVC.BackColor = Color.FromArgb(3, 76, 83);
            btnStart_PVC.Dock = DockStyle.Bottom;
            btnStart_PVC.FlatAppearance.BorderSize = 0;
            btnStart_PVC.FlatAppearance.MouseOverBackColor = Color.FromArgb(122, 133, 193);
            btnStart_PVC.FlatStyle = FlatStyle.Flat;
            btnStart_PVC.ForeColor = Color.White;
            btnStart_PVC.Location = new Point(3, 69);
            btnStart_PVC.Name = "btnStart_PVC";
            btnStart_PVC.Size = new Size(756, 28);
            btnStart_PVC.TabIndex = 12;
            btnStart_PVC.Text = "Start Game";
            btnStart_PVC.UseVisualStyleBackColor = false;
            btnStart_PVC.Click += btnStart_PVC_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(242, 41);
            label9.Name = "label9";
            label9.Size = new Size(85, 19);
            label9.TabIndex = 1;
            label9.Text = "Player One";
            // 
            // txtPlayer
            // 
            txtPlayer.Location = new Point(333, 37);
            txtPlayer.Name = "txtPlayer";
            txtPlayer.Size = new Size(187, 26);
            txtPlayer.TabIndex = 0;
            // 
            // frmStart
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(78, 86, 192);
            ClientSize = new Size(762, 380);
            Controls.Add(grbOnePlayer);
            Controls.Add(grbTwoPlayers);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnPVC);
            Controls.Add(btnPVP);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Font = new Font("Calisto MT", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "frmStart";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connect_4";
            Load += frmStart_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grbTwoPlayers.ResumeLayout(false);
            grbTwoPlayers.PerformLayout();
            grbOnePlayer.ResumeLayout(false);
            grbOnePlayer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Label label3;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private Button btnPVP;
        private Button btnPVC;
        private Label label4;
        private Label label5;
        private GroupBox grbTwoPlayers;
        private Button btnStart_PVP;
        private Label label7;
        private TextBox txtPlayer2;
        private Label label6;
        private TextBox txtPlayer1;
        private GroupBox grbOnePlayer;
        private Button btnStart_PVC;
        private Label label9;
        private TextBox txtPlayer;
    }
}
