namespace AssetTrackingSystem
{
    partial class EmployeesForm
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
            btnAddAsset = new Button();
            btnDeleteAsset = new Button();
            gridAsseList = new DataGridView();
            panel1 = new Panel();
            btmLogout = new Button();
            lblLogo = new Label();
            panel2 = new Panel();
            btnUpdateAsset = new Button();
            button1 = new Button();
            btnEmployees = new Button();
            lblScreen = new Label();
            btbSoftware = new Button();
            btnAssets = new Button();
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
            ((System.ComponentModel.ISupportInitialize)gridAsseList).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddAsset
            // 
            btnAddAsset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddAsset.BackColor = Color.Khaki;
            btnAddAsset.Cursor = Cursors.Hand;
            btnAddAsset.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnAddAsset.FlatAppearance.BorderSize = 2;
            btnAddAsset.FlatStyle = FlatStyle.Flat;
            btnAddAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddAsset.Location = new Point(3, 4);
            btnAddAsset.Name = "btnAddAsset";
            btnAddAsset.Size = new Size(98, 44);
            btnAddAsset.TabIndex = 1;
            btnAddAsset.Text = "Add";
            btnAddAsset.UseVisualStyleBackColor = false;
            btnAddAsset.Click += btnAddEmployee_Click;
            // 
            // btnDeleteAsset
            // 
            btnDeleteAsset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteAsset.BackColor = Color.MistyRose;
            btnDeleteAsset.Cursor = Cursors.Hand;
            btnDeleteAsset.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnDeleteAsset.FlatAppearance.BorderSize = 2;
            btnDeleteAsset.FlatStyle = FlatStyle.Flat;
            btnDeleteAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAsset.Location = new Point(3, 104);
            btnDeleteAsset.Name = "btnDeleteAsset";
            btnDeleteAsset.Size = new Size(98, 44);
            btnDeleteAsset.TabIndex = 2;
            btnDeleteAsset.Text = "Delete";
            btnDeleteAsset.UseVisualStyleBackColor = false;
            btnDeleteAsset.Click += btnDeleteEmployee_Click;
            // 
            // gridAsseList
            // 
            gridAsseList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridAsseList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAsseList.BackgroundColor = SystemColors.ButtonHighlight;
            gridAsseList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridAsseList.Location = new Point(118, 142);
            gridAsseList.MultiSelect = false;
            gridAsseList.Name = "gridAsseList";
            gridAsseList.RowHeadersVisible = false;
            gridAsseList.RowHeadersWidth = 51;
            gridAsseList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAsseList.Size = new Size(914, 345);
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
            panel1.Size = new Size(1251, 64);
            panel1.TabIndex = 4;
            // 
            // btmLogout
            // 
            btmLogout.BackColor = Color.FromArgb(192, 255, 192);
            btmLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btmLogout.Location = new Point(1144, 4);
            btmLogout.Name = "btmLogout";
            btmLogout.Size = new Size(94, 47);
            btmLogout.TabIndex = 2;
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
            lblLogo.Size = new Size(467, 56);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DimGray;
            panel2.Controls.Add(btnUpdateAsset);
            panel2.Controls.Add(btnAddAsset);
            panel2.Controls.Add(btnDeleteAsset);
            panel2.Location = new Point(5, 71);
            panel2.Name = "panel2";
            panel2.Size = new Size(107, 416);
            panel2.TabIndex = 5;
            // 
            // btnUpdateAsset
            // 
            btnUpdateAsset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdateAsset.BackColor = SystemColors.GradientActiveCaption;
            btnUpdateAsset.Cursor = Cursors.Hand;
            btnUpdateAsset.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnUpdateAsset.FlatAppearance.BorderSize = 2;
            btnUpdateAsset.FlatStyle = FlatStyle.Flat;
            btnUpdateAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateAsset.Location = new Point(3, 54);
            btnUpdateAsset.Name = "btnUpdateAsset";
            btnUpdateAsset.Size = new Size(98, 44);
            btnUpdateAsset.TabIndex = 3;
            btnUpdateAsset.Text = "Update";
            btnUpdateAsset.UseVisualStyleBackColor = false;
            btnUpdateAsset.Click += btnUpdateEmployee_Click;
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
            lblScreen.Location = new Point(414, 12);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(98, 25);
            lblScreen.TabIndex = 6;
            lblScreen.Text = "Employee ";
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
            btbSoftware.Text = "Software";
            btbSoftware.UseVisualStyleBackColor = false;
            btbSoftware.Click += btbSoftware_Click;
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
            // EmployeesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1251, 490);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(gridAsseList);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "EmployeesForm";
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
        private Button btnAddAsset;
        private Button btnDeleteAsset;
        private DataGridView gridAsseList;
        private Panel panel1;
        private Label lblLogo;
        private Panel panel2;
        private Button btnUpdateAsset;
        private Button button1;
        private Button btnEmployees;
        private Label lblScreen;
        private Button btbSoftware;
        private Button btnAssets;
        private Panel panel3;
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
