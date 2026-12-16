namespace AssetTrackingSystem
{
    partial class VulnerForm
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
            gridVulnerList = new DataGridView();
            panel1 = new Panel();
            lblLogo = new Label();
            panel2 = new Panel();
            button1 = new Button();
            btnEmployees = new Button();
            lblScreen = new Label();
            panel3 = new Panel();
            lbUserEmail = new Label();
            lbUserSurname = new Label();
            lbUserName = new Label();
            lbDepartment = new Label();
            lbEmail = new Label();
            lbLastName = new Label();
            lbName = new Label();
            panel4 = new Panel();
            lbUserDepartment = new Label();
            ((System.ComponentModel.ISupportInitialize)gridVulnerList).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // gridVulnerList
            // 
            gridVulnerList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridVulnerList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVulnerList.BackgroundColor = SystemColors.ButtonHighlight;
            gridVulnerList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridVulnerList.Location = new Point(118, 137);
            gridVulnerList.MultiSelect = false;
            gridVulnerList.Name = "gridVulnerList";
            gridVulnerList.RowHeadersVisible = false;
            gridVulnerList.RowHeadersWidth = 51;
            gridVulnerList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVulnerList.Size = new Size(914, 349);
            gridVulnerList.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoSize = true;
            panel1.BackColor = Color.DimGray;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(5, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1240, 64);
            panel1.TabIndex = 4;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(359, 4);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(456, 56);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DimGray;
            panel2.Location = new Point(5, 71);
            panel2.Name = "panel2";
            panel2.Size = new Size(107, 415);
            panel2.TabIndex = 5;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = SystemColors.GradientActiveCaption;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1408, 7);
            button1.Name = "button1";
            button1.Size = new Size(98, 41);
            button1.TabIndex = 5;
            button1.Text = "Software";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnEmployees
            // 
            btnEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEmployees.BackColor = SystemColors.GradientActiveCaption;
            btnEmployees.Cursor = Cursors.Hand;
            btnEmployees.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnEmployees.FlatAppearance.BorderSize = 2;
            btnEmployees.FlatStyle = FlatStyle.Flat;
            btnEmployees.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployees.Location = new Point(1514, 7);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(98, 41);
            btnEmployees.TabIndex = 4;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            // 
            // lblScreen
            // 
            lblScreen.AutoSize = true;
            lblScreen.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblScreen.Location = new Point(420, 16);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(138, 25);
            lblScreen.TabIndex = 6;
            lblScreen.Text = "Vulnerabilities";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ScrollBar;
            panel3.Controls.Add(lblScreen);
            panel3.Controls.Add(btnEmployees);
            panel3.Controls.Add(button1);
            panel3.Location = new Point(118, 71);
            panel3.Name = "panel3";
            panel3.Size = new Size(914, 65);
            panel3.TabIndex = 7;
            // 
            // lbUserEmail
            // 
            lbUserEmail.AutoSize = true;
            lbUserEmail.ForeColor = Color.White;
            lbUserEmail.Location = new Point(18, 212);
            lbUserEmail.Name = "lbUserEmail";
            lbUserEmail.Size = new Size(54, 23);
            lbUserEmail.TabIndex = 12;
            lbUserEmail.Text = "Email";
            // 
            // lbUserSurname
            // 
            lbUserSurname.AutoSize = true;
            lbUserSurname.ForeColor = Color.White;
            lbUserSurname.Location = new Point(15, 148);
            lbUserSurname.Name = "lbUserSurname";
            lbUserSurname.Size = new Size(81, 23);
            lbUserSurname.TabIndex = 11;
            lbUserSurname.Text = "Surname";
            // 
            // lbUserName
            // 
            lbUserName.AutoSize = true;
            lbUserName.ForeColor = Color.White;
            lbUserName.Location = new Point(15, 87);
            lbUserName.Name = "lbUserName";
            lbUserName.Size = new Size(57, 23);
            lbUserName.TabIndex = 10;
            lbUserName.Text = "Name";
            // 
            // lbDepartment
            // 
            lbDepartment.AutoSize = true;
            lbDepartment.ForeColor = Color.FromArgb(255, 192, 128);
            lbDepartment.Location = new Point(18, 251);
            lbDepartment.Name = "lbDepartment";
            lbDepartment.Size = new Size(108, 23);
            lbDepartment.TabIndex = 9;
            lbDepartment.Text = "Department";
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.ForeColor = Color.FromArgb(255, 192, 128);
            lbEmail.Location = new Point(18, 189);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(54, 23);
            lbEmail.TabIndex = 8;
            lbEmail.Text = "Email";
            // 
            // lbLastName
            // 
            lbLastName.AutoSize = true;
            lbLastName.ForeColor = Color.FromArgb(255, 192, 128);
            lbLastName.Location = new Point(15, 125);
            lbLastName.Name = "lbLastName";
            lbLastName.Size = new Size(81, 23);
            lbLastName.TabIndex = 7;
            lbLastName.Text = "Surname";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.ForeColor = Color.FromArgb(255, 192, 128);
            lbName.Location = new Point(15, 64);
            lbName.Name = "lbName";
            lbName.Size = new Size(57, 23);
            lbName.TabIndex = 6;
            lbName.Text = "Name";
            // 
            // panel4
            // 
            panel4.BackColor = Color.DimGray;
            panel4.Controls.Add(lbUserDepartment);
            panel4.Controls.Add(lbUserEmail);
            panel4.Controls.Add(lbUserSurname);
            panel4.Controls.Add(lbUserName);
            panel4.Controls.Add(lbDepartment);
            panel4.Controls.Add(lbEmail);
            panel4.Controls.Add(lbLastName);
            panel4.Controls.Add(lbName);
            panel4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel4.ForeColor = Color.FromArgb(255, 192, 128);
            panel4.Location = new Point(1038, 71);
            panel4.Name = "panel4";
            panel4.Size = new Size(207, 414);
            panel4.TabIndex = 8;
            // 
            // lbUserDepartment
            // 
            lbUserDepartment.AutoSize = true;
            lbUserDepartment.ForeColor = Color.White;
            lbUserDepartment.Location = new Point(18, 274);
            lbUserDepartment.Name = "lbUserDepartment";
            lbUserDepartment.Size = new Size(108, 23);
            lbUserDepartment.TabIndex = 13;
            lbUserDepartment.Text = "Department";
            // 
            // VulnerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1251, 489);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(gridVulnerList);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "VulnerForm";
            Text = "Assets Tracking List";
            ((System.ComponentModel.ISupportInitialize)gridVulnerList).EndInit();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAdsSoftware;
        private Button btnDeleteSoftware;
        private DataGridView gridVulnerList;
        private Panel panel1;
        private Label lblLogo;
        private Panel panel2;
        private Button btnUpdateSoftware;
        private Button button1;
        private Button btnEmployees;
        private Label lblScreen;
        private Button btbSoftware;
        private Button btnAssets;
        private Panel panel3;
        private Button button2;
        private Label lbUserEmail;
        private Label lbUserSurname;
        private Label lbUserName;
        private Label lbDepartment;
        private Label lbEmail;
        private Label lbLastName;
        private Label lbName;
        private Panel panel4;
        private Label lbUserDepartment;
    }
}
