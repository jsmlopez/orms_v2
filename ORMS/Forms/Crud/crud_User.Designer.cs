namespace ORMS.UI.Forms.Crud
{
    partial class crud_User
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
            txtUsername = new TextBox();
            txtFullname = new TextBox();
            txtTellercode = new TextBox();
            chkIsActive = new CheckBox();
            txtConfirmpassword = new TextBox();
            txtPassword = new TextBox();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            lblUpdatepassword = new Label();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(40, 48);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(250, 23);
            txtUsername.TabIndex = 0;
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(40, 107);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(250, 23);
            txtFullname.TabIndex = 1;
            // 
            // txtTellercode
            // 
            txtTellercode.Location = new Point(40, 166);
            txtTellercode.Name = "txtTellercode";
            txtTellercode.Size = new Size(250, 23);
            txtTellercode.TabIndex = 2;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(223, 336);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(67, 19);
            chkIsActive.TabIndex = 3;
            chkIsActive.Text = "IsActive";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // txtConfirmpassword
            // 
            txtConfirmpassword.Location = new Point(40, 284);
            txtConfirmpassword.Name = "txtConfirmpassword";
            txtConfirmpassword.Size = new Size(250, 23);
            txtConfirmpassword.TabIndex = 5;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(40, 225);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 23);
            txtPassword.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(215, 361);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 6;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 30);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 7;
            label1.Text = "Username: *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 89);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 8;
            label2.Text = "Full Name: *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 207);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 10;
            label3.Text = "Password: *";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 148);
            label4.Name = "label4";
            label4.Size = new Size(77, 15);
            label4.TabIndex = 9;
            label4.Text = "Teller Code: *";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(39, 266);
            label6.Name = "label6";
            label6.Size = new Size(115, 15);
            label6.TabIndex = 11;
            label6.Text = "Confirm Password: *";
            // 
            // lblUpdatepassword
            // 
            lblUpdatepassword.AutoSize = true;
            lblUpdatepassword.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblUpdatepassword.Location = new Point(59, 310);
            lblUpdatepassword.Name = "lblUpdatepassword";
            lblUpdatepassword.Size = new Size(213, 13);
            lblUpdatepassword.TabIndex = 12;
            lblUpdatepassword.Text = "Leave password blank to keep it unchanged.";
            // 
            // crud_User
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 411);
            Controls.Add(lblUpdatepassword);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(txtConfirmpassword);
            Controls.Add(txtPassword);
            Controls.Add(chkIsActive);
            Controls.Add(txtTellercode);
            Controls.Add(txtFullname);
            Controls.Add(txtUsername);
            Name = "crud_User";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users";
            Load += crud_User_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtFullname;
        private TextBox txtTellercode;
        public System.Windows.Forms.CheckBox chkIsActive;
        private TextBox txtConfirmpassword;
        private TextBox txtPassword;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        public System.Windows.Forms.Label lblUpdatepassword;
    }
}