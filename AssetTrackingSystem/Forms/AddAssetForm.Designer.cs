namespace AssetTrackingSystem.Forms
{
    partial class AddAssetForm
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
            lblAsset = new Label();
            lblSystemName = new Label();
            lblManufacturer = new Label();
            lblIp = new Label();
            lblAssignedTo = new Label();
            lblModel = new Label();
            lblType = new Label();
            lblPurchaseDate = new Label();
            lblNotes = new Label();
            tbSystemName = new TextBox();
            tbManufacturer = new TextBox();
            tbIp = new TextBox();
            tbModel = new TextBox();
            tbType = new TextBox();
            tbPurchase = new TextBox();
            tbText = new TextBox();
            cmbEmployee = new ComboBox();
            btnSaveAsset = new Button();
            btnCansel = new Button();
            lbId = new Label();
            btnAutoDetect = new Button();
            btnCreateEmployee = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            dateTimePicker = new DateTimePicker();
            panel1 = new Panel();
            lblLogo = new Label();
            lblFormName = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblAsset
            // 
            lblAsset.AutoSize = true;
            lblAsset.Location = new Point(20, 163);
            lblAsset.Name = "lblAsset";
            lblAsset.Size = new Size(63, 20);
            lblAsset.TabIndex = 0;
            lblAsset.Text = "Asset ID";
            // 
            // lblSystemName
            // 
            lblSystemName.AutoSize = true;
            lblSystemName.Location = new Point(23, 273);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(100, 20);
            lblSystemName.TabIndex = 1;
            lblSystemName.Text = "System Name";
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Location = new Point(23, 349);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(97, 20);
            lblManufacturer.TabIndex = 2;
            lblManufacturer.Text = "Manufacturer";
            // 
            // lblIp
            // 
            lblIp.AutoSize = true;
            lblIp.Location = new Point(23, 411);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(78, 20);
            lblIp.TabIndex = 3;
            lblIp.Text = "IP Address";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new Point(20, 624);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(89, 20);
            lblAssignedTo.TabIndex = 4;
            lblAssignedTo.Text = "Assigned To";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(20, 477);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(52, 20);
            lblModel.TabIndex = 5;
            lblModel.Text = "Model";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(23, 551);
            lblType.Name = "lblType";
            lblType.Size = new Size(40, 20);
            lblType.TabIndex = 6;
            lblType.Text = "Type";
            // 
            // lblPurchaseDate
            // 
            lblPurchaseDate.AutoSize = true;
            lblPurchaseDate.Location = new Point(452, 261);
            lblPurchaseDate.Name = "lblPurchaseDate";
            lblPurchaseDate.Size = new Size(103, 20);
            lblPurchaseDate.TabIndex = 7;
            lblPurchaseDate.Text = "Purchase Date";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(452, 361);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(48, 20);
            lblNotes.TabIndex = 8;
            lblNotes.Text = "Notes";
            // 
            // tbSystemName
            // 
            tbSystemName.Location = new Point(23, 296);
            tbSystemName.Name = "tbSystemName";
            tbSystemName.Size = new Size(230, 27);
            tbSystemName.TabIndex = 9;
            // 
            // tbManufacturer
            // 
            tbManufacturer.Location = new Point(23, 372);
            tbManufacturer.Name = "tbManufacturer";
            tbManufacturer.Size = new Size(230, 27);
            tbManufacturer.TabIndex = 10;
            // 
            // tbIp
            // 
            tbIp.Location = new Point(23, 434);
            tbIp.Name = "tbIp";
            tbIp.Size = new Size(230, 27);
            tbIp.TabIndex = 11;
            // 
            // tbModel
            // 
            tbModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbModel.Location = new Point(23, 500);
            tbModel.Name = "tbModel";
            tbModel.Size = new Size(230, 27);
            tbModel.TabIndex = 12;
            // 
            // tbType
            // 
            tbType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbType.Location = new Point(26, 574);
            tbType.Name = "tbType";
            tbType.Size = new Size(230, 27);
            tbType.TabIndex = 13;
            // 
            // tbPurchase
            // 
            tbPurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbPurchase.Location = new Point(439, 470);
            tbPurchase.Name = "tbPurchase";
            tbPurchase.Size = new Size(268, 27);
            tbPurchase.TabIndex = 14;
            // 
            // tbText
            // 
            tbText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbText.Location = new Point(452, 384);
            tbText.Name = "tbText";
            tbText.Size = new Size(233, 27);
            tbText.TabIndex = 15;
            // 
            // cmbEmployee
            // 
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(23, 647);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(230, 28);
            cmbEmployee.TabIndex = 16;
            // 
            // btnSaveAsset
            // 
            btnSaveAsset.BackColor = Color.FromArgb(192, 255, 192);
            btnSaveAsset.Location = new Point(695, 714);
            btnSaveAsset.Name = "btnSaveAsset";
            btnSaveAsset.Size = new Size(94, 38);
            btnSaveAsset.TabIndex = 17;
            btnSaveAsset.Text = "Save";
            btnSaveAsset.UseVisualStyleBackColor = false;
            btnSaveAsset.Click += btnSaveAsset_Click;
            // 
            // btnCansel
            // 
            btnCansel.BackColor = Color.FromArgb(255, 192, 192);
            btnCansel.Location = new Point(577, 714);
            btnCansel.Name = "btnCansel";
            btnCansel.Size = new Size(94, 38);
            btnCansel.TabIndex = 18;
            btnCansel.Text = "Cansel";
            btnCansel.UseVisualStyleBackColor = false;
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(175, 223);
            lbId.Name = "lbId";
            lbId.Size = new Size(0, 20);
            lbId.TabIndex = 19;
            // 
            // btnAutoDetect
            // 
            btnAutoDetect.BackColor = Color.FromArgb(192, 255, 192);
            btnAutoDetect.Location = new Point(20, 223);
            btnAutoDetect.Name = "btnAutoDetect";
            btnAutoDetect.Size = new Size(100, 37);
            btnAutoDetect.TabIndex = 20;
            btnAutoDetect.Text = "Auto Detect";
            btnAutoDetect.UseVisualStyleBackColor = false;
            btnAutoDetect.Click += btnAutoDetect_Click;
            // 
            // btnCreateEmployee
            // 
            btnCreateEmployee.BackColor = Color.FromArgb(192, 255, 192);
            btnCreateEmployee.Location = new Point(280, 647);
            btnCreateEmployee.Name = "btnCreateEmployee";
            btnCreateEmployee.Size = new Size(136, 37);
            btnCreateEmployee.TabIndex = 21;
            btnCreateEmployee.Text = "Create Employee";
            btnCreateEmployee.UseVisualStyleBackColor = false;
            btnCreateEmployee.Click += btnCreateEmployee_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(184, 273);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 22;
            label1.Text = "Required";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(184, 349);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 23;
            label2.Text = "Required";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(184, 411);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 24;
            label3.Text = "Required";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(184, 477);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 25;
            label4.Text = "Required";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(184, 551);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 26;
            label5.Text = "Required";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ControlDarkDark;
            label6.Location = new Point(184, 624);
            label6.Name = "label6";
            label6.Size = new Size(69, 20);
            label6.TabIndex = 27;
            label6.Text = "Required";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ControlDarkDark;
            label7.Location = new Point(618, 273);
            label7.Name = "label7";
            label7.Size = new Size(67, 20);
            label7.TabIndex = 28;
            label7.Text = "Optional";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ControlDarkDark;
            label8.Location = new Point(618, 361);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 29;
            label8.Text = "Optional";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(452, 296);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(233, 27);
            dateTimePicker.TabIndex = 30;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(-3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(805, 71);
            panel1.TabIndex = 31;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(260, 5);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(243, 56);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFormName
            // 
            lblFormName.AutoSize = true;
            lblFormName.Location = new Point(334, 89);
            lblFormName.Name = "lblFormName";
            lblFormName.Size = new Size(94, 20);
            lblFormName.TabIndex = 32;
            lblFormName.Text = "Asset Details";
            // 
            // AddAssetForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(801, 764);
            Controls.Add(lblFormName);
            Controls.Add(panel1);
            Controls.Add(dateTimePicker);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCreateEmployee);
            Controls.Add(btnAutoDetect);
            Controls.Add(lbId);
            Controls.Add(btnCansel);
            Controls.Add(btnSaveAsset);
            Controls.Add(cmbEmployee);
            Controls.Add(tbText);
            Controls.Add(tbPurchase);
            Controls.Add(tbType);
            Controls.Add(tbModel);
            Controls.Add(tbIp);
            Controls.Add(tbManufacturer);
            Controls.Add(tbSystemName);
            Controls.Add(lblNotes);
            Controls.Add(lblPurchaseDate);
            Controls.Add(lblType);
            Controls.Add(lblModel);
            Controls.Add(lblAssignedTo);
            Controls.Add(lblIp);
            Controls.Add(lblManufacturer);
            Controls.Add(lblSystemName);
            Controls.Add(lblAsset);
            Name = "AddAssetForm";
            Text = "la";
            Load += AddAssetForm_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAsset;
        private Label lblSystemName;
        private Label lblManufacturer;
        private Label lblIp;
        private Label lblAssignedTo;
        private Label lblModel;
        private Label lblType;
        private Label lblPurchaseDate;
        private Label lblNotes;
        private TextBox tbSystemName;
        private TextBox tbManufacturer;
        private TextBox tbIp;
        private TextBox tbModel;
        private TextBox tbType;
        private TextBox tbPurchase;
        private TextBox tbText;
        private ComboBox cmbEmployee;
        private Button btnSaveAsset;
        private Button btnCansel;
        private Label lbId;
        private Button btnAutoDetect;
        private Button btnCreateEmployee;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private DateTimePicker dateTimePicker;
        private Panel panel1;
        private Label lblLogo;
        private Label lblFormName;
    }
}