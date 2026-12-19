/*
 * Project: Asset Tracking System
 * 
 * Employee Form,that provide an interface for users to interact with the system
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
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ReadUserInfo();
            ReadEmployee();
        }

        /// <summary>
        /// This method creates data table and retrieves all employee records from database
        /// </summary>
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
        /// Opens the Add Employee form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            AddEmployeeForm form = new AddEmployeeForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                // update this list
                ReadEmployee();
            }
        }

        /// <summary>
        /// Closes Form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Deletes the employee record and display messages
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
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

        /// <summary>
        /// Update employee record
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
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

        /// <summary>
        /// Opens Main form and closes current one
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnAssets_Click(object sender, EventArgs e)
        {
            MainForm form = new MainForm();
            form.Show();
            this.Close();
        }

        /// <summary>
        /// Opens Software form and closes current one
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
        /// Reads user info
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
