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
            SuspendLayout();
            // 
            // lblAsset
            // 
            lblAsset.AutoSize = true;
            lblAsset.Location = new Point(20, 107);
            lblAsset.Name = "lblAsset";
            lblAsset.Size = new Size(63, 20);
            lblAsset.TabIndex = 0;
            lblAsset.Text = "Asset ID";
            // 
            // lblSystemName
            // 
            lblSystemName.AutoSize = true;
            lblSystemName.Location = new Point(20, 160);
            lblSystemName.Name = "lblSystemName";
            lblSystemName.Size = new Size(100, 20);
            lblSystemName.TabIndex = 1;
            lblSystemName.Text = "System Name";
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Location = new Point(23, 213);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(97, 20);
            lblManufacturer.TabIndex = 2;
            lblManufacturer.Text = "Manufacturer";
            // 
            // lblIp
            // 
            lblIp.AutoSize = true;
            lblIp.Location = new Point(23, 277);
            lblIp.Name = "lblIp";
            lblIp.Size = new Size(78, 20);
            lblIp.TabIndex = 3;
            lblIp.Text = "IP Address";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new Point(23, 324);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(89, 20);
            lblAssignedTo.TabIndex = 4;
            lblAssignedTo.Text = "Assigned To";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(399, 160);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(52, 20);
            lblModel.TabIndex = 5;
            lblModel.Text = "Model";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(399, 213);
            lblType.Name = "lblType";
            lblType.Size = new Size(40, 20);
            lblType.TabIndex = 6;
            lblType.Text = "Type";
            // 
            // lblPurchaseDate
            // 
            lblPurchaseDate.AutoSize = true;
            lblPurchaseDate.Location = new Point(399, 277);
            lblPurchaseDate.Name = "lblPurchaseDate";
            lblPurchaseDate.Size = new Size(103, 20);
            lblPurchaseDate.TabIndex = 7;
            lblPurchaseDate.Text = "Purchase Date";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(399, 324);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(48, 20);
            lblNotes.TabIndex = 8;
            lblNotes.Text = "Notes";
            // 
            // tbSystemName
            // 
            tbSystemName.Location = new Point(145, 153);
            tbSystemName.Name = "tbSystemName";
            tbSystemName.Size = new Size(230, 27);
            tbSystemName.TabIndex = 9;
            // 
            // tbManufacturer
            // 
            tbManufacturer.Location = new Point(145, 213);
            tbManufacturer.Name = "tbManufacturer";
            tbManufacturer.Size = new Size(230, 27);
            tbManufacturer.TabIndex = 10;
            // 
            // tbIp
            // 
            tbIp.Location = new Point(145, 270);
            tbIp.Name = "tbIp";
            tbIp.Size = new Size(230, 27);
            tbIp.TabIndex = 11;
            // 
            // tbModel
            // 
            tbModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbModel.Location = new Point(518, 153);
            tbModel.Name = "tbModel";
            tbModel.Size = new Size(268, 27);
            tbModel.TabIndex = 12;
            // 
            // tbType
            // 
            tbType.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbType.Location = new Point(518, 213);
            tbType.Name = "tbType";
            tbType.Size = new Size(268, 27);
            tbType.TabIndex = 13;
            // 
            // tbPurchase
            // 
            tbPurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbPurchase.Location = new Point(518, 270);
            tbPurchase.Name = "tbPurchase";
            tbPurchase.Size = new Size(268, 27);
            tbPurchase.TabIndex = 14;
            // 
            // tbText
            // 
            tbText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tbText.Location = new Point(518, 317);
            tbText.Name = "tbText";
            tbText.Size = new Size(268, 27);
            tbText.TabIndex = 15;
            // 
            // cmbEmployee
            // 
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(145, 321);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(230, 28);
            cmbEmployee.TabIndex = 16;
            // 
            // btnSaveAsset
            // 
            btnSaveAsset.BackColor = Color.FromArgb(192, 255, 192);
            btnSaveAsset.Location = new Point(528, 419);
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
            btnCansel.Location = new Point(669, 419);
            btnCansel.Name = "btnCansel";
            btnCansel.Size = new Size(94, 38);
            btnCansel.TabIndex = 18;
            btnCansel.Text = "Cansel";
            btnCansel.UseVisualStyleBackColor = false;
            // 
            // lbId
            // 
            lbId.AutoSize = true;
            lbId.Location = new Point(175, 50);
            lbId.Name = "lbId";
            lbId.Size = new Size(0, 20);
            lbId.TabIndex = 19;
            // 
            // AddAssetForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(798, 513);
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
            Text = "AddAsset";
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
    }
}