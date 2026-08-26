namespace ORMS.UI
{
    partial class form_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_Main));
            panel1 = new Panel();
            panel2 = new Panel();
            btnLogout = new Button();
            btnSettings = new Button();
            btnReports = new Button();
            btnTransaction = new Button();
            btnMasterlist = new Button();
            btnDashboard = new Button();
            pnlHeader = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pnlMain = new Panel();
            panel2.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(25, 600);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(37, 99, 235);
            panel2.Controls.Add(btnLogout);
            panel2.Controls.Add(btnSettings);
            panel2.Controls.Add(btnReports);
            panel2.Controls.Add(btnTransaction);
            panel2.Controls.Add(btnMasterlist);
            panel2.Controls.Add(btnDashboard);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(25, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(50, 600);
            panel2.TabIndex = 1;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.Location = new Point(0, 538);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(50, 50);
            btnLogout.TabIndex = 5;
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // btnSettings
            // 
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.Location = new Point(0, 263);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(50, 50);
            btnSettings.TabIndex = 4;
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnReports
            // 
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Image = (Image)resources.GetObject("btnReports.Image");
            btnReports.Location = new Point(0, 210);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(50, 50);
            btnReports.TabIndex = 3;
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnTransaction
            // 
            btnTransaction.FlatAppearance.BorderSize = 0;
            btnTransaction.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnTransaction.FlatStyle = FlatStyle.Flat;
            btnTransaction.Image = (Image)resources.GetObject("btnTransaction.Image");
            btnTransaction.Location = new Point(0, 157);
            btnTransaction.Name = "btnTransaction";
            btnTransaction.Size = new Size(50, 50);
            btnTransaction.TabIndex = 2;
            btnTransaction.UseVisualStyleBackColor = true;
            btnTransaction.Click += btnTransaction_Click;
            // 
            // btnMasterlist
            // 
            btnMasterlist.FlatAppearance.BorderSize = 0;
            btnMasterlist.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnMasterlist.FlatStyle = FlatStyle.Flat;
            btnMasterlist.Image = (Image)resources.GetObject("btnMasterlist.Image");
            btnMasterlist.Location = new Point(0, 104);
            btnMasterlist.Name = "btnMasterlist";
            btnMasterlist.Size = new Size(50, 50);
            btnMasterlist.TabIndex = 1;
            btnMasterlist.UseVisualStyleBackColor = true;
            btnMasterlist.Click += btnMasterlist_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.Location = new Point(0, 51);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(50, 50);
            btnDashboard.TabIndex = 0;
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pictureBox2);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(75, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(925, 50);
            pnlHeader.TabIndex = 2;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(6, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(44, 44);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(56, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(158, 44);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(240, 244, 248);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(75, 50);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(925, 550);
            pnlMain.TabIndex = 3;
            // 
            // form_Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "form_Main";
            StartPosition = FormStartPosition.WindowsDefaultBounds;
            Text = "form_Main";
            WindowState = FormWindowState.Maximized;
            panel2.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel pnlHeader;
        private Panel pnlMain;
        private Button btnLogout;
        private Button btnSettings;
        private Button btnReports;
        private Button btnTransaction;
        private Button btnMasterlist;
        private Button btnDashboard;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}