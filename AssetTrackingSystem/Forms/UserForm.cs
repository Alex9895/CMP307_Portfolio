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
