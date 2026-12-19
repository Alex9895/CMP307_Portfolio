namespace AssetTrackingSystem
{
    partial class SoftwareForm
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
            btnAdsSoftware = new Button();
            btnDeleteSoftware = new Button();
            gridAsseList = new DataGridView();
            panel1 = new Panel();
            btmLogout = new Button();
            lblLogo = new Label();
            panel2 = new Panel();
            btnUpdateSoftware = new Button();
            button1 = new Button();
            btnEmployees = new Button();
            lblScreen = new Label();
            btbSoftware = new Button();
            btnAssets = new Button();
            panel3 = new Panel();
            button2 = new Button();
            lbUserEmail = new Label();
            lbUserSurname = new Label();
            lbUserName = new Label();
            lbDepartment = new Label();
            lbEmail = new Label();
            lbLastName = new Label();
            lbName = new Label();
            panel4 = new Panel();
            lbUserDepartment = new Label();
            ((System.ComponentModel.ISupportInitialize)gridAsseList).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // btnAdsSoftware
            // 
            btnAdsSoftware.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdsSoftware.BackColor = Color.Khaki;
            btnAdsSoftware.Cursor = Cursors.Hand;
            btnAdsSoftware.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnAdsSoftware.FlatAppearance.BorderSize = 2;
            btnAdsSoftware.FlatStyle = FlatStyle.Flat;
            btnAdsSoftware.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdsSoftware.Location = new Point(3, 4);
            btnAdsSoftware.Name = "btnAdsSoftware";
            btnAdsSoftware.Size = new Size(98, 44);
            btnAdsSoftware.TabIndex = 1;
            btnAdsSoftware.Text = "Add";
            btnAdsSoftware.UseVisualStyleBackColor = false;
            btnAdsSoftware.Click += btnAddSoftware_Click;
            // 
            // btnDeleteSoftware
            // 
            btnDeleteSoftware.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteSoftware.BackColor = Color.MistyRose;
            btnDeleteSoftware.Cursor = Cursors.Hand;
            btnDeleteSoftware.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnDeleteSoftware.FlatAppearance.BorderSize = 2;
            btnDeleteSoftware.FlatStyle = FlatStyle.Flat;
            btnDeleteSoftware.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteSoftware.Location = new Point(3, 104);
            btnDeleteSoftware.Name = "btnDeleteSoftware";
            btnDeleteSoftware.Size = new Size(98, 44);
            btnDeleteSoftware.TabIndex = 2;
            btnDeleteSoftware.Text = "Delete";
            btnDeleteSoftware.UseVisualStyleBackColor = false;
            btnDeleteSoftware.Click += btnDeleteSoftware_Click;
            // 
            // gridAsseList
            // 
            gridAsseList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridAsseList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAsseList.BackgroundColor = SystemColors.ButtonHighlight;
            gridAsseList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridAsseList.Location = new Point(118, 137);
            gridAsseList.MultiSelect = false;
            gridAsseList.Name = "gridAsseList";
            gridAsseList.RowHeadersVisible = false;
            gridAsseList.RowHeadersWidth = 51;
            gridAsseList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAsseList.Size = new Size(937, 349);
            gridAsseList.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoSize = true;
            panel1.BackColor = Color.DimGray;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(btmLogout);
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(5, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1263, 64);
            panel1.TabIndex = 4;
            // 
            // btmLogout
            // 
            btmLogout.BackColor = Color.FromArgb(192, 255, 192);
            btmLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btmLogout.Location = new Point(1138, 4);
            btmLogout.Name = "btmLogout";
            btmLogout.Size = new Size(94, 47);
            btmLogout.TabIndex = 3;
            btmLogout.Text = "Logout";
            btmLogout.UseVisualStyleBackColor = false;
            btmLogout.Click += btmLogout_Click;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(359, 4);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(479, 56);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DimGray;
            panel2.Controls.Add(btnUpdateSoftware);
            panel2.Controls.Add(btnAdsSoftware);
            panel2.Controls.Add(btnDeleteSoftware);
            panel2.Location = new Point(5, 71);
            panel2.Name = "panel2";
            panel2.Size = new Size(107, 415);
            panel2.TabIndex = 5;
            // 
            // btnUpdateSoftware
            // 
            btnUpdateSoftware.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdateSoftware.BackColor = SystemColors.GradientActiveCaption;
            btnUpdateSoftware.Cursor = Cursors.Hand;
            btnUpdateSoftware.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnUpdateSoftware.FlatAppearance.BorderSize = 2;
            btnUpdateSoftware.FlatStyle = FlatStyle.Flat;
            btnUpdateSoftware.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateSoftware.Location = new Point(3, 54);
            btnUpdateSoftware.Name = "btnUpdateSoftware";
            btnUpdateSoftware.Size = new Size(98, 44);
            btnUpdateSoftware.TabIndex = 3;
            btnUpdateSoftware.Text = "Update";
            btnUpdateSoftware.UseVisualStyleBackColor = false;
            btnUpdateSoftware.Click += btnUpdateSoftware_Click;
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
            lblScreen.Size = new Size(87, 25);
            lblScreen.TabIndex = 6;
            lblScreen.Text = "Software";
            // 
            // btbSoftware
            // 
            btbSoftware.BackColor = SystemColors.GradientActiveCaption;
            btbSoftware.Cursor = Cursors.Hand;
            btbSoftware.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btbSoftware.FlatAppearance.BorderSize = 2;
            btbSoftware.FlatStyle = FlatStyle.Flat;
            btbSoftware.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btbSoftware.Location = new Point(810, 8);
            btbSoftware.Name = "btbSoftware";
            btbSoftware.Size = new Size(98, 44);
            btbSoftware.TabIndex = 5;
            btbSoftware.Text = "Employees";
            btbSoftware.UseVisualStyleBackColor = false;
            btbSoftware.Click += btbEmployee_Click;
            // 
            // btnAssets
            // 
            btnAssets.BackColor = SystemColors.GradientActiveCaption;
            btnAssets.Cursor = Cursors.Hand;
            btnAssets.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnAssets.FlatAppearance.BorderSize = 2;
            btnAssets.FlatStyle = FlatStyle.Flat;
            btnAssets.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAssets.Location = new Point(706, 8);
            btnAssets.Name = "btnAssets";
            btnAssets.Size = new Size(98, 44);
            btnAssets.TabIndex = 4;
            btnAssets.Text = "Hardware";
            btnAssets.UseVisualStyleBackColor = false;
            btnAssets.Click += btnAssets_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ScrollBar;
            panel3.Controls.Add(button2);
            panel3.Controls.Add(btnAssets);
            panel3.Controls.Add(btbSoftware);
            panel3.Controls.Add(lblScreen);
            panel3.Controls.Add(btnEmployees);
            panel3.Controls.Add(button1);
            panel3.Location = new Point(118, 71);
            panel3.Name = "panel3";
            panel3.Size = new Size(914, 65);
            panel3.TabIndex = 7;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.BackColor = Color.Moccasin;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(13, 5);
            button2.Name = "button2";
            button2.Size = new Size(98, 55);
            button2.TabIndex = 4;
            button2.Text = "Security Report";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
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
            panel4.Size = new Size(230, 414);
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
            // SoftwareForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1274, 489);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(gridAsseList);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "SoftwareForm";
            Text = "Assets Tracking List";
            ((System.ComponentModel.ISupportInitialize)gridAsseList).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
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
        private DataGridView gridAsseList;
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
        private Button btmLogout;
    }
}
