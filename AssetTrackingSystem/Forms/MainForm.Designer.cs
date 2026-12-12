namespace AssetTrackingSystem
{
    partial class MainForm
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
            lblLogo = new Label();
            btbSoftware = new Button();
            btnEmployees = new Button();
            panel2 = new Panel();
            btnUpdateAsset = new Button();
            panel3 = new Panel();
            lblScreen = new Label();
            ((System.ComponentModel.ISupportInitialize)gridAsseList).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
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
            btnAddAsset.Click += btnAddAsset_Click;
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
            btnDeleteAsset.Click += btnDeleteAsset_Click;
            // 
            // gridAsseList
            // 
            gridAsseList.Anchor = AnchorStyles.Bottom;
            gridAsseList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAsseList.BackgroundColor = SystemColors.ButtonHighlight;
            gridAsseList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridAsseList.Location = new Point(118, 140);
            gridAsseList.MultiSelect = false;
            gridAsseList.Name = "gridAsseList";
            gridAsseList.RowHeadersVisible = false;
            gridAsseList.RowHeadersWidth = 51;
            gridAsseList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAsseList.Size = new Size(914, 348);
            gridAsseList.TabIndex = 3;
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
            panel1.Size = new Size(1027, 67);
            panel1.TabIndex = 4;
            // 
            // lblLogo
            // 
            lblLogo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLogo.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.FromArgb(255, 192, 128);
            lblLogo.Location = new Point(359, 4);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(243, 56);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ScotishGlen";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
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
            btbSoftware.Location = new Point(694, 7);
            btbSoftware.Name = "btbSoftware";
            btbSoftware.Size = new Size(98, 41);
            btbSoftware.TabIndex = 5;
            btbSoftware.Text = "Software";
            btbSoftware.UseVisualStyleBackColor = false;
            btbSoftware.Click += btbSoftware_Click;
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
            btnEmployees.Location = new Point(800, 7);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(98, 41);
            btnEmployees.TabIndex = 4;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DimGray;
            panel2.Controls.Add(btnUpdateAsset);
            panel2.Controls.Add(btnAddAsset);
            panel2.Controls.Add(btnDeleteAsset);
            panel2.Location = new Point(5, 74);
            panel2.Name = "panel2";
            panel2.Size = new Size(107, 414);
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
            btnUpdateAsset.Click += btnUpdateAsset_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ScrollBar;
            panel3.Controls.Add(lblScreen);
            panel3.Controls.Add(btnEmployees);
            panel3.Controls.Add(btbSoftware);
            panel3.Location = new Point(118, 74);
            panel3.Name = "panel3";
            panel3.Size = new Size(914, 60);
            panel3.TabIndex = 6;
            // 
            // lblScreen
            // 
            lblScreen.AutoSize = true;
            lblScreen.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblScreen.Location = new Point(320, 16);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(101, 25);
            lblScreen.TabIndex = 6;
            lblScreen.Text = "Hardware ";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1038, 491);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(gridAsseList);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            Text = "Assets Tracking List";
            ((System.ComponentModel.ISupportInitialize)gridAsseList).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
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
        private Button btbSoftware;
        private Button btnEmployees;
        private Panel panel3;
        private Label lblScreen;
    }
}
