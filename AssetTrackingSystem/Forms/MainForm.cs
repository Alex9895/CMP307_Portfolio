/*
 * Project: Asset Tracking System
 * 
 * Main Form,that provide an interface for users to interact with the system
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 18/11/2026
 */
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
            ReadUserInfo();
            ReadAsset();
        }
        /// <summary>
        /// This method creates data table and retrieves all Assets records from database
        /// </summary>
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

            List<Asset> assets = AssetProcesses.DisplayAllAssets();

            foreach (Asset asset in assets)
            {
                DataRow row = dataTable.NewRow();

                row["ID"] = asset.id;
                row["System Name"] = asset.systemName;
                row["Model"] = asset.model;
                row["Manufacturer"] = asset.manufacturer;
                row["Type"] = asset.type;
                row["IP"] = asset.ipAddress;

                if (asset.purchaseDate == null)
                {
                    row["Purchase"] = "NULL";
                }
                else
                {
                    row["Purchase"] = asset.purchaseDate;
                }

                if (asset.textNotes == null)
                {
                    row["Notes"] = "NULL";
                }
                else
                {
                    row["Notes"] = asset.textNotes;
                }

                row["Employee Name"] = asset.employeeInfo.firstName + " " + asset.employeeInfo.lastName;

                dataTable.Rows.Add(row);
            } //end foreach


            this.gridAsseList.DataSource = dataTable;
        }
        /// <summary>
        /// Opens the Add asset form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnAddAsset_Click(object sender, EventArgs e)
        {
            AddAssetForm form = new AddAssetForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                // update this list
                ReadAsset();
            }
        }

        /// <summary>
        /// Closes form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Deletes the software asset and display messages
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnDeleteAsset_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value?.ToString();
            if (val == null || val.Length == 0)
            {
                MessageBox.Show("Invalid Employee ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int assetId = int.Parse(val);

            // display confirm message
            DialogResult dialogResult = MessageBox.Show("Are you sure you want do delete this asset?"
                                                        , "Delete Asset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            AssetProcesses process = new AssetProcesses();

            if (process.DeleteAsset(assetId))
            {
                MessageBox.Show("Asset deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //update assets list
                ReadAsset();
            }
            else
            {
                MessageBox.Show("Error deleting Asset", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates asset using AssetProcesses class
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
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

        /// <summary>
        /// Opens Employee form and closes current one
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnEmployees_Click(object sender, EventArgs e)
        {

            EmployeesForm form = new EmployeesForm();
            form.Show();
            this.Close();
        }

        /// <summary>
        /// Opems software form and closes current one
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btbSoftware_Click(object sender, EventArgs e)
        {

            SoftwareForm form = new SoftwareForm();
            form.Show();
            this.Close();
        }

        /// <summary>
        /// Displays user info on labels
        /// </summary>
        public void ReadUserInfo()
        {
            lbUserName.Text = Login.CurrentEmployee.firstName;
            lbUserSurname.Text = Login.CurrentEmployee.lastName;
            lbUserEmail.Text = Login.CurrentEmployee.email;
            lbUserDepartment.Text = Login.CurrentEmployee.departmentInfo.Name;
        }

        /// <summary>
        /// Opens Login form and closes current one.
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btmLogout_Click(object sender, EventArgs e)
        { 
            LoginForm form = new LoginForm();
            Login.CurrentEmployee = null;
            form.Show();
            this.Close();  
        }
    }
}
