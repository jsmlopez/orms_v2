namespace ORMS.UI.User_Controls
{
    partial class uc_Settings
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(uc_Settings));
            toolStrip1 = new ToolStrip();
            btnUsers = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btnParameters = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            btnPrintersettings = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnMasterpassword = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            settingspnlMain = new Panel();
            toolStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.White;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnUsers, toolStripSeparator1, btnParameters, toolStripSeparator4, btnPrintersettings, toolStripSeparator2, btnMasterpassword, toolStripSeparator3 });
            toolStrip1.Location = new Point(0, 65);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1000, 25);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnUsers
            // 
            btnUsers.AutoSize = false;
            btnUsers.Image = (Image)resources.GetObject("btnUsers.Image");
            btnUsers.ImageTransparentColor = Color.Magenta;
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(125, 22);
            btnUsers.Text = "Users";
            btnUsers.TextAlign = ContentAlignment.MiddleRight;
            btnUsers.Click += btnUsers_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // btnParameters
            // 
            btnParameters.AutoSize = false;
            btnParameters.Image = (Image)resources.GetObject("btnParameters.Image");
            btnParameters.ImageTransparentColor = Color.Magenta;
            btnParameters.Name = "btnParameters";
            btnParameters.Size = new Size(125, 22);
            btnParameters.Text = "Parameters";
            btnParameters.TextAlign = ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 25);
            // 
            // btnPrintersettings
            // 
            btnPrintersettings.AutoSize = false;
            btnPrintersettings.Image = (Image)resources.GetObject("btnPrintersettings.Image");
            btnPrintersettings.ImageTransparentColor = Color.Magenta;
            btnPrintersettings.Name = "btnPrintersettings";
            btnPrintersettings.Size = new Size(125, 22);
            btnPrintersettings.Text = "Printer Settings";
            btnPrintersettings.TextAlign = ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // btnMasterpassword
            // 
            btnMasterpassword.AutoSize = false;
            btnMasterpassword.Image = (Image)resources.GetObject("btnMasterpassword.Image");
            btnMasterpassword.ImageTransparentColor = Color.Magenta;
            btnMasterpassword.Name = "btnMasterpassword";
            btnMasterpassword.Size = new Size(125, 22);
            btnMasterpassword.Text = "Master Password";
            btnMasterpassword.TextAlign = ContentAlignment.MiddleRight;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 25);
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 247, 250);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 65);
            panel1.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(79, 129, 235);
            label2.Location = new Point(13, 41);
            label2.Name = "label2";
            label2.Size = new Size(520, 15);
            label2.TabIndex = 1;
            label2.Text = "CONFIGURES AND MANAGES THE SYSTEM'S OPERATIONAL AND ADMINISTRATIVE OPTIONS.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(79, 129, 235);
            label1.Location = new Point(8, 4);
            label1.Name = "label1";
            label1.Size = new Size(152, 40);
            label1.TabIndex = 0;
            label1.Text = "SETTINGS";
            // 
            // settingspnlMain
            // 
            settingspnlMain.Dock = DockStyle.Fill;
            settingspnlMain.ForeColor = SystemColors.ControlText;
            settingspnlMain.Location = new Point(0, 90);
            settingspnlMain.Name = "settingspnlMain";
            settingspnlMain.Size = new Size(1000, 510);
            settingspnlMain.TabIndex = 5;
            // 
            // uc_Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(settingspnlMain);
            Controls.Add(toolStrip1);
            Controls.Add(panel1);
            Name = "uc_Settings";
            Size = new Size(1000, 600);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnParameters;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripButton btnPrintersettings;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnMasterpassword;
        private ToolStripSeparator toolStripSeparator3;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private Panel settingspnlMain;
        private ToolStripButton btnUsers;
        private ToolStripSeparator toolStripSeparator1;
    }
}
