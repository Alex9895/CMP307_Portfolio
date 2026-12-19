/*
 * Project: Asset Tracking System
 * 
 * User Form,that provide an interface for users to interact with the system
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 14/12/2026
 */
using AssetTrackingSystem.Models;
using AssetTrackingSystem.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetTrackingSystem.Forms
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            ReadUserInfo();
            ReadAsset();
        }

        /// <summary>
        /// This method creates data table and retrieves all user records from database
        /// </summary>
        private void ReadAsset()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Model");
            dataTable.Columns.Add("Manufacturer");
            dataTable.Columns.Add("Type");
            dataTable.Columns.Add("IP");
            dataTable.Columns.Add("Software");
            dataTable.Columns.Add("Software Version");

            List<Software> softwares = SoftwareProcesses.DisplayAssetsForEmployees();

            foreach (Software software in softwares)
            {
                DataRow row = dataTable.NewRow();

                row["ID"] = software.AssetInfo.id;
                row["Model"] = software.AssetInfo.model;
                row["Manufacturer"] = software.AssetInfo.manufacturer;
                row["Type"] = software.AssetInfo.type;
                row["IP"] = software.AssetInfo.ipAddress;
                row["Software"] = software.softwareName;
                row["Software Version"] = software.softwareVersion;

                dataTable.Rows.Add(row);
            } //end foreach

            this.gridAsseList.DataSource = dataTable;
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
        /// 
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
