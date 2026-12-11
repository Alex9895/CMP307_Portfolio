using AssetTrackingSystem.Forms;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using System.Data;

namespace AssetTrackingSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ReadAsset();
        }
        private void ReadAsset()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("System Name");
            dataTable.Columns.Add("Model");
            dataTable.Columns.Add("Manufacturer");
            dataTable.Columns.Add("Type");
            dataTable.Columns.Add("IP");
            dataTable.Columns.Add("Purchase");
            dataTable.Columns.Add("Notes");
            dataTable.Columns.Add("Employee Name");

            AssetProcesses processes = new AssetProcesses();
            List<Asset> assets = processes.DisplayAllAssets();

            foreach (Asset asset in assets)
            {
                DataRow row = dataTable.NewRow();

                row["ID"] = asset.id;
                row["System Name"] = asset.systemName;
                row["Model"] = asset.model;
                row["Manufacturer"] = asset.manufacturer;
                row["Type"] = asset.type;
                row["IP"] = asset.ipAddress;
                row["Purchase"] = asset.purchaseDate;
                row["Notes"] = asset.textNotes;
                row["Employee Name"] = asset.employeeInfo.firstName + " " + asset.employeeInfo.lastName;

                dataTable.Rows.Add(row);
            } //end foreach


            this.gridAsseList.DataSource = dataTable;
        }
        private void btnAddAsset_Click(object sender, EventArgs e)
        {
            AddAssetForm form = new AddAssetForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                // update this list
                ReadAsset();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeleteAsset_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int assetId = int.Parse(val);

            // display confirm message
            DialogResult dialogResult = MessageBox.Show("Are you sure you want do delete this asset?"
                                                        , "Delete Asset", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            AssetProcesses process = new AssetProcesses();
            process.DeleteAsset(assetId);

            //update assets list
            ReadAsset();
        }

        private void btnUpdateAsset_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int assetId = int.Parse(val);

            AssetProcesses process = new AssetProcesses();
            var asset = process.GetAssetById(assetId);

            if (asset == null) return;

            AddAssetForm form = new AddAssetForm();
            form.updateAsset(asset);
            if (form.ShowDialog() == DialogResult.OK)
            {
                //update assets list
                ReadAsset();
            }
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            this.Hide();
            new EmployeesForm().ShowDialog();
            this.Show();
        }
    }
}
