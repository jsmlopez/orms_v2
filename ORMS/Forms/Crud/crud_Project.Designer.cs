namespace ORMS.UI.Forms.Crud
{
    partial class crud_Project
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
            txtProjectName = new TextBox();
            txtProjectCode = new TextBox();
            txtProjectAddress = new TextBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtProjectName
            // 
            txtProjectName.Location = new Point(30, 39);
            txtProjectName.Name = "txtProjectName";
            txtProjectName.Size = new Size(191, 23);
            txtProjectName.TabIndex = 0;
            // 
            // txtProjectCode
            // 
            txtProjectCode.Location = new Point(30, 91);
            txtProjectCode.Name = "txtProjectCode";
            txtProjectCode.Size = new Size(191, 23);
            txtProjectCode.TabIndex = 1;
            // 
            // txtProjectAddress
            // 
            txtProjectAddress.Location = new Point(30, 143);
            txtProjectAddress.Multiline = true;
            txtProjectAddress.Name = "txtProjectAddress";
            txtProjectAddress.Size = new Size(319, 63);
            txtProjectAddress.TabIndex = 2;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(290, 212);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(59, 19);
            chkIsActive.TabIndex = 3;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(289, 276);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 4;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 21);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 5;
            label1.Text = "Project Name: *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 73);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 6;
            label2.Text = "Project Code: *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 125);
            label3.Name = "label3";
            label3.Size = new Size(100, 15);
            label3.TabIndex = 7;
            label3.Text = "Project Address: *";
            // 
            // crud_Project
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(376, 311);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(chkIsActive);
            Controls.Add(txtProjectAddress);
            Controls.Add(txtProjectCode);
            Controls.Add(txtProjectName);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "crud_Project";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Project";
            Load += crud_Project_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtProjectName;
        private TextBox txtProjectCode;
        private TextBox txtProjectAddress;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}