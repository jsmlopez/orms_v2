namespace ORMS.UI.Forms.Crud
{
    partial class crud_PaymentType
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
            label2 = new Label();
            label1 = new Label();
            btnSave = new Button();
            txtPaymentCode = new TextBox();
            txtPaymentType = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 68);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 14;
            label2.Text = "Payment Code: *";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 16);
            label1.Name = "label1";
            label1.Size = new Size(93, 15);
            label1.TabIndex = 13;
            label1.Text = "Payment Type: *";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(297, 126);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 12;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtPaymentCode
            // 
            txtPaymentCode.Location = new Point(27, 86);
            txtPaymentCode.Name = "txtPaymentCode";
            txtPaymentCode.Size = new Size(319, 23);
            txtPaymentCode.TabIndex = 9;
            // 
            // txtPaymentType
            // 
            txtPaymentType.Location = new Point(27, 34);
            txtPaymentType.Name = "txtPaymentType";
            txtPaymentType.Size = new Size(319, 23);
            txtPaymentType.TabIndex = 8;
            // 
            // crud_PaymentType
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 161);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(txtPaymentCode);
            Controls.Add(txtPaymentType);
            Name = "crud_PaymentType";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payment Type";
            Load += crud_PaymentType_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Button btnSave;
        private TextBox txtPaymentCode;
        private TextBox txtPaymentType;
    }
}