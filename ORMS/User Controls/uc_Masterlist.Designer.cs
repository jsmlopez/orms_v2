namespace ORMS.UI.User_Controls
{
    partial class uc_Masterlist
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(uc_Masterlist));
            toolStrip1 = new ToolStrip();
            btnCustomer = new ToolStripButton();
            toolStripSeparator4 = new ToolStripSeparator();
            btnProject = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            btnPayment = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            btnOrderBooklet = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            masterlistpnlMain = new Panel();
            toolStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.White;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnCustomer, toolStripSeparator4, btnProject, toolStripSeparator2, btnPayment, toolStripSeparator3, btnOrderBooklet, toolStripSeparator1 });
            toolStrip1.Location = new Point(0, 65);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1000, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnCustomer
            // 
            btnCustomer.AutoSize = false;
            btnCustomer.Image = (Image)resources.GetObject("btnCustomer.Image");
            btnCustomer.ImageTransparentColor = Color.Magenta;
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(100, 22);
            btnCustomer.Text = "Customer";
            btnCustomer.TextAlign = ContentAlignment.MiddleRight;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(6, 25);
            // 
            // btnProject
            // 
            btnProject.AutoSize = false;
            btnProject.Image = (Image)resources.GetObject("btnProject.Image");
            btnProject.ImageTransparentColor = Color.Magenta;
            btnProject.Name = "btnProject";
            btnProject.Size = new Size(100, 22);
            btnProject.Text = "Project";
            btnProject.TextAlign = ContentAlignment.MiddleRight;
            btnProject.Click += btnProject_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 25);
            // 
            // btnPayment
            // 
            btnPayment.AutoSize = false;
            btnPayment.Image = (Image)resources.GetObject("btnPayment.Image");
            btnPayment.ImageTransparentColor = Color.Magenta;
            btnPayment.Name = "btnPayment";
            btnPayment.Size = new Size(100, 22);
            btnPayment.Text = "Payment";
            btnPayment.TextAlign = ContentAlignment.MiddleRight;
            btnPayment.Click += btnPayment_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 25);
            // 
            // btnOrderBooklet
            // 
            btnOrderBooklet.AutoSize = false;
            btnOrderBooklet.Image = (Image)resources.GetObject("btnOrderBooklet.Image");
            btnOrderBooklet.ImageTransparentColor = Color.Magenta;
            btnOrderBooklet.Name = "btnOrderBooklet";
            btnOrderBooklet.Size = new Size(100, 22);
            btnOrderBooklet.Text = "Booklet";
            btnOrderBooklet.TextAlign = ContentAlignment.MiddleRight;
            btnOrderBooklet.Click += btnOrderBooklet_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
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
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(79, 129, 235);
            label2.Location = new Point(13, 41);
            label2.Name = "label2";
            label2.Size = new Size(407, 15);
            label2.TabIndex = 1;
            label2.Text = "MAINTAINS/MANAGES MASTER DATA USED THROUGHOUT THE SYSTEM";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(79, 129, 235);
            label1.Location = new Point(8, 4);
            label1.Name = "label1";
            label1.Size = new Size(189, 40);
            label1.TabIndex = 0;
            label1.Text = "MASTERLIST";
            // 
            // masterlistpnlMain
            // 
            masterlistpnlMain.Dock = DockStyle.Fill;
            masterlistpnlMain.ForeColor = SystemColors.ControlText;
            masterlistpnlMain.Location = new Point(0, 90);
            masterlistpnlMain.Name = "masterlistpnlMain";
            masterlistpnlMain.Size = new Size(1000, 510);
            masterlistpnlMain.TabIndex = 2;
            // 
            // uc_Masterlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            Controls.Add(masterlistpnlMain);
            Controls.Add(toolStrip1);
            Controls.Add(panel1);
            Name = "uc_Masterlist";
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
        private Panel panel1;
        private Label label1;
        private Panel masterlistpnlMain;
        private ToolStripButton btnCustomer;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripButton btnProject;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnPayment;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton btnOrderBooklet;
        private ToolStripSeparator toolStripSeparator1;
        private Label label2;
    }
}
