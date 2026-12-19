/*
 * Project: Asset Tracking System
 * 
 * Software Form,that provide an interface for users to interact with the system
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 18/11/2026
 */
using AssetTrackingSystem.Forms;
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using System.Data;
using System.Diagnostics;

namespace AssetTrackingSystem
{
    public partial class SoftwareForm : Form
    {
        public SoftwareForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ReadUserInfo();
            ReadSoftware();
        }

        /// <summary>
        /// This method creates data table and retrieves all software records from database
        /// </summary>
        private void ReadSoftware()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Version");
            dataTable.Columns.Add("Date");
            dataTable.Columns.Add("Hardware Name");
            dataTable.Columns.Add("Hardware Model");
           
            List<Software> softwares =  SoftwareProcesses.DisplayAllSoftware();

            foreach (Software software in softwares)
            {
                DataRow row = dataTable.NewRow();

                row["ID"] = software.softwareID;
                row["Name"] = software.softwareName;
                row["Version"] = software.softwareVersion;
                row["Date"] = software.date;
                row["Hardware Name"] = software.AssetInfo.systemName;
                row["Hardware Model"] = software.AssetInfo.model;

                dataTable.Rows.Add(row);
            } //end foreach

            this.gridAsseList.DataSource = dataTable;
        }

        /// <summary>
        /// Opens the Add software form
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnAddSoftware_Click(object sender, EventArgs e)
        {
            AddSoftwareForm form = new AddSoftwareForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                // update this list
                ReadSoftware();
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
        private void btnDeleteSoftware_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value?.ToString();

            if (val == null || val.Length == 0)
            {
                MessageBox.Show("Invalid Software ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int software_id = int.Parse(val);

            // display confirm message
            DialogResult dialogResult = MessageBox.Show("Are you sure you want do delete this Software?"
                                                        , "Delete Software record", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            SoftwareProcesses process = new SoftwareProcesses();

            if (process.DeleteSoftware(software_id))
            {
                MessageBox.Show("Software deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //update employee's list
                ReadSoftware();
            }
            else
            {
                MessageBox.Show("Error deleting software", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates software
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btnUpdateSoftware_Click(object sender, EventArgs e)
        {
            var val = this.gridAsseList.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int SoftwareId = int.Parse(val);

            SoftwareProcesses process = new SoftwareProcesses();
            var software = process.GetSoftwareById(SoftwareId);

            if (software == null) return;

            AddSoftwareForm form = new AddSoftwareForm();
            form.updateSoftware(software);

            if (form.ShowDialog() == DialogResult.OK)
            {
                //update employees list
                ReadSoftware();
            }
        }

        /// <summary>
        /// Opens main form and closes current one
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
        /// Opens Employees form and closes current one
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void btbEmployee_Click(object sender, EventArgs e)
        {
            EmployeesForm form = new EmployeesForm();
            form.Show();
            this.Close();
        }

        /// <summary>
        /// Opens vulnerability form and closes current one
        /// </summary>
        /// <param name="sender">The object that triggered the event</param>
        /// <param name="e">The event</param>
        private void button2_Click(object sender, EventArgs e)
        {
            VulnerForm form = new VulnerForm();
            form.Show();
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
