namespace ORMS.UI.Forms.Crud
{
    partial class crud_Customer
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
            txtLastname = new TextBox();
            txtFirstname = new TextBox();
            txtMiddlename = new TextBox();
            txtComcode = new TextBox();
            txtCustomercode = new TextBox();
            txtSuffix = new TextBox();
            txtAddress = new TextBox();
            cbProject = new ComboBox();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtLastname
            // 
            txtLastname.Anchor = AnchorStyles.Top;
            txtLastname.Location = new Point(250, 29);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(191, 23);
            txtLastname.TabIndex = 0;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(26, 29);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(191, 23);
            txtFirstname.TabIndex = 1;
            // 
            // txtMiddlename
            // 
            txtMiddlename.Anchor = AnchorStyles.Right;
            txtMiddlename.Location = new Point(472, 29);
            txtMiddlename.Name = "txtMiddlename";
            txtMiddlename.Size = new Size(191, 23);
            txtMiddlename.TabIndex = 2;
            // 
            // txtComcode
            // 
            txtComcode.Location = new Point(472, 93);
            txtComcode.Name = "txtComcode";
            txtComcode.Size = new Size(191, 23);
            txtComcode.TabIndex = 5;
            // 
            // txtCustomercode
            // 
            txtCustomercode.Location = new Point(250, 93);
            txtCustomercode.Name = "txtCustomercode";
            txtCustomercode.Size = new Size(191, 23);
            txtCustomercode.TabIndex = 4;
            // 
            // txtSuffix
            // 
            txtSuffix.Location = new Point(26, 95);
            txtSuffix.Name = "txtSuffix";
            txtSuffix.Size = new Size(191, 23);
            txtSuffix.TabIndex = 3;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(26, 227);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(637, 173);
            txtAddress.TabIndex = 7;
            // 
            // cbProject
            // 
            cbProject.FormattingEnabled = true;
            cbProject.Location = new Point(26, 161);
            cbProject.Name = "cbProject";
            cbProject.Size = new Size(191, 23);
            cbProject.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(703, 454);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 11);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 10;
            label1.Text = "First Name: *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(250, 11);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 11;
            label2.Text = "Middle Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(472, 11);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 12;
            label3.Text = "Last Name: *";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(250, 77);
            label4.Name = "label4";
            label4.Size = new Size(101, 15);
            label4.TabIndex = 15;
            label4.Text = "Customer Code: *";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(472, 77);
            label5.Name = "label5";
            label5.Size = new Size(77, 15);
            label5.TabIndex = 14;
            label5.Text = "COM Code: *";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 77);
            label6.Name = "label6";
            label6.Size = new Size(39, 15);
            label6.TabIndex = 13;
            label6.Text = "Suffix:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 209);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 17;
            label7.Text = "Address: *";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(26, 143);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 16;
            label8.Text = "Project: *";
            // 
            // panel1
            // 
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtLastname);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtMiddlename);
            panel1.Controls.Add(cbProject);
            panel1.Controls.Add(txtFirstname);
            panel1.Controls.Add(txtAddress);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtComcode);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtCustomercode);
            panel1.Controls.Add(txtSuffix);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(690, 421);
            panel1.TabIndex = 18;
            // 
            // crud_Customer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(690, 421);
            Controls.Add(btnSave);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "crud_Customer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer";
            Load += crud_Customer_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtLastname;
        private TextBox txtFirstname;
        private TextBox txtMiddlename;
        private TextBox txtComcode;
        private TextBox txtCustomercode;
        private TextBox txtSuffix;
        private TextBox txtAddress;
        private ComboBox cbProject;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Panel panel1;
    }
}