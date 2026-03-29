namespace AIWrapper
{
    partial class Form1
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
            txtPrompt = new TextBox();
            btnSelectFiles = new Button();
            lstFiles = new ListBox();
            btnSend = new Button();
            btnClearFiles = new Button();
            lblResponse = new Label();
            SuspendLayout();
            // 
            // txtPrompt
            // 
            txtPrompt.AcceptsReturn = true;
            txtPrompt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPrompt.BackColor = Color.FromArgb(45, 45, 45);
            txtPrompt.BorderStyle = BorderStyle.FixedSingle;
            txtPrompt.ForeColor = Color.White;
            txtPrompt.Location = new Point(142, 456);
            txtPrompt.Margin = new Padding(4);
            txtPrompt.Multiline = true;
            txtPrompt.Name = "txtPrompt";
            txtPrompt.Size = new Size(608, 48);
            txtPrompt.TabIndex = 1;
            // 
            // btnSelectFiles
            // 
            btnSelectFiles.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSelectFiles.BackColor = Color.FromArgb(52, 168, 83);
            btnSelectFiles.FlatAppearance.BorderSize = 0;
            btnSelectFiles.FlatStyle = FlatStyle.Flat;
            btnSelectFiles.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelectFiles.ForeColor = Color.White;
            btnSelectFiles.Location = new Point(145, 398);
            btnSelectFiles.Margin = new Padding(4);
            btnSelectFiles.Name = "btnSelectFiles";
            btnSelectFiles.Size = new Size(52, 50);
            btnSelectFiles.TabIndex = 3;
            btnSelectFiles.Text = "+";
            btnSelectFiles.UseVisualStyleBackColor = false;
            btnSelectFiles.Click += btnSelectFiles_Click;
            // 
            // lstFiles
            // 
            lstFiles.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lstFiles.BackColor = Color.FromArgb(251, 188, 5);
            lstFiles.BorderStyle = BorderStyle.None;
            lstFiles.ForeColor = Color.White;
            lstFiles.FormattingEnabled = true;
            lstFiles.ItemHeight = 25;
            lstFiles.Location = new Point(204, 398);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(295, 50);
            lstFiles.TabIndex = 8;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.BackColor = Color.FromArgb(66, 133, 244);
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(757, 456);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(103, 48);
            btnSend.TabIndex = 9;
            btnSend.Text = "Gonder";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnClearFiles
            // 
            btnClearFiles.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClearFiles.BackColor = Color.Red;
            btnClearFiles.FlatAppearance.BorderSize = 0;
            btnClearFiles.FlatStyle = FlatStyle.Flat;
            btnClearFiles.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearFiles.ForeColor = Color.White;
            btnClearFiles.Location = new Point(505, 398);
            btnClearFiles.Name = "btnClearFiles";
            btnClearFiles.Size = new Size(87, 50);
            btnClearFiles.TabIndex = 10;
            btnClearFiles.Text = "Temizle";
            btnClearFiles.UseVisualStyleBackColor = false;
            btnClearFiles.Click += btnClearFiles_Click;
            // 
            // lblResponse
            // 
            lblResponse.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblResponse.BackColor = Color.FromArgb(45, 45, 45);
            lblResponse.FlatStyle = FlatStyle.Flat;
            lblResponse.ForeColor = Color.White;
            lblResponse.Location = new Point(142, 46);
            lblResponse.Name = "lblResponse";
            lblResponse.Size = new Size(718, 310);
            lblResponse.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1001, 560);
            Controls.Add(lblResponse);
            Controls.Add(btnClearFiles);
            Controls.Add(btnSend);
            Controls.Add(lstFiles);
            Controls.Add(btnSelectFiles);
            Controls.Add(txtPrompt);
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(720, 580);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AIWrapper";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private Button btnSelectFiles;
        private Button btnClearFiles;
        private ListBox lstFiles;
        private Label lblResponse;
        private TextBox txtPrompt;
    }
}
