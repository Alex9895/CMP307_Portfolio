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
            ReadUserInfo();
            ReadEmployee();
        }
        private void ReadEmployee()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Surname");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("Department");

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                // update this list
                ReadEmployee();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value?.ToString();
            if (val == null || val.Length == 0)
            {
                MessageBox.Show("Invalid Employee ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int EmployeeId = int.Parse(val);

            // display confirm message
            DialogResult dialogResult = MessageBox.Show("Are you sure you want do delete this Employee?"
                                                        , "Delete Employee", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            EmployeeProcesses process = new EmployeeProcesses();

            if (process.DeleteEmployee(EmployeeId))
            {
                MessageBox.Show("Employee deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //update employee's list
                ReadEmployee();
            }
            else
            {
                MessageBox.Show("Error deleting employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnUpdateEmployee_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value?.ToString();
            if (val == null || val.Length == 0) return;

            int EmployeeId = int.Parse(val);

            EmployeeProcesses process = new EmployeeProcesses();
            var employee = process.GetEmployeeById(EmployeeId);

            if (employee == null) return;

            AddEmployeeForm form = new AddEmployeeForm();
            form.updateEmployee(employee);

            if (form.ShowDialog() == DialogResult.OK)
            {
                //update employees list
                ReadEmployee();
            }
        }

        private void btnAssets_Click(object sender, EventArgs e)
        {
            MainForm form = new MainForm();
            form.Show();
            this.Close();
        }

        private void btbSoftware_Click(object sender, EventArgs e)
        {
            SoftwareForm form = new SoftwareForm();
            form.Show();
            this.Close();
        }

        public void ReadUserInfo()
        {
            lbUserName.Text = Login.CurrentEmployee.firstName;
            lbUserSurname.Text = Login.CurrentEmployee.lastName;
            lbUserEmail.Text = Login.CurrentEmployee.email;
            lbUserDepartment.Text = Login.CurrentEmployee.departmentInfo.Name;
        }

        private void btmLogout_Click(object sender, EventArgs e)
        {
            LoginForm form = new LoginForm();
            Login.CurrentEmployee = null;
            form.Show();
            this.Close();
        }
    }
}
