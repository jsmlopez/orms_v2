namespace ORMS.UI.Forms
{
    partial class form_Connect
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
            btnLocate = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnLocate
            // 
            btnLocate.Location = new Point(346, 162);
            btnLocate.Name = "btnLocate";
            btnLocate.Size = new Size(75, 23);
            btnLocate.TabIndex = 1;
            btnLocate.Text = "button2";
            btnLocate.UseVisualStyleBackColor = true;
            btnLocate.Click += btnLocate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(346, 221);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 2;
            btnExit.Text = "button3";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // form_Connect
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnLocate);
            Name = "form_Connect";
            Text = "form_Connect";
            Load += form_Connect_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnLocate;
        private Button btnExit;
    }
}