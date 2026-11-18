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
            btnClose = new Button();
            lblLogo = new Label();
            panel2 = new Panel();
            btnUpdateAsset = new Button();
            ((System.ComponentModel.ISupportInitialize)gridAsseList).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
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
            btnAddAsset.Text = "Add Asset";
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
            gridAsseList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridAsseList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridAsseList.BackgroundColor = SystemColors.ButtonHighlight;
            gridAsseList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridAsseList.Location = new Point(118, 90);
            gridAsseList.MultiSelect = false;
            gridAsseList.Name = "gridAsseList";
            gridAsseList.RowHeadersVisible = false;
            gridAsseList.RowHeadersWidth = 51;
            gridAsseList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAsseList.Size = new Size(914, 357);
            gridAsseList.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoSize = true;
            panel1.BackColor = Color.DimGray;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(lblLogo);
            panel1.Location = new Point(5, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1027, 83);
            panel1.TabIndex = 4;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.IndianRed;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ButtonHighlight;
            btnClose.Location = new Point(971, 7);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(38, 32);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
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
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackColor = Color.DimGray;
            panel2.Controls.Add(btnUpdateAsset);
            panel2.Controls.Add(btnAddAsset);
            panel2.Controls.Add(btnDeleteAsset);
            panel2.Location = new Point(5, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(107, 361);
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
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1038, 450);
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
        private Button btnClose;
        private Button btnUpdateAsset;
    }
}
