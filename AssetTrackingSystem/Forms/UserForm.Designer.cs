namespace AssetTrackingSystem.Forms
{
    partial class UserForm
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
            lbUserDepartment = new Label();
            lbUserEmail = new Label();
            lbUserSurname = new Label();
            lbUserName = new Label();
            lbDepartment = new Label();
            lbEmail = new Label();
            lbName = new Label();
            panel4 = new Panel();
            lbLastName = new Label();
            lblScreen = new Label();
            panel3 = new Panel();
            btnEmployees = new Button();
            btbSoftware = new Button();
            panel2 = new Panel();
            lblLogo = new Label();
            panel1 = new Panel();
            btmLogout = new Button();
            gridAsseList = new DataGridView();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridAsseList).BeginInit();
            SuspendLayout();
            // 
            // lbUserDepartment
            // 
            lbUserDepartment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbUserDepartment.AutoSize = true;
            lbUserDepartment.ForeColor = Color.White;
            lbUserDepartment.Location = new Point(18, 274);
            lbUserDepartment.Name = "lbUserDepartment";
            lbUserDepartment.Size = new Size(108, 23);
            lbUserDepartment.TabIndex = 13;
            lbUserDepartment.Text = "Department";
            // 
            // lbUserEmail
            // 
            lbUserEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            lbUserSurname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            lbUserName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            lbDepartment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
            lbEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbEmail.AutoSize = true;
            lbEmail.ForeColor = Color.FromArgb(255, 192, 128);
            lbEmail.Location = new Point(18, 189);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(54, 23);
            lbEmail.TabIndex = 8;
            lbEmail.Text = "Email";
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
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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
            panel4.Location = new Point(1011, 55);
            panel4.Name = "panel4";
            panel4.Size = new Size(244, 391);
            panel4.TabIndex = 12;
            // 
            // lbLastName
            // 
            lbLastName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lbLastName.AutoSize = true;
            lbLastName.ForeColor = Color.FromArgb(255, 192, 128);
            lbLastName.Location = new Point(15, 125);
            lbLastName.Name = "lbLastName";
            lbLastName.Size = new Size(81, 23);
            lbLastName.TabIndex = 7;
            lbLastName.Text = "Surname";
            // 
            // lblScreen
            // 
            lblScreen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblScreen.AutoSize = true;
            lblScreen.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblScreen.Location = new Point(420, 13);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(114, 25);
            lblScreen.TabIndex = 6;
            lblScreen.Text = "Your Assets ";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = SystemColors.ScrollBar;
            panel3.Controls.Add(lblScreen);
            panel3.Controls.Add(btnEmployees);
            panel3.Controls.Add(btbSoftware);
            panel3.Location = new Point(99, 55);
            panel3.Name = "panel3";
            panel3.Size = new Size(907, 60);
            panel3.TabIndex = 11;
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
            btnEmployees.Location = new Point(1520, 7);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(98, 41);
            btnEmployees.TabIndex = 4;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            // 
            // btbSoftware
            // 
            btbSoftware.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btbSoftware.BackColor = SystemColors.GradientActiveCaption;
            btbSoftware.Cursor = Cursors.Hand;
            btbSoftware.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btbSoftware.FlatAppearance.BorderSize = 2;
            btbSoftware.FlatStyle = FlatStyle.Flat;
            btbSoftware.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btbSoftware.Location = new Point(1414, 7);
            btbSoftware.Name = "btbSoftware";
            btbSoftware.Size = new Size(98, 41);
            btbSoftware.TabIndex = 5;
            btbSoftware.Text = "Software";
            btbSoftware.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DimGray;
            panel2.Location = new Point(4, 55);
            panel2.Name = "panel2";
            panel2.Size = new Size(89, 391);
            panel2.TabIndex = 10;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(-158, 7);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(1535, 61);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoSize = true;
            panel1.BackColor = Color.DimGray;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(btmLogout);
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(-14, -18);
            panel1.Name = "panel1";
            panel1.Size = new Size(1270, 72);
            panel1.TabIndex = 9;
            // 
            // btmLogout
            // 
            btmLogout.BackColor = Color.FromArgb(192, 255, 192);
            btmLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btmLogout.Location = new Point(1169, 18);
            btmLogout.Name = "btmLogout";
            btmLogout.Size = new Size(94, 47);
            btmLogout.TabIndex = 1;
            btmLogout.Text = "Logout";
            btmLogout.UseVisualStyleBackColor = false;
            btmLogout.Click += btmLogout_Click;
            // 
            // gridAsseList
            // 
            gridAsseList.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridAsseList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAsseList.BackgroundColor = SystemColors.ButtonHighlight;
            gridAsseList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridAsseList.Location = new Point(99, 121);
            gridAsseList.MultiSelect = false;
            gridAsseList.Name = "gridAsseList";
            gridAsseList.RowHeadersVisible = false;
            gridAsseList.RowHeadersWidth = 51;
            gridAsseList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAsseList.Size = new Size(904, 325);
            gridAsseList.TabIndex = 8;
            // 
            // UserForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1254, 450);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(gridAsseList);
            Name = "UserForm";
            Text = "UserForm";
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridAsseList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbUserDepartment;
        private Label lbUserEmail;
        private Label lbUserSurname;
        private Label lbUserName;
        private Label lbDepartment;
        private Label lbEmail;
        private Label lbName;
        private Panel panel4;
        private Label lbLastName;
        private Label lblScreen;
        private Panel panel3;
        private Button btnEmployees;
        private Button btbSoftware;
        private Panel panel2;
        private Label lblLogo;
        private Panel panel1;
        private DataGridView gridAsseList;
        private Button btmLogout;
    }
}