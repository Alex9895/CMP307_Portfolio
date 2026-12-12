namespace AssetTrackingSystem.Forms
{
    partial class AddEmployeeForm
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
            lblName = new Label();
            lnlLastName = new Label();
            lblEmail = new Label();
            label1 = new Label();
            tbName = new TextBox();
            tbLastName = new TextBox();
            tbEmail = new TextBox();
            cmbDepartment = new ComboBox();
            btnSaveEmployee = new Button();
            lblLogo = new Label();
            panel1 = new Panel();
            lblFormName = new Label();
            btnCansel = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(51, 111);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // lnlLastName
            // 
            lnlLastName.AutoSize = true;
            lnlLastName.Location = new Point(51, 186);
            lnlLastName.Name = "lnlLastName";
            lnlLastName.Size = new Size(79, 20);
            lnlLastName.TabIndex = 1;
            lnlLastName.Text = "Last Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(51, 266);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 334);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 3;
            label1.Text = "Department";
            // 
            // tbName
            // 
            tbName.Location = new Point(51, 134);
            tbName.Name = "tbName";
            tbName.Size = new Size(255, 27);
            tbName.TabIndex = 4;
            // 
            // tbLastName
            // 
            tbLastName.Location = new Point(51, 219);
            tbLastName.Name = "tbLastName";
            tbLastName.Size = new Size(255, 27);
            tbLastName.TabIndex = 5;
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(51, 289);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(255, 27);
            tbEmail.TabIndex = 6;
            // 
            // cmbDepartment
            // 
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Location = new Point(51, 357);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(255, 28);
            cmbDepartment.TabIndex = 7;
            // 
            // btnSaveEmployee
            // 
            btnSaveEmployee.BackColor = Color.PaleGreen;
            btnSaveEmployee.Location = new Point(212, 416);
            btnSaveEmployee.Name = "btnSaveEmployee";
            btnSaveEmployee.Size = new Size(94, 38);
            btnSaveEmployee.TabIndex = 8;
            btnSaveEmployee.Text = "Save";
            btnSaveEmployee.UseVisualStyleBackColor = false;
            btnSaveEmployee.Click += btnSaveEmployee_Click;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(73, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(243, 54);
            lblLogo.TabIndex = 9;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(1, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(380, 54);
            panel1.TabIndex = 10;
            // 
            // lblFormName
            // 
            lblFormName.AutoSize = true;
            lblFormName.Location = new Point(122, 68);
            lblFormName.Name = "lblFormName";
            lblFormName.Size = new Size(123, 20);
            lblFormName.TabIndex = 11;
            lblFormName.Text = "Employee details";
            // 
            // btnCansel
            // 
            btnCansel.BackColor = Color.FromArgb(255, 192, 192);
            btnCansel.Location = new Point(51, 416);
            btnCansel.Name = "btnCansel";
            btnCansel.Size = new Size(94, 38);
            btnCansel.TabIndex = 19;
            btnCansel.Text = "Cancel";
            btnCansel.UseVisualStyleBackColor = false;
            btnCansel.Click += btnCansel_Click;
            // 
            // AddEmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(379, 466);
            Controls.Add(btnCansel);
            Controls.Add(lblFormName);
            Controls.Add(panel1);
            Controls.Add(btnSaveEmployee);
            Controls.Add(cmbDepartment);
            Controls.Add(tbEmail);
            Controls.Add(tbLastName);
            Controls.Add(tbName);
            Controls.Add(label1);
            Controls.Add(lblEmail);
            Controls.Add(lnlLastName);
            Controls.Add(lblName);
            Name = "AddEmployeeForm";
            Text = "Add Employee Form";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lnlLastName;
        private Label lblEmail;
        private Label label1;
        private TextBox tbName;
        private TextBox tbLastName;
        private TextBox tbEmail;
        private ComboBox cmbDepartment;
        private Button btnSaveEmployee;
        private Label lblLogo;
        private Panel panel1;
        private Label lblFormName;
        private Button btnCansel;
    }
}