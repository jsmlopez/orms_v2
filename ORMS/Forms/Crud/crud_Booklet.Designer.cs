namespace ORMS.UI.Forms.Crud
{
    partial class crud_Booklet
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
            txtPostfix = new TextBox();
            txtRangeTo = new TextBox();
            txtBatchNumber = new TextBox();
            label4 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtRangeFrom = new TextBox();
            label5 = new Label();
            txtPrefix = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // txtPostfix
            // 
            txtPostfix.Anchor = AnchorStyles.Top;
            txtPostfix.Location = new Point(250, 98);
            txtPostfix.Name = "txtPostfix";
            txtPostfix.Size = new Size(191, 23);
            txtPostfix.TabIndex = 17;
            // 
            // txtRangeTo
            // 
            txtRangeTo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtRangeTo.Location = new Point(478, 38);
            txtRangeTo.Name = "txtRangeTo";
            txtRangeTo.Size = new Size(191, 23);
            txtRangeTo.TabIndex = 19;
            // 
            // txtBatchNumber
            // 
            txtBatchNumber.Location = new Point(22, 38);
            txtBatchNumber.Name = "txtBatchNumber";
            txtBatchNumber.Size = new Size(191, 23);
            txtBatchNumber.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 80);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 27;
            label4.Text = "Prefix:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 20);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 23;
            label1.Text = "Batch Number: *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(250, 20);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 24;
            label2.Text = "Range From: *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(478, 20);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 25;
            label3.Text = "Range To: *";
            // 
            // txtRangeFrom
            // 
            txtRangeFrom.Location = new Point(250, 38);
            txtRangeFrom.Name = "txtRangeFrom";
            txtRangeFrom.Size = new Size(191, 23);
            txtRangeFrom.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(250, 80);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 29;
            label5.Text = "Postfix:";
            // 
            // txtPrefix
            // 
            txtPrefix.Location = new Point(22, 98);
            txtPrefix.Name = "txtPrefix";
            txtPrefix.Size = new Size(191, 23);
            txtPrefix.TabIndex = 28;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(594, 167);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 30;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // crud_Booklet
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(690, 211);
            Controls.Add(btnSave);
            Controls.Add(label5);
            Controls.Add(txtPrefix);
            Controls.Add(txtPostfix);
            Controls.Add(txtRangeTo);
            Controls.Add(txtBatchNumber);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtRangeFrom);
            Name = "crud_Booklet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Booklet";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPostfix;
        private TextBox txtRangeTo;
        private TextBox txtBatchNumber;
        private Label label4;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtRangeFrom;
        private Label label5;
        private TextBox txtPrefix;
        private Button btnSave;
    }
}