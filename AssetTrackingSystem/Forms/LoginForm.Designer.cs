namespace AssetTrackingSystem.Forms
{
    partial class LoginForm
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
            lblLogo = new Label();
            lblUserName = new Label();
            lblPassword = new Label();
            tbUserName = new TextBox();
            tbPassword = new TextBox();
            btnLogin = new Button();
            panel1 = new Panel();
            lblMessage = new Label();
            checkBoxShow = new CheckBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(102, 32);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(251, 56);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.FromArgb(255, 192, 128);
            lblUserName.Location = new Point(24, 196);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(70, 31);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(255, 192, 128);
            lblPassword.Location = new Point(24, 290);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(110, 31);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // tbUserName
            // 
            tbUserName.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbUserName.Location = new Point(24, 231);
            tbUserName.Margin = new Padding(3, 4, 3, 4);
            tbUserName.Multiline = true;
            tbUserName.Name = "tbUserName";
            tbUserName.Size = new Size(419, 48);
            tbUserName.TabIndex = 4;
            // 
            // tbPassword
            // 
            tbPassword.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPassword.Location = new Point(24, 325);
            tbPassword.Margin = new Padding(3, 4, 3, 4);
            tbPassword.Multiline = true;
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(419, 46);
            tbPassword.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(255, 192, 128);
            btnLogin.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ActiveCaptionText;
            btnLogin.Location = new Point(24, 436);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(419, 51);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(lblLogo);
            panel1.ForeColor = SystemColors.Control;
            panel1.Location = new Point(1, 1);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(495, 115);
            panel1.TabIndex = 7;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessage.ForeColor = SystemColors.ButtonHighlight;
            lblMessage.Location = new Point(24, 158);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(438, 28);
            lblMessage.TabIndex = 8;
            lblMessage.Text = "Enter your email address and password to sign in";
            // 
            // checkBoxShow
            // 
            checkBoxShow.AutoSize = true;
            checkBoxShow.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBoxShow.ForeColor = SystemColors.ButtonHighlight;
            checkBoxShow.Location = new Point(24, 378);
            checkBoxShow.Name = "checkBoxShow";
            checkBoxShow.Size = new Size(193, 35);
            checkBoxShow.TabIndex = 9;
            checkBoxShow.Text = "Show Password";
            checkBoxShow.UseVisualStyleBackColor = true;
            checkBoxShow.CheckedChanged += checkBoxShow_CheckedChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(496, 528);
            Controls.Add(checkBoxShow);
            Controls.Add(lblMessage);
            Controls.Add(panel1);
            Controls.Add(btnLogin);
            Controls.Add(tbPassword);
            Controls.Add(tbUserName);
            Controls.Add(lblPassword);
            Controls.Add(lblUserName);
            Margin = new Padding(3, 4, 3, 4);
            Name = "LoginForm";
            Text = "LoginForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLogo;
        private Label lblUserName;
        private Label lblPassword;
        private TextBox tbUserName;
        private TextBox tbPassword;
        private Button btnLogin;
        private Panel panel1;
        private Label lblMessage;
        private CheckBox checkBoxShow;
    }
}