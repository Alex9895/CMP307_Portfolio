namespace AssetTrackingSystem.Forms
{
    partial class AddSoftwareForm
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
            lblFormName = new Label();
            panel1 = new Panel();
            lblLogo = new Label();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnCreateEmployee = new Button();
            btnAutoDetect = new Button();
            lbId = new Label();
            btnCansel = new Button();
            btnSaveAsset = new Button();
            cmbSoftware = new ComboBox();
            tbPurchase = new TextBox();
            tbVersion = new TextBox();
            tbSoftwareName = new TextBox();
            lblPurchaseDate = new Label();
            lblAssignedTo = new Label();
            lblManufacturer = new Label();
            lblSystemName = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblFormName
            // 
            lblFormName.AutoSize = true;
            lblFormName.Location = new Point(335, 86);
            lblFormName.Name = "lblFormName";
            lblFormName.Size = new Size(118, 20);
            lblFormName.TabIndex = 64;
            lblFormName.Text = "Software Details";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(-2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(805, 71);
            panel1.TabIndex = 63;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(3, 8);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(799, 56);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ControlDarkDark;
            label6.Location = new Point(481, 159);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 60;
            label6.Text = "Required";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(173, 243);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 56;
            label2.Text = "Required";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(173, 167);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 55;
            label1.Text = "Required";
            // 
            // btnCreateEmployee
            // 
            btnCreateEmployee.BackColor = Color.FromArgb(192, 255, 192);
            btnCreateEmployee.Location = new Point(595, 185);
            btnCreateEmployee.Name = "btnCreateEmployee";
            btnCreateEmployee.Size = new Size(136, 37);
            btnCreateEmployee.TabIndex = 54;
            btnCreateEmployee.Text = "Create Hardware";
            btnCreateEmployee.UseVisualStyleBackColor = false;
            btnCreateEmployee.Click += btnCreateHardware_Click;
            // 
            // btnAutoDetect
            // 
            btnAutoDetect.BackColor = Color.FromArgb(192, 255, 192);
            btnAutoDetect.Location = new Point(12, 106);
            btnAutoDetect.Name = "btnAutoDetect";
            btnAutoDetect.Size = new Size(100, 37);
            btnAutoDetect.TabIndex = 53;
            btnAutoDetect.Text = "Auto Detect";
            btnAutoDetect.UseVisualStyleBackColor = false;
            btnAutoDetect.Click += btnAutoDetect_Click;
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(176, 220);
            lbId.Name = "lbId";
            lbId.Size = new Size(0, 20);
            lbId.TabIndex = 52;
            // 
            // btnCansel
            // 
            btnCansel.BackColor = Color.FromArgb(255, 192, 192);
            btnCansel.Location = new Point(522, 412);
            btnCansel.Name = "btnCansel";
            btnCansel.Size = new Size(94, 38);
            btnCansel.TabIndex = 51;
            btnCansel.Text = "Cancel";
            btnCansel.UseVisualStyleBackColor = false;
            btnCansel.Click += btnCansel_Click;
            // 
            // btnSaveAsset
            // 
            btnSaveAsset.BackColor = Color.FromArgb(192, 255, 192);
            btnSaveAsset.Location = new Point(637, 412);
            btnSaveAsset.Name = "btnSaveAsset";
            btnSaveAsset.Size = new Size(94, 38);
            btnSaveAsset.TabIndex = 50;
            btnSaveAsset.Text = "Save";
            btnSaveAsset.UseVisualStyleBackColor = false;
            btnSaveAsset.Click += btnSaveAsset_Click;
            // 
            // cmbSoftware
            // 
            cmbSoftware.FormattingEnabled = true;
            cmbSoftware.Location = new Point(320, 185);
            cmbSoftware.Name = "cmbSoftware";
            cmbSoftware.Size = new Size(230, 28);
            cmbSoftware.TabIndex = 49;
            // 
            // tbPurchase
            // 
            tbPurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbPurchase.Location = new Point(11, 340);
            tbPurchase.Name = "tbPurchase";
            tbPurchase.Size = new Size(233, 27);
            tbPurchase.TabIndex = 47;
            // 
            // tbVersion
            // 
            tbVersion.Location = new Point(12, 266);
            tbVersion.Name = "tbVersion";
            tbVersion.Size = new Size(230, 27);
            tbVersion.TabIndex = 43;
            // 
            // tbSoftwareName
            // 
            tbSoftwareName.Location = new Point(12, 190);
            tbSoftwareName.Name = "tbSoftwareName";
            tbSoftwareName.Size = new Size(230, 27);
            tbSoftwareName.TabIndex = 42;
            // 
            // lblPurchaseDate
            // 
            lblPurchaseDate.AutoSize = true;
            lblPurchaseDate.Location = new Point(9, 317);
            lblPurchaseDate.Name = "lblPurchaseDate";
            lblPurchaseDate.Size = new Size(103, 20);
            lblPurchaseDate.TabIndex = 40;
            lblPurchaseDate.Text = "Purchase Date";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new Point(320, 159);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(141, 20);
            lblAssignedTo.TabIndex = 37;
            lblAssignedTo.Text = "Linked To Hardware";
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Location = new Point(12, 243);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(57, 20);
            lblManufacturer.TabIndex = 35;
            lblManufacturer.Text = "Version";
            // 
            // lblSystemName
            // 
            lblSystemName.AutoSize = true;
            lblSystemName.Location = new Point(12, 167);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(112, 20);
            lblSystemName.TabIndex = 34;
            lblSystemName.Text = "Software Name";
            // 
            // AddSoftwareForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(802, 465);
            Controls.Add(lblFormName);
            Controls.Add(panel1);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCreateEmployee);
            Controls.Add(btnAutoDetect);
            Controls.Add(lbId);
            Controls.Add(btnCansel);
            Controls.Add(btnSaveAsset);
            Controls.Add(cmbSoftware);
            Controls.Add(tbPurchase);
            Controls.Add(tbVersion);
            Controls.Add(tbSoftwareName);
            Controls.Add(lblPurchaseDate);
            Controls.Add(lblAssignedTo);
            Controls.Add(lblManufacturer);
            Controls.Add(lblSystemName);
            Name = "AddSoftwareForm";
            Text = "AddSoftwareForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFormName;
        private Panel panel1;
        private Label lblLogo;
        private Label label6;
        private Label label2;
        private Label label1;
        private Button btnCreateEmployee;
        private Button btnAutoDetect;
        private Label lbId;
        private Button btnCansel;
        private Button btnSaveAsset;
        private ComboBox cmbSoftware;
        private TextBox tbPurchase;
        private TextBox tbVersion;
        private TextBox tbSoftwareName;
        private Label lblPurchaseDate;
        private Label lblAssignedTo;
        private Label lblManufacturer;
        private Label lblSystemName;
    }
}