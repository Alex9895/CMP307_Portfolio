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
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddAsset
            // 
            btnAddAsset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddAsset.BackColor = SystemColors.InactiveCaption;
            btnAddAsset.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnAddAsset.FlatAppearance.BorderSize = 2;
            btnAddAsset.FlatStyle = FlatStyle.Flat;
            btnAddAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddAsset.Location = new Point(17, 18);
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
            btnDeleteAsset.FlatAppearance.BorderColor = Color.FromArgb(255, 128, 0);
            btnDeleteAsset.FlatAppearance.BorderSize = 2;
            btnDeleteAsset.FlatStyle = FlatStyle.Flat;
            btnDeleteAsset.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteAsset.Location = new Point(137, 18);
            btnDeleteAsset.Name = "btnDeleteAsset";
            btnDeleteAsset.Size = new Size(94, 44);
            btnDeleteAsset.TabIndex = 2;
            btnDeleteAsset.Text = "Delete";
            btnDeleteAsset.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(5, 90);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1245, 357);
            dataGridView1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoSize = true;
            panel1.BackColor = Color.DimGray;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnAddAsset);
            panel1.Controls.Add(btnDeleteAsset);
            panel1.Location = new Point(5, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1397, 79);
            panel1.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(255, 192, 128);
            label1.Location = new Point(473, 18);
            label1.Name = "label1";
            label1.Size = new Size(241, 54);
            label1.TabIndex = 0;
            label1.Text = "ScotishGlen";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(1254, 450);
            ControlBox = false;
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.None;
            Name = "MainForm";
            Text = "Assets Tracking List";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAddAsset;
        private Button btnDeleteAsset;
        private DataGridView dataGridView1;
        private Panel panel1;
        private Label label1;
    }
}
