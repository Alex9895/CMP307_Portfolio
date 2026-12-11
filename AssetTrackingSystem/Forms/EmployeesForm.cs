using AssetTrackingSystem.Forms;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using System.Data;

namespace AssetTrackingSystem
{
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ReadAsset();
        }
        private void ReadAsset()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Surname");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Department");

            EmployeeProcesses processes = new EmployeeProcesses();
            List<Employee> employees = EmployeeProcesses.DisplayAllEmployees();

            foreach (Employee employee in employees)
            {
                DataRow row = dataTable.NewRow();

                row["ID"] = employee.Employeeid;
                row["Name"] = employee.firstName;
                row["Surname"] = employee.lastName;
                row["Email"] = employee.email;


                row["Department"] = employee.departmentInfo.Name;

                dataTable.Rows.Add(row);
            } //end foreach


            this.gridAsseList.DataSource = dataTable;
        }
        private void btnAddAsset_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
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

        private void btnAssets_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
